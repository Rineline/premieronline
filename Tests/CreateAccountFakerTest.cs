using Microsoft.Playwright.NUnit;
using PlaywrightTests.Data;
using PlaywrightTests.Pages;
using PlaywrightTests.Components;
using PlaywrightTests.Helper;

namespace PlaywrightTests.Tests;

[TestFixture]
public class CreateAccountFakerTests : PageTest
{
    private HomePage _home = null!;
    private CreateAccountPage _create = null!;
    private HeaderComponent _headerComponent = null!;


    [SetUp]
    public async Task SetUp()
    {
        _home = new HomePage(Page);
        _create = new CreateAccountPage(Page);
        _headerComponent = new HeaderComponent(Page);

        await _home.OpenAsync();
        await _headerComponent.ClickCreateAccountButton();

    }

    [Test]
    public async Task Form_AcceptsValidFakerData()
    {
        var user = UserDataGeneratorFaker.Users.Valid();

        await _create.FillFormAsync(
              user.Email,
              user.FirstName,
              user.LastName,
              user.Password);

        await _create.ShouldHaveFormValuesAsync(user);
        await _create.ShouldContinueButtonBeEnabledAsync();

        TestContext.Out.WriteLine("Registration form data:");
        TestContext.Out.WriteLine($"Email: {user.Email}");
        TestContext.Out.WriteLine($"First Name: {user.FirstName}");
        TestContext.Out.WriteLine($"Last Name: {user.LastName}");
        TestContext.Out.WriteLine($"Password: {user.Password}");
        TestContext.Out.WriteLine($"Repeat Password: {user.Password}");
    }


}