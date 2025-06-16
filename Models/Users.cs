using System.ComponentModel.DataAnnotations;

namespace graduation.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }

        [Required]
        public string? Type { get; set; } // "Customer" or "Store"

        public void SetType(string type)
        {
            Type = type;
        }

        public void SetPassword(string plainPassword)
        {
            Password = HashPassword(plainPassword);
        }

        private static string HashPassword(string password)
        {
            // Simple hash for demonstration (replace with a secure hash in production)
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
