namespace graduation.Models
{
    public class HomeViewModel
    {
        public List<Products> Products { get; set; } = new List<Products>();
        public List<Categories> Categories { get; set; } = new List<Categories>();

        public List<Stores> Stores { get; set; } = new List<Stores>();
    }
}