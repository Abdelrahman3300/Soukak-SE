using System.Collections.ObjectModel;

namespace graduation.Models
{
    public class Stores
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? LinkLocation { get; set; }
        //LogoUrl 
        public string? LogoUrl { get; set; }
        public string? Description { get; set; }
        public string? TaxNumber { get; set; }
        public string? Password { get; set; }

        // Navigation properties
        public ICollection<Products>? Products { get; set; }
        public ICollection<Locations>? Locations { get; set; }
        public ICollection<Categories>? Category { get; set; }
    }
}
