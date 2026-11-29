using Bogus;
using PlaywrightTests.Data;
 
namespace PlaywrightTests.Helper;
 
public static class UserDataGeneratorFaker
{
    private const string EmailPrefix = "qa";
    private const string EmailDomain = "mailinator.com";
 
    public static class Users
    {
        public static UserData Valid()
        {
            var faker = new Faker("en");
 
            var firstName = faker.Name.FirstName();
            var lastName = faker.Name.LastName();
 
          
            var email = faker.Internet.Email(
                firstName,
                lastName,
                EmailDomain,
                uniqueSuffix: Guid.NewGuid().ToString("N")[..8]);
 
            return new UserData(
                firstName,
                lastName,
                $"{EmailPrefix}.{email}".ToLowerInvariant(),
                GeneratePassword(faker));
        }

        private static string GeneratePassword(Faker faker)
        {
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string lower = "abcdefghijkmnopqrstuvwxyz";
            const string digits = "23456789";
 
            var chars = new List<char>
            {
                faker.Random.String2(1, upper)[0],
                faker.Random.String2(1, lower)[0],
                faker.Random.String2(1, digits)[0]
            };
            chars.AddRange(faker.Random.String2(5, upper + lower + digits));
 
            return new string(faker.Random.Shuffle(chars).ToArray());
        }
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