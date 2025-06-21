namespace graduation.Models
{
    public class Products
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }

        public int IdStore { get; set; }

        // Navigation properties
        public ICollection<Stores>? Store { get; set; }
        public ICollection<Categories>? Category { get; set; }
        public ICollection<Reviews>? Reviews { get; set; }
        
    }
}
