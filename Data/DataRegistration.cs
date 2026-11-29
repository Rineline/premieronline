namespace PlaywrightTests.Data;
 
public static class TestData
{
    public static class ValidUser
    {
        public const string FirstName = "John";
        public const string LastName = "Smith";
        public const string Password = "Test1234";
        public const string EmailDomain = "mailinator.com";
 
    
        public static string UniqueEmail() => $"qa.{Guid.NewGuid():N}@{EmailDomain}";
    }
 
    public static class Placeholders
    {
        public const string Email = "Email: we send your confirmations and receipts here.";
        public const string FirstName = "First Name";
        public const string LastName = "Last Name";
        public const string Password = "Password (8 characters alphanumeric)";
        public const string PasswordRepeat = "Repeat Password";
    }
 
    public static class Titles
    {
        public const string Home =
            "Premier Online - leading provider of online event registration for sports events";
    }
}