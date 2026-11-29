using Microsoft.Playwright;
using PlaywrightTests.Components;
using PlaywrightTests.Data;
using static Microsoft.Playwright.Assertions;


namespace PlaywrightTests.Pages;

public class CreateAccountPage
{
    private readonly IPage _page;
    private readonly ILocator _form;

    public CreateAccountPage(IPage page)
    {
        _page = page;
        _form = page.Locator("form[action$='create_profile.php']");

        Email = new TextFieldComponent(_form.Locator("#email"));
        FirstName = new TextFieldComponent(_form.Locator("#first_name"));
        LastName = new TextFieldComponent(_form.Locator("#last_name"));
        Password = new PasswordFieldComponent(_form.Locator("#password"));
        PasswordRepeat = new PasswordFieldComponent(_form.Locator("#password_repeat"));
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

    public async Task ClickContinueAsync() => await ContinueButton.ClickAsync();


    public async Task ShouldBeVisibleAsync()
    {
        await Expect(_form).ToBeVisibleAsync();
        await Email.ShouldBeVisibleAsync();
        await FirstName.ShouldBeVisibleAsync();
        await LastName.ShouldBeVisibleAsync();
        await Password.ShouldBeVisibleAsync();
        await PasswordRepeat.ShouldBeVisibleAsync();
        await Expect(ContinueButton).ToBeVisibleAsync();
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
        => await Expect(ContinueButton).ToBeEnabledAsync();
}