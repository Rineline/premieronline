using PlaywrightTests.Bdd.Support;
using PlaywrightTests.Components;
using PlaywrightTests.Data;
using PlaywrightTests.Helper;
using PlaywrightTests.Pages;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTests.Bdd.Steps;

[Binding]
[Scope(Tag = "bdd")]
public sealed class CreateAccountSteps
{
    private readonly PlaywrightFixture _fixture;
    private CreateAccountPage? _registration;
    private HeaderComponent? _header;
    private UserData? _user;
    private string? _urlBefore;

    public CreateAccountSteps(PlaywrightFixture fixture) => _fixture = fixture;

    private CreateAccountPage Registration => _registration ??= new(_fixture.Page);
    private HeaderComponent Header => _header ??= new(_fixture.Page);
    private UserData User => _user ?? throw new InvalidOperationException("Fill registration first.");

    [Given("I open account registration from the header")]
    public Task OpenRegistration() => Header.ClickCreateAccountButton();

    [When("I fill account registration with {string} user data")]
    public async Task FillRegistration(string source)
    {
        _urlBefore = _fixture.Page.Url;
        _user = source switch
        {
            "reference" => new UserData(TestData.ValidUser.FirstName, TestData.ValidUser.LastName,
                TestData.ValidUser.UniqueEmail(), TestData.ValidUser.Password),
            "generated" => UserDataGenerator.Users.Valid(),
            "faker" => UserDataGeneratorFaker.Users.Valid(),
            _ => throw new ArgumentException($"Unknown user data source: {source}", nameof(source))
        };
        await Registration.FillFormAsync(User.Email, User.FirstName, User.LastName, User.Password);
    }

    [Then("the account registration contains the entered user data")]
    public Task CheckValues() => Registration.ShouldHaveFormValuesAsync(User);

    [Then("the account registration form is visible")]
    public Task CheckVisible() => Registration.ShouldBeVisibleAsync();

    [Then("the account registration Continue button is enabled")]
    public Task CheckContinue() => Registration.ShouldContinueButtonBeEnabledAsync();

    [Then("the account registration fields have the expected placeholders")]
    public Task CheckPlaceholders() => Registration.ShouldHavePlaceholdersAsync();

    [When("I submit account registration")]
    public Task Submit() => Registration.ClickContinueAsync();

    [Then("the account registration URL has changed")]
    public Task CheckUrlChanged() => Expect(_fixture.Page).Not.ToHaveURLAsync(
        _urlBefore ?? throw new InvalidOperationException("Fill registration first."));
}
