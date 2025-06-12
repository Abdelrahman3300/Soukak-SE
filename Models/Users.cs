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

        
    }
}
