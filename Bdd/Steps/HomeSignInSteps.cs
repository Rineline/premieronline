using PlaywrightTests.Bdd.Support;
using PlaywrightTests.Components;
using PlaywrightTests.Pages;
using Reqnroll;

namespace PlaywrightTests.Bdd.Steps;

[Binding]
[Scope(Tag = "bdd")]
public sealed class HomeSignInSteps
{
    private readonly PlaywrightFixture _fixture;
    private HomePage? _home;
    private HeaderComponent? _header;

    public HomeSignInSteps(PlaywrightFixture fixture)
    {
        _fixture = fixture;
    }

    private HomePage Home => _home ??= new HomePage(_fixture.Page);
    private HeaderComponent Header => _header ??= new HeaderComponent(_fixture.Page);

    [Given("the home page is open with the expected title")]
    public async Task GivenTheHomePageIsOpenWithTheExpectedTitle()
    {
        await Home.OpenAsync();
        await Home.HomeTitleAsync();
    }

    [When("I click Sign in in the header")]
    public Task WhenIClickSignInInTheHeader() => Header.ClickSingInButton();
}
