using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using PlaywrightTests.Utils;
 
namespace PlaywrightTests.Pages;
 
public class PromPaymentPage : BasePage
{
    private readonly IFrameLocator _frame;
 
    public PromPaymentPage(IPage page) : base(page, TestLogger.For<PromPaymentPage>())
    {
        _frame = page.FrameLocator("iframe[src*='widget.rozetkapay.com']");
 
        FrameElement = page.Locator("iframe[src*='widget.rozetkapay.com']");
        CardNumber = _frame.Locator("#cardNumber");
        ExpiryDate = _frame.GetByPlaceholder("MM / РР");
        Cvv = _frame.Locator("input[type='password'], input[placeholder*='•']");
        PayButton = _frame.GetByRole(AriaRole.Button, new() { NameRegex = new(@"Оплатити") });
    }
 
    public ILocator FrameElement { get; }
    public ILocator CardNumber { get; }
    public ILocator ExpiryDate { get; }
    public ILocator Cvv { get; }
    public ILocator PayButton { get; }
 
    public async Task ShouldBeOpenedAsync()
    {
        await ShouldBeVisibleAsync(FrameElement, "Payment iframe");
        await ShouldBeVisibleAsync(CardNumber, "Card number");
    }
 
    public async Task FillCardAsync(string number, string expiry, string cvv)
    {
        Logger.LogInformation("Filling card form");
        await TypeAsync(CardNumber, number, "Card number", isSensitive: true);
        await TypeAsync(ExpiryDate, expiry, "Expiry date", isSensitive: true);
        await TypeAsync(Cvv, cvv, "CVV", isSensitive: true);
    }
 
    public Task ClickPayAsync() => ClickAsync(PayButton, "Pay button");
}