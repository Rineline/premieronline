using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
 
namespace PlaywrightTests.Components;
 
public class PasswordFieldComponent
{
    public PasswordFieldComponent(ILocator input)
    {
        Input = input;
        Container = input.Locator("xpath=..");
    }
 
    public ILocator Input { get; }
    private ILocator Container { get; }
    public ILocator ToggleButton => Container.Locator(".togglePassword");

    public async Task FillAsync(string value) => await Input.FillAsync(value);
    public async Task ToggleVisibilityAsync() => await ToggleButton.ClickAsync();

    public async Task ShouldBeVisibleAsync()
    {
        await Expect(Input).ToBeVisibleAsync();
        await Expect(ToggleButton).ToBeVisibleAsync();
    }
 
    public async Task ShouldHavePlaceholderAsync(string placeholder)
        => await Expect(Input).ToHaveAttributeAsync("placeholder", placeholder);
 
    public async Task ShouldBeMaskedAsync()
        => await Expect(Input).ToHaveAttributeAsync("type", "password");
 
    public async Task ShouldBeRevealedAsync()
        => await Expect(Input).ToHaveAttributeAsync("type", "text");
        public async Task ShouldHaveValueAsync(string value)
    => await Expect(Input).ToHaveValueAsync(value);
}