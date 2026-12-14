using Microsoft.Playwright;
using PlaywrightTests.Pages;
using PlaywrightTests.Utils;
using static Microsoft.Playwright.Assertions;



namespace PlaywrightTests.Components;

public class PasswordFieldComponent : BasePage
{
    private string ElementName { get; }
    public PasswordFieldComponent(
       IPage page,
       ILocator input,
       string elementName)
       : base(page, TestLogger.For<PasswordFieldComponent>())
    {
        Input = input;
        Container = input.Locator("xpath=../..");
        ElementName = elementName;
    }

    public ILocator Input { get; }
    private ILocator Container { get; }
    public ILocator ToggleButton =>
    Container.GetByRole(AriaRole.Button);

    public async Task FillAsync(string value)
     => await base.FillAsync(
         Input,
         value,
         ElementName,
         isSensitive: true);

      public async Task ToggleVisibilityAsync()
    => await base.ClickAsync(
        ToggleButton,
        $"{ElementName} visibility toggle");

    public async Task ShouldBeVisibleAsync()
    {
        await base.ShouldBeVisibleAsync(
            Input,
            ElementName);

        await base.ShouldBeVisibleAsync(
            ToggleButton,
            $"{ElementName} visibility toggle");
    }

    public async Task ShouldHavePlaceholderAsync(string placeholder)
      => await base.ShouldHavePlaceholderAsync(
          Input,
          placeholder,
          ElementName);

    public async Task ShouldBeMaskedAsync()
        => await Expect(Input).ToHaveAttributeAsync("type", "password");

    public async Task ShouldBeRevealedAsync()
        => await Expect(Input).ToHaveAttributeAsync("type", "text");

    public async Task ShouldHaveValueAsync(string value)
        => await base.ShouldHaveValueAsync(
            Input,
            value,
            ElementName,
            isSensitive: true);
}