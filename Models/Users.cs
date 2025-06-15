using System.Security.Cryptography;
using System.Text;

namespace graduation.Models
{
    public class Users
    {
        public int Id { get; set; }
        public string? Type { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }

        public void SetType(string type)
        {
            if (type == "admin" || type == "customer" || type == "store")
            {
                Type = type;
            }
            else
            {
                throw new ArgumentException("Type must be 'admin', 'customer', or 'store'.");
            }
        }

        public void SetPassword(string plainPassword)
        {
            Password = HashPassword(plainPassword);
        }

        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
