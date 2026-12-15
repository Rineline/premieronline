using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using PlaywrightTests.Data;
using PlaywrightTests.Utils;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTests.Pages;

public class WebTablesPage : BasePage
{
    private const string Url = "https://demoqa.com/webtables";

    public WebTablesPage(IPage page) : base(page, TestLogger.For<WebTablesPage>())
    {
        AddButton = page.Locator("#addNewRecordButton");
        SearchBox = page.Locator("#searchBox");


        Table = page.GetByRole(AriaRole.Table);

        Rows = Table.GetByRole(AriaRole.Row)
            .Filter(new()
            {
                Has = page.GetByRole(AriaRole.Cell)
            });

        Modal = page.Locator(".modal-content");
        FirstName = Modal.Locator("#firstName");
        LastName = Modal.Locator("#lastName");
        Email = Modal.Locator("#userEmail");
        Age = Modal.Locator("#age");
        Salary = Modal.Locator("#salary");
        Department = Modal.Locator("#department");
        SubmitButton = Modal.Locator("#submit");
        CloseButton = Modal.GetByRole(AriaRole.Button, new() { Name = "Close" });
    }

    public ILocator Table { get; }
    public ILocator AddButton { get; }
    public ILocator SearchBox { get; }
    public ILocator Rows { get; }
    public ILocator Modal { get; }
    public ILocator FirstName { get; }
    public ILocator LastName { get; }
    public ILocator Email { get; }
    public ILocator Age { get; }
    public ILocator Salary { get; }
    public ILocator Department { get; }
    public ILocator SubmitButton { get; }
    public ILocator CloseButton { get; }

    // ───────────── Локатори ─────────────

    private ILocator RowByText(string text) => Rows.Filter(new() { HasText = text });
    private ILocator Cell(ILocator row, int index) => row.GetByRole(AriaRole.Cell).Nth(index);
    private ILocator Header(string name)
    => Table.GetByRole(AriaRole.Columnheader, new()
    {
        Name = name,
        Exact = true
    });

    // ───────────── Навігація ─────────────

    public async Task OpenAsync()
    {
        Logger.LogInformation("Open -> {Url}", Url);
        await Page.GotoAsync(Url, new() { WaitUntil = WaitUntilState.DOMContentLoaded });

        // Рекламні блоки demoqa можуть перекривати елементи
        await Page.EvaluateAsync("""
            () => {
                document.querySelector('#fixedban')?.remove();
                document.querySelector('footer')?.remove();
            }
            """);

        await ShouldBeVisibleAsync(AddButton, "Add button");
        await ShouldBeVisibleAsync(Table, "Web table");
    }

    // ───────────── Дії ─────────────

    public async Task AddRecordAsync(UserRecord user)
    {
        Logger.LogInformation("Add record -> {Email}", user.Email);
        await ClickAsync(AddButton, "Add button");
        await ShouldBeVisibleAsync(Modal, "Registration form");
        await FillFormAsync(user);
        await ClickAsync(SubmitButton, "Submit");
        await Expect(Modal).ToBeHiddenAsync();
    }

    public async Task FillFormAsync(UserRecord user)
    {
        await FillAsync(FirstName, user.FirstName, "First Name");
        await FillAsync(LastName, user.LastName, "Last Name");
        await FillAsync(Email, user.Email, "Email");
        await FillAsync(Age, user.Age, "Age");
        await FillAsync(Salary, user.Salary, "Salary");
        await FillAsync(Department, user.Department, "Department");
    }

    public async Task OpenEditAsync(string rowText)
    {
        await ClickAsync(RowByText(rowText).Locator("span[title='Edit']"), $"Edit '{rowText}'");
        await ShouldBeVisibleAsync(Modal, "Edit form");
    }

    public async Task EditRecordAsync(string rowText, Func<Task> changes)
    {
        await OpenEditAsync(rowText);
        await changes();
        await ClickAsync(SubmitButton, "Submit");
        await Expect(Modal).ToBeHiddenAsync();
    }

    public Task DeleteRecordAsync(string rowText)
        => ClickAsync(RowByText(rowText).Locator("span[title='Delete']"), $"Delete '{rowText}'");

    public Task SearchAsync(string text)
        => FillAsync(SearchBox, text, "Search");

    public Task SortByAsync(string column)
      => ClickAsync(Header(column), $"Sort by '{column}'");

    public async Task OpenAddFormAsync()
    {
        await ClickAsync(AddButton, "Add button");
        await ShouldBeVisibleAsync(Modal, "Registration form");
    }

    public Task SubmitFormAsync()
        => ClickAsync(SubmitButton, "Submit");

    public Task CloseFormAsync()
        => ClickAsync(CloseButton, "Close");

    public Task FillSalaryAsync(string value)
    => FillAsync(Salary, value, "Salary");

    // ───────────── Перевірки ─────────────

    public async Task ShouldHaveRowsCountAsync(int count)
    {
        Logger.LogInformation("Expect rows count -> {Count}", count);
        await ShouldBeVisibleAsync(Table, "Web table");
        await Expect(Rows).ToHaveCountAsync(count);
    }

    public async Task ShouldHaveRecordAsync(UserRecord user)
    {
        Logger.LogInformation("Expect record -> {Email}", user.Email);
        var row = RowByText(user.Email);
        await Expect(row).ToHaveCountAsync(1);

        await Expect(Cell(row, 0)).ToHaveTextAsync(user.FirstName);
        await Expect(Cell(row, 1)).ToHaveTextAsync(user.LastName);
        await Expect(Cell(row, 2)).ToHaveTextAsync(user.Age);
        await Expect(Cell(row, 3)).ToHaveTextAsync(user.Email);
        await Expect(Cell(row, 4)).ToHaveTextAsync(user.Salary);
        await Expect(Cell(row, 5)).ToHaveTextAsync(user.Department);
    }

    public async Task ShouldNotHaveRecordAsync(string rowText)
    {
        Logger.LogInformation("Expect no record -> '{Text}'", rowText);
        await ShouldBeVisibleAsync(Table, "Web table");
        await Expect(RowByText(rowText)).ToHaveCountAsync(0);
    }

    public Task ShouldFormBeOpenAsync() => Expect(Modal).ToBeVisibleAsync();

    public async Task ShouldHaveFormValuesAsync(UserRecord user)
    {
        await Expect(FirstName).ToHaveValueAsync(user.FirstName);
        await Expect(LastName).ToHaveValueAsync(user.LastName);
        await Expect(Email).ToHaveValueAsync(user.Email);
        await Expect(Age).ToHaveValueAsync(user.Age);
        await Expect(Salary).ToHaveValueAsync(user.Salary);
        await Expect(Department).ToHaveValueAsync(user.Department);
    }

    public async Task<List<string>> GetColumnValuesAsync(int columnIndex)
    {
        var values = new List<string>();
        var rows = await Rows.AllAsync();

        foreach (var row in rows)
        {
            var text = await Cell(row, columnIndex).InnerTextAsync();
            values.Add(text.Trim());
        }

        return values;
    }
}