using PlaywrightTests.Data;
using PlaywrightTests.Pages;


 
namespace PlaywrightTests.Tests;
 
[TestFixture]
public class RegistrationFormTests: BaseTest
{
private RegistrationFormPage _registration = null!;

[SetUp]
public async Task OpenPage()
{
    _registration = new RegistrationFormPage(Page);

    await _registration.OpenStudentFormRegistrationAsync();
}

[Test]
public async Task SelectHobbies()
{
await _registration.SelectHobbiesAsync(Hobby.Sports);
await _registration.ShouldHaveHobbiesAsync(Hobby.Sports);
}

[Test]
public async Task Picture_ShouldBeUploaded()
{
    const string fileName = "photo.jpg";

    await _registration.UploadPictureAsync(fileName);
    await _registration.ShouldHavePictureAsync(fileName);
}

[Test]
public async Task CurrentAddress_ShouldAcceptSingleLineText()
{
    var address = "Ukraine, Dnipro, Street, 15";

    await _registration.FillCurrentAddressAsync(address);

    await _registration.ShouldHaveCurrentAddressAsync(address);
}

[Test]
public async Task CurrentAddress_ShouldAcceptMultilineText()
{
    var address = """
        Ukraine
        Dnipro
        Street, 15
        Apartment 25
        """;

    await _registration.FillCurrentAddressAsync(address);

    await _registration.ShouldHaveCurrentAddressAsync(address);
}
}