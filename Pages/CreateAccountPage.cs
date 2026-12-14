using Microsoft.Playwright;
using PlaywrightTests.Components;
using PlaywrightTests.Data;
using static Microsoft.Playwright.Assertions;
using PlaywrightTests.Utils;




namespace PlaywrightTests.Pages;

public class CreateAccountPage : BasePage
{
    private readonly IPage _page;
    private readonly ILocator _form;

    public CreateAccountPage(IPage page)
    : base(page, TestLogger.For<CreateAccountPage>())

    {
        _page = page;
        _form = page.Locator("form").Filter(new()
        {
            Has = page.Locator("input[name='repeatPassword']")
        });

        Email = new TextFieldComponent(
        page, _form.Locator("input[name='email']"), "Email");

        FirstName = new TextFieldComponent(
            page, _form.Locator("input[name='firstName']"), "FirstName");

        LastName = new TextFieldComponent(
            page, _form.Locator("input[name='lastName']"), "LastName");

        Password = new PasswordFieldComponent(
            page, _form.Locator("input[name='password']"), "Password");

        PasswordRepeat = new PasswordFieldComponent(
            page, _form.Locator("input[name='repeatPassword']"), "Password_repeat");
        ContinueButton = _form.GetByRole(AriaRole.Button, new() { Name = "Continue" });
    }

    public TextFieldComponent Email { get; }
    public TextFieldComponent FirstName { get; }
    public TextFieldComponent LastName { get; }
    public PasswordFieldComponent Password { get; }
    public PasswordFieldComponent PasswordRepeat { get; }
    public ILocator ContinueButton { get; }


    public async Task FillFormAsync(string email, string firstName, string lastName, string password)
    {
        await Email.FillAsync(email);
        await FirstName.FillAsync(firstName);
        await LastName.FillAsync(lastName);
        await Password.FillAsync(password);
        await PasswordRepeat.FillAsync(password);
    }

    public Task ClickContinueAsync() => ClickAsync(ContinueButton, "Continue button");



    public async Task ShouldBeVisibleAsync()
    {
        await base.ShouldBeVisibleAsync(_form, "Registration form");
        await Email.ShouldBeVisibleAsync();
        await FirstName.ShouldBeVisibleAsync();
        await LastName.ShouldBeVisibleAsync();
        await Password.ShouldBeVisibleAsync();
        await PasswordRepeat.ShouldBeVisibleAsync();
        await base.ShouldBeVisibleAsync(ContinueButton, "Continue button");
    }

    public async Task ShouldHavePlaceholdersAsync()
    {
        await Email.ShouldHavePlaceholderAsync("Email: we send your confirmations and receipts here.");
        await FirstName.ShouldHavePlaceholderAsync("First Name");
        await LastName.ShouldHavePlaceholderAsync("Last Name");
        await Password.ShouldHavePlaceholderAsync("Password (8 characters alphanumeric)");
        await PasswordRepeat.ShouldHavePlaceholderAsync("Repeat Password");
    }

    public async Task ShouldHaveFormValuesAsync(UserData user)
    {
        await Email.ShouldHaveValueAsync(user.Email);
        await FirstName.ShouldHaveValueAsync(user.FirstName);
        await LastName.ShouldHaveValueAsync(user.LastName);
        await Password.ShouldHaveValueAsync(user.Password);
        await PasswordRepeat.ShouldHaveValueAsync(user.Password);
    }

    public async Task ShouldContinueButtonBeEnabledAsync()
        => await base.ShouldBeEnabledAsync(ContinueButton, "ContinueButton");
}