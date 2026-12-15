# UI-сценарії Reqnroll

Існуючі NUnit-тести та Page Object'и залишаються без змін. Нові steps не
наслідують `PageTest`. Хуки та steps отримують один сценарний екземпляр
`PlaywrightFixture` через constructor injection Reqnroll. Ручна реєстрація
класу та окрема DI-бібліотека не потрібні.

## Пакети

Додано в `PlaywrightTests.csproj`:

```xml
<PackageReference Include="Reqnroll.NUnit" Version="3.3.4" />
```

Він транзитивно підключає `Reqnroll` та
`Reqnroll.Tools.MsBuild.Generation` версії 3.3.4. Окремі прямі посилання
на них не потрібні. Залишено наявні пакети:

| Пакет | Версія |
| --- | --- |
| Microsoft.NET.Test.Sdk | 17.14.0 |
| Microsoft.Playwright.NUnit | 1.64.1 |
| NUnit | 4.3.2 |
| NUnit3TestAdapter | 5.0.0 |

Джерело залежностей: https://www.nuget.org/packages/Reqnroll.NUnit/3.3.4

## Структура

```text
PlaywrightTests/
  Bdd/
    Features/HomeSignIn.feature
    Features/CreateAccount.feature
    Features/StudentRegistration.feature
    Features/WebTables.feature
    Steps/HomeSignInSteps.cs
    Steps/CreateAccountSteps.cs
    Steps/StudentRegistrationSteps.cs
    Steps/WebTablesSteps.cs
    Hooks/PlaywrightHooks.cs
    Support/PlaywrightFixture.cs
    README.md
  Components/Header.cs             # існуючий HeaderComponent : BasePage
  Config/testConfig.cs              # існуючий TestConfig
  Pages/HomePage.cs
  Pages/BasePage.cs
  Utils/TestLogger.cs
  Tests/                           # існуючі NUnit-тести
  PlaywrightTests.csproj
```

Page Object'и створюються ліниво у steps, після `BeforeScenario`.
`HomePage.OpenAsync()` читає адресу через наявний `TestConfig`;
`HomeTitleAsync()` перевіряє заголовок. `ClickSingInButton()` уже перевіряє
видимість, доступність кнопки та кінцевий URL `/action/dologin` через
`BasePage` і використовує `TestLogger`. Тому сценарій містить Given і When;
перевірки виконуються всередині цих наявних методів.

Браузер, context і page створюються окремо для кожного сценарію.
`AfterScenario` робить скріншот перед закриттям браузера, якщо сценарій упав
і сторінка ще відкрита. Скріншоти зберігаються у
`<NUnit WorkDirectory>/TestResults/Screenshots` та додаються як NUnit attachments.
Якщо запуск браузера не вдався або сторінку вже закрито, скріншот неможливий.
Збій зняття скріншота не приховує початкової помилки, а очищення ресурсів
виконується через `finally`, включно з частково завершеним запуском.

## Запуск із кореня D:\Premiereonline у PowerShell

Потрібен `BASE_URL` у середовищі або в `.env.prod`, який завантажує наявний
`TestConfig`. Інше середовище обирається через `TEST_ENV`.

```powershell
dotnet build .\PlaywrightTests\PlaywrightTests.csproj
# Одноразово, якщо Chromium для поточної версії Playwright ще не встановлено:
powershell -NoProfile -File .\PlaywrightTests\bin\Debug\net10.0\playwright.ps1 install chromium

# Усі BDD-сценарії; headless за замовчуванням:
dotnet test .\PlaywrightTests\PlaywrightTests.csproj --filter "TestCategory=bdd"

# Видимий Chromium:
$env:HEADED = "1"
dotnet test .\PlaywrightTests\PlaywrightTests.csproj --filter "TestCategory=bdd"

# Повернути headless:
Remove-Item Env:HEADED -ErrorAction SilentlyContinue
```

`HEADED` у цих хуках керує лише новими BDD-сценаріями. Без фільтра
`dotnet test` запускає також наявні NUnit-тести.

## Функціональні групи та звіт

| Feature | Функціональний тег | Сценарії |
| --- | --- | --- |
| HomeSignIn | `ui` (спільний тег усіх UI-сценаріїв) | 1 |
| CreateAccount | `create_account` | 4 активні + 1 `@ignore` |
| StudentRegistration | `student_registration` | 4 |
| WebTables | `web_tables` | 10 |

Для окремого етапу замінити фільтр на `TestCategory=create_account`,
`TestCategory=student_registration` або `TestCategory=web_tables`.
Для HomeSignIn можна використати `FullyQualifiedName~HomePageSignInFeature`.

CreateAccount повторно використовує Given головної сторінки з `HomeSignInSteps`.
Валідні користувачі створюються через `TestData.ValidUser.UniqueEmail()`,
`UserDataGenerator.Users.Valid()` або `UserDataGeneratorFaker.Users.Valid()`
окремо для кожного сценарію. Пароль не виводиться новими steps у лог.
Submit-сценарій тимчасово позначений `@ignore @account_creation`, оскільки
створює реальний акаунт та може блокуватися reCAPTCHA. Він зберігає початкову
перевірку зміни URL, а не підтвердження фактичного створення профілю.

StudentRegistration використовує наявний `RegistrationFormPage`, enum `Hobby`,
`TestFiles/photo.jpg` та Doc String для адрес. WebTables використовує наявний
`WebTablesPage` та `UserRecord`; значення записів передаються через Data Tables.
Усі Page Object'и ініціалізуються ліниво через той самий сценарний fixture.

Наявний `reqnroll.json` формує спільний HTML-звіт після завершення прогону:
`bin/Debug/net10.0/reports/reqnroll_report.html` (для стандартної Debug-збірки).
Кожен окремий запуск перезаписує цей звіт; для спільного звіту запускати
`TestCategory=bdd` одним прогоном.

Щоб додатково зберегти машинозчитувані результати NUnit:

```powershell
dotnet test .\PlaywrightTests\PlaywrightTests.csproj --filter "TestCategory=bdd" --logger "trx;LogFileName=bdd-all.trx"
```

TRX зберігається в `PlaywrightTests/TestResults`. Ця папка, `bin`, `obj`
і згенеровані `*.feature.cs` ігноруються Git.

## Якщо кроки не знаходяться

- Виконати restore/build і перевірити, що поруч із `.feature` згенеровано
  `HomeSignIn.feature.cs`; не додавати згенерований файл вручну чи в Git.
- Класи steps і hooks повинні мати `[Binding]`, методи — `[Given]`/`[When]`
  з `using Reqnroll`, а текст має відповідати `.feature`.
- Зберегти тег `@bdd`: bindings і hooks обмежені `[Scope(Tag = "bdd")]`.
- Steps і `.feature` мають компілюватися в ту саму тестову збірку.
  Для окремої збірки bindings потрібен `bindingAssemblies` у `reqnroll.json`.
- Перевірити discovery командою
  `dotnet test .\PlaywrightTests\PlaywrightTests.csproj --list-tests --filter "TestCategory=bdd"`.
  Розширення Reqnroll для IDE потрібне для навігації/підсвічування, але не для CLI.
