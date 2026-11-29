using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;
 
namespace PlaywrightTests.Components;
 
public class TextFieldComponent
{
    public TextFieldComponent(ILocator input)
    {
        Input = input;
    }
 
    public ILocator Input { get; }
 

    public async Task FillAsync(string value) => await Input.FillAsync(value);
 

    public async Task TypeAsync(string value) => await Input.PressSequentiallyAsync(value);
 
  
    public async Task ShouldBeVisibleAsync() => await Expect(Input).ToBeVisibleAsync();
 
    public async Task ShouldHavePlaceholderAsync(string placeholder)
        => await Expect(Input).ToHaveAttributeAsync("placeholder", placeholder);
 
    public async Task ShouldHaveValueAsync(string value)
        => await Expect(Input).ToHaveValueAsync(value);
}