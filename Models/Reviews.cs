namespace graduation.Models
{
    public class Reviews
    {
        public int Id { get; set; }
        public string? Comment { get; set; }
        private int _rating;
        public int Rating
        {
            get => _rating;
            set
            {
                if (value < 1 || value > 5)
                    throw new ArgumentOutOfRangeException(nameof(Rating), "Rating must be between 1 and 5.");
                _rating = value;
            }
        }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        // Foreign keys
        public int CustomerId { get; set; }
        // Navigation properties
        public Customers? Customer { get; set; }
    }
}
