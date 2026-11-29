namespace PlaywrightTests.Data;
 
public record UserData(string FirstName, string LastName, string Email, string Password);
 
public record TitlesModel(string Home);
 
public record PlaceholdersModel(
    string Email,
    string FirstName,
    string LastName,
    string Password,
    string PasswordRepeat);
 
public record TestDataModel(
    string EmailPrefix,
    string EmailDomain,
    TitlesModel Titles,
    PlaceholdersModel Placeholders,
    Dictionary<string, UserData> Users);