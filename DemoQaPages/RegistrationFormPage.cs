using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using PlaywrightTests.Utils;
using PlaywrightTests.Data;
using static Microsoft.Playwright.Assertions;
using System.Globalization;
using PlaywrightTests.Components;

namespace PlaywrightTests.Pages;

public class RegistrationFormPage : BasePage
{
    private const string Url = "https://demoqa.com/automation-practice-form";
    public RegistrationFormPage(IPage page)
       : base(page, TestLogger.For<RegistrationFormPage>())
    {

        Form = page.Locator("#userForm");
        FirstName = Form.Locator("#firstName");
        LastName = Form.Locator("#lastName");
        UserEmail = Form.Locator("#userEmail");
        MobileNumber = Form.Locator("#userNumber");
        DateOfBirth = Form.Locator("#dateOfBirthInput");
        MonthSelect = Page.Locator(".react-datepicker__month-select");
        YearSelect = Page.Locator(".react-datepicker__year-select");
        Subject = Page.Locator("#subjectsInput");
        Picture = Form.Locator("#uploadPicture");
        CurrentAddress = Form.Locator("#currentAddress");
        State = Form.Locator("#react-select-3-input");
        City = Form.Locator("#react-select-4-input");

    }

    public ILocator Form { get; }
    public ILocator FirstName { get; }
    public ILocator LastName { get; }
    public ILocator UserEmail { get; }
    public ILocator MobileNumber { get; }
    public ILocator DateOfBirth { get; }
    private ILocator MonthSelect { get; }
    private ILocator YearSelect { get; }
    public ILocator Subject { get; }
    public ILocator Picture { get; }
    public ILocator CurrentAddress { get; }
    public ILocator State { get; }
    public ILocator City { get; }

    // ───────────── Динамічні локатори ─────────────
    private ILocator GenderRadio(Gender gender)
        => Form.Locator($"input[name='gender'][value='{gender}']");
    private ILocator CalendarDay(int day)
        => Page.Locator(
            $".react-datepicker__day--{day:D3}:not(.react-datepicker__day--outside-month)");
    private ILocator HobbyCheckbox(Hobby hobby)
    => Form.Locator($"#hobbies-checkbox-{(int)hobby}");

    // ───────────── Навігація ─────────────

    public async Task OpenStudentFormRegistrationAsync()
    {
        Logger.LogInformation("Open -> {Url}", Url);

        await Page.GotoAsync(Url, new()
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });

        await ShouldHaveUrlAsync(Url);
        await ShouldBeVisibleAsync(Form, "Student Registration Form");
    }
    //--------------- ДІЇ------------
    
    public async Task SelectGenderAsync(Gender gender)
    {
        await GenderRadio(gender).CheckAsync();
    }

    public async Task SelectDateOfBirthAsync(DateTime date)
    {
        await ClickAsync(DateOfBirth, "Date of Birth");

        await MonthSelect.SelectOptionAsync(
            (date.Month - 1).ToString());

        await YearSelect.SelectOptionAsync(
            date.Year.ToString());

        await ClickAsync(
            CalendarDay(date.Day),
            $"Calendar day: {date.Day}");
    }

    public async Task SelectHobbiesAsync(params Hobby[] hobbies)
    {
        foreach (var hobby in Enum.GetValues<Hobby>())
        {
            await HobbyCheckbox(hobby)
                .SetCheckedAsync(hobbies.Contains(hobby));
        }
    }

    public async Task UploadPictureAsync(string fileName)
    {
        var filePath = Path.Combine(
            AppContext.BaseDirectory,
            "TestFiles",
            fileName);

        Logger.LogInformation(
            "Upload picture -> {FileName}", fileName);

        await Picture.SetInputFilesAsync(filePath);
    }

    public Task FillCurrentAddressAsync(string address)
    => FillAsync(CurrentAddress, address, "Current Address");

    // ------------ПЕРЕВІРКИ-------------------------------
    //-- gender ---
    public async Task ShouldHaveGenderAsync(Gender gender)
    {
        await Expect(GenderRadio(gender)).ToBeCheckedAsync();
    }
    // --- date ---
    public Task ShouldHaveDateOfBirthAsync(DateTime date)
    {
        var expectedDate = date.ToString(
            "dd MMM yyyy",
            CultureInfo.InvariantCulture);

        return ShouldHaveValueAsync(
            DateOfBirth,
            expectedDate,
            "Date of Birth");
    }
    //--- hobbies ---
    public async Task ShouldHaveHobbiesAsync(params Hobby[] hobbies)
    {
        foreach (var hobby in Enum.GetValues<Hobby>())
        {
            await Expect(HobbyCheckbox(hobby))
                .ToBeCheckedAsync(new()
                {
                    Checked = hobbies.Contains(hobby)
                });
        }
    }
    // --- file ---
    public Task ShouldHavePictureAsync(string fileName)
        => ShouldHaveValueAsync(
            Picture,
            $@"C:\fakepath\{fileName}",
            "Picture");

    //---- adress--------
    public Task ShouldHaveCurrentAddressAsync(string address)
    => ShouldHaveValueAsync(
        CurrentAddress,
        address.ReplaceLineEndings("\n"),
        "Current Address");

    public Task ShouldHaveAddressPlaceholderAsync()
    => ShouldHavePlaceholderAsync(
        CurrentAddress,
        "Current Address",
        "Current Address");

    public Task ClearCurrentAddressAsync()
    => ClearAsync(CurrentAddress, "Current Address");
}