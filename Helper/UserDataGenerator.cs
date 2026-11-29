
using PlaywrightTests.Data;

namespace PlaywrightTests.Helper;
 
public static class UserDataGenerator
{
    private const string EmailPrefix = "qa";
    private const string EmailDomain = "mailinator.com";
 
    public static class Users
    {
        private static readonly string[] FirstNames =
        {
            "Oliver", "Emma", "Liam", "Sophia", "Noah", "Isabella",
            "James", "Charlotte", "Daniel", "Amelia", "Lucas", "Grace",
            "Henry", "Olivia", "Samuel", "Hannah", "Benjamin", "Chloe"
        };
 
        private static readonly string[] LastNames =
        {
            "Smith", "Johnson", "Brown", "Taylor", "Anderson", "Thompson",
            "Walker", "Harris", "Clark", "Lewis", "Young", "Hall",
            "Wright", "Turner", "Parker", "Collins", "Morgan", "Bennett"
        };
 
   
        public static UserData Valid()
        {
            var firstName = Pick(FirstNames);
            var lastName = Pick(LastNames);
            var suffix = Guid.NewGuid().ToString("N")[..8];
 
         
            var email = $"{EmailPrefix}.{firstName}.{lastName}.{suffix}@{EmailDomain}"
                .ToLowerInvariant();
 
            return new UserData(firstName, lastName, email, GeneratePassword());
        }
 
        private static string Pick(string[] values)
            => values[Random.Shared.Next(values.Length)];
 
     
        private static string GeneratePassword()
        {
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string lower = "abcdefghijkmnopqrstuvwxyz";
            const string digits = "23456789";
            const string all = upper + lower + digits;
 
            var chars = new List<char>
            {
                upper[Random.Shared.Next(upper.Length)],
                lower[Random.Shared.Next(lower.Length)],
                digits[Random.Shared.Next(digits.Length)]
            };
 
            while (chars.Count < 8)
                chars.Add(all[Random.Shared.Next(all.Length)]);
 
            return new string(chars.OrderBy(_ => Random.Shared.Next()).ToArray());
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