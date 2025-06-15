using Microsoft.EntityFrameworkCore;
using graduation.Models;

namespace graduation.Models
{
    public class graduationDbContext : DbContext
    {
        public graduationDbContext(DbContextOptions<graduationDbContext> options)
            : base(options) { }

        public DbSet<Products> Products { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Stores> Stores { get; set; }
        public DbSet<Reviews> Reviews { get; set; }
        public DbSet<graduation.Models.Customers> Customers { get; set; } = default!;
        public DbSet<graduation.Models.Locations> Locations { get; set; } = default!;
        public DbSet<graduation.Models.Users> Users { get; set; } = default!;
        // Add other DbSets as needed
    }
}
