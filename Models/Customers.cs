namespace graduation.Models
{
    public class Customers
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Password { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        // Foreign keys
        public int User { get; set; }
        // Navigation properties
        public ICollection<Reviews>? Reviews { get; set; }
        public ICollection<Products>? favourite { get; set; }
    }
}
