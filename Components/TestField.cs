using Microsoft.Playwright;
using PlaywrightTests.Pages;
using PlaywrightTests.Utils;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTests.Components;

public class TextFieldComponent : BasePage
{
    private string ElementName { get; }
    public ILocator Input { get; }

    public TextFieldComponent(IPage page, ILocator input, string elementName)
        : base(page, TestLogger.For<TextFieldComponent>())
    {
        Input = input;
        ElementName = elementName;
    }
    
    public async Task FillAsync(string value)
       => await base.FillAsync(Input, value, ElementName);

    public async Task TypeAsync(string value) => await Input.PressSequentiallyAsync(value);


    public async Task ShouldBeVisibleAsync() => await Expect(Input).ToBeVisibleAsync();

    public async Task ShouldHavePlaceholderAsync(string placeholder)
        => await Expect(Input).ToHaveAttributeAsync("placeholder", placeholder);

    public async Task ShouldHaveValueAsync(string value)
    => await base.ShouldHaveValueAsync(
        Input,
        value,
        ElementName);
}