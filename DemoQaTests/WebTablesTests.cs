using PlaywrightTests.Data;
using PlaywrightTests.Pages;


 
namespace PlaywrightTests.Tests;
 
[TestFixture]
public class WebTablesTests: BaseTest
{
    private WebTablesPage _table = null!;
 
    private static readonly UserRecord Cierra =
        new("Cierra", "Vega", "cierra@example.com", "39", "10000", "Insurance");
 
    private static UserRecord NewUser(string suffix = "1") =>
        new("John", "Smith", $"john{suffix}@test.com", "30", "5000", "QA");
 
    [SetUp]
    public async Task OpenPage()
    {
        _table = new WebTablesPage(Page);
        await _table.OpenAsync();
    }
 
    [Test]
    public async Task Default_ShouldContainThreeRecords()
    {
        await _table.ShouldHaveRowsCountAsync(3);
        await _table.ShouldHaveRecordAsync(Cierra);
    }
 
    [Test]
    public async Task AddRecord_ShouldAppearInTable()
    {
        var user = NewUser();
 
        await _table.AddRecordAsync(user);
 
        await _table.ShouldHaveRowsCountAsync(4);
        await _table.ShouldHaveRecordAsync(user);
    }
 
    [Test]
    public async Task AddRecord_WithEmptyForm_ShouldKeepFormOpen()
    {
        await _table.OpenAddFormAsync();
        await _table.SubmitFormAsync();
 
        await _table.ShouldFormBeOpenAsync();
        await _table.ShouldHaveRowsCountAsync(3);
    }
 
    [Test]
    public async Task AddRecord_WithInvalidEmail_ShouldNotSave()
    {
        var user = NewUser() with { Email = "not-an-email" };
 
        await _table.OpenAddFormAsync();
        await _table.FillFormAsync(user);
        await _table.SubmitFormAsync();
 
        await _table.ShouldFormBeOpenAsync();
        await _table.ShouldHaveRowsCountAsync(3);
    }
 
    [Test]
    public async Task EditRecord_ShouldPrefillFormAndUpdateRow()
    {
        await _table.OpenEditAsync("Cierra");
        await _table.ShouldHaveFormValuesAsync(Cierra);
 
        await _table.FillSalaryAsync("99999");
        await _table.SubmitFormAsync();
 
        await _table.ShouldHaveRecordAsync(Cierra with { Salary = "99999" });
        await _table.ShouldHaveRowsCountAsync(3);
    }
 
    [Test]
    public async Task DeleteRecord_ShouldRemoveRow()
    {
        await _table.DeleteRecordAsync("Alden");
 
        await _table.ShouldHaveRowsCountAsync(2);
        await _table.ShouldNotHaveRecordAsync("Alden");
    }
 
    [Test]
    public async Task Search_ShouldFilterRows()
    {
        await _table.SearchAsync("Legal");
 
        await _table.ShouldHaveRowsCountAsync(1);
        await _table.ShouldHaveRecordAsync(
            new("Kierra", "Gentry", "kierra@example.com", "29", "2000", "Legal"));
    }
 
    [Test]
    public async Task Search_WithNoMatches_ShouldShowNoRows()
    {
        await _table.SearchAsync("zzz-not-found");
 
        await _table.ShouldHaveRowsCountAsync(0);
    }
 
    [Test]
    public async Task Search_Cleared_ShouldRestoreAllRows()
    {
        await _table.SearchAsync("Legal");
        await _table.SearchAsync("");
 
        await _table.ShouldHaveRowsCountAsync(3);
    }
 
    [Test]
    public async Task SortByFirstName_ShouldOrderAscending()
    {
        await _table.SortByAsync("First Name");
 
        var names = await _table.GetColumnValuesAsync(0);
        Assert.That(names, Has.Count.EqualTo(3));
        Assert.That(names, Is.EqualTo(names.OrderBy(n => n, StringComparer.Ordinal).ToList()));
    }
}