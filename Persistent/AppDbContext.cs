using cqrs_and_mediatr.Domain;
using Microsoft.EntityFrameworkCore;

namespace cqrs_and_mediatr.Persistent
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasKey(p => p.Id);
            modelBuilder.Entity<Product>().HasData(
                new Product("iphone 15 pro", "Apple's latest flagship smartphone with a promotion display and improved cameras", 999.99m),
                new Product("Samsung Galaxy S24 Ultra", "Samsung's premium smartphone featuring a high-resolution display and versatile camera system", 1199.99m),
                new Product("Google Pixel 8 Pro", "Google's flagship phone with stock Android experience and advanced AI features", 899.99m)
                );
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("codewithEman");
        }

    }
}
