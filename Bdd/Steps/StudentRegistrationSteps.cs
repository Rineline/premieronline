using PlaywrightTests.Bdd.Support;
using PlaywrightTests.Data;
using PlaywrightTests.Pages;
using Reqnroll;

namespace PlaywrightTests.Bdd.Steps;

[Binding]
[Scope(Tag = "bdd")]
public sealed class StudentRegistrationSteps
{
    private readonly PlaywrightFixture _fixture;
    private RegistrationFormPage? _registration;

    public StudentRegistrationSteps(PlaywrightFixture fixture) => _fixture = fixture;

    private RegistrationFormPage Registration => _registration ??= new(_fixture.Page);

    [Given("the student registration form is open")]
    public Task OpenForm() => Registration.OpenStudentFormRegistrationAsync();

    [When("I select {string} as the student hobby")]
    public Task SelectHobby(Hobby hobby) => Registration.SelectHobbiesAsync(hobby);

    [Then("only {string} is selected as the student hobby")]
    public Task CheckHobby(Hobby hobby) => Registration.ShouldHaveHobbiesAsync(hobby);

    [When("I upload student picture {string}")]
    public Task UploadPicture(string fileName) => Registration.UploadPictureAsync(fileName);

    [Then("student picture {string} is selected")]
    public Task CheckPicture(string fileName) => Registration.ShouldHavePictureAsync(fileName);

    [When("I enter the student current address")]
    public Task FillAddress(string address) => Registration.FillCurrentAddressAsync(address);

    [Then("the student current address is")]
    public Task CheckAddress(string address) => Registration.ShouldHaveCurrentAddressAsync(address);
}
