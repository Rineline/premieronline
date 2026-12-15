using PlaywrightTests.Bdd.Support;
using PlaywrightTests.Data;
using PlaywrightTests.Pages;
using Reqnroll;

namespace PlaywrightTests.Bdd.Steps;

[Binding]
[Scope(Tag = "bdd")]
public sealed class WebTablesSteps
{
    private readonly PlaywrightFixture _fixture;
    private WebTablesPage? _table;

    public WebTablesSteps(PlaywrightFixture fixture) => _fixture = fixture;

    private WebTablesPage WebTable => _table ??= new(_fixture.Page);

    private static UserRecord ReadRecord(Table data)
    {
        var row = data.Rows.Single();
        return new UserRecord(row["FirstName"], row["LastName"], row["Email"],
            row["Age"], row["Salary"], row["Department"]);
    }

    [Given("the web table is open")]
    public Task OpenTable() => WebTable.OpenAsync();

    [When("I add the web table record")]
    public Task AddRecord(Table data) => WebTable.AddRecordAsync(ReadRecord(data));

    [When("I open the web table add form")]
    public Task OpenAddForm() => WebTable.OpenAddFormAsync();

    [When("I fill the web table form with")]
    public Task FillForm(Table data) => WebTable.FillFormAsync(ReadRecord(data));

    [When("I submit the web table form")]
    public Task SubmitForm() => WebTable.SubmitFormAsync();

    [When("I edit web table record {string}")]
    public Task OpenEdit(string name) => WebTable.OpenEditAsync(name);

    [When("I change the web table salary to {string}")]
    public Task ChangeSalary(string salary) => WebTable.FillSalaryAsync(salary);

    [When("I delete web table record {string}")]
    public Task DeleteRecord(string name) => WebTable.DeleteRecordAsync(name);

    [When("I search the web table for {string}")]
    public Task Search(string text) => WebTable.SearchAsync(text);

    [When("I sort the web table by {string}")]
    public Task Sort(string column) => WebTable.SortByAsync(column);

    [Then("the web table contains {int} records")]
    public Task CheckCount(int count) => WebTable.ShouldHaveRowsCountAsync(count);

    [Then("the web table contains the record")]
    public Task CheckRecord(Table data) => WebTable.ShouldHaveRecordAsync(ReadRecord(data));

    [Then("the web table does not contain record {string}")]
    public Task CheckNoRecord(string name) => WebTable.ShouldNotHaveRecordAsync(name);

    [Then("the web table form remains open")]
    public Task CheckFormOpen() => WebTable.ShouldFormBeOpenAsync();

    [Then("the web table form contains")]
    public Task CheckFormValues(Table data) => WebTable.ShouldHaveFormValuesAsync(ReadRecord(data));

    [Then("the web table first names are in ascending ordinal order")]
    public async Task CheckFirstNameOrder()
    {
        var names = await WebTable.GetColumnValuesAsync(0);
        Assert.That(names, Is.EqualTo(names.OrderBy(n => n, StringComparer.Ordinal).ToList()));
    }
}
