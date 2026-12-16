using PlaywrightTests.Pages;
using Microsoft.Playwright.NUnit;
using PlaywrightTests.Components;



namespace PlaywrightTests.Tests;

[TestFixture]
public class HomePageTests : PlaywrightTests.Utils.ArtifactPageTest
{
    private HomePage _home = null!;
   //
    private HeaderComponent _headerComponent = null!;

    [SetUp]
    public async Task SetUp()
    {
        _home = new HomePage(Page);
        _headerComponent = new HeaderComponent(Page);
        await _home.OpenAsync();
       
    }
    [Test]
    public async Task CheckUrl()
    {
         await _home.HomeTitleAsync();
                
    }

    [Test]
        public async Task ChecKHeader()
    {
         await _headerComponent.ClickSingInButton();
      
    }
}