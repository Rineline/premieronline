using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTests.Components;

public class DropdownComponent
{
    private readonly ILocator _input;

    public DropdownComponent(ILocator input)
    {
        _input = input;
    }

    public async Task OpenAsync()
    {
        await _input.ClickAsync();
    }

    public async Task CloseAsync()
    {
        await _input.PressAsync("Escape");
    }

    public async Task SearchAsync(string value)
    {
        await _input.FillAsync(value);
    }

    public async Task ShouldBeVisibleAsync()
    {
        await Expect(_input).ToBeVisibleAsync();
    }

    public async Task ShouldBeEnabledAsync()
    {
        await Expect(_input).ToBeEnabledAsync();
    }

    public async Task ShouldBeExpandedAsync()
    {
        await Expect(_input)
            .ToHaveAttributeAsync("aria-expanded", "true");
    }

    public async Task ShouldBeCollapsedAsync()
    {
        await Expect(_input)
            .ToHaveAttributeAsync("aria-expanded", "false");
    }
}