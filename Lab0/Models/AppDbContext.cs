using Microsoft.EntityFrameworkCore;

namespace Lab0.Models;

public class AppDbContext : DbContext
{
    public DbSet<Post> Posts { get; set; }
    public DbSet<Category> Categories { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // uni
        optionsBuilder.UseSqlite(@"Data Source=d:\data\Posts-gr1.db");
    
        // private laptop
         //optionsBuilder.UseSqlite("Data Source=Data/Contacts-gr1.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>()
            .HasData(
                new Category { Id = 1, Name = "Ogólne", Description = "Posty ogólne" },
                new Category { Id = 2, Name = "Tech", Description = "Nowości technologiczne" },
                new Category { Id = 3, Name = "Lifestyle", Description = "Styl życia" }
            );
        
        modelBuilder.Entity<Post>()
            .HasData(
                new Post()
                {
                    Id = 1,
                    Content = "ala ma kota",
                    Author = "ewa12",
                    Posted = new DateTime(2025, 9, 11),
                    CategoryId = 1,
                },
                new Post()
                {
                    Id = 2,
                    Content = "nie ma już psa",
                    Author = "piotreW",
                    Posted = new DateTime(2025, 11, 20),
                    Tags = "pieski",
                    Comments = "so sad",
                    CategoryId = 1,
                },
                new Post()
                {
                    Id = 3,
                    Content = "pozdrowienia z wakacji",
                    Author = "crazy_woman123",
                    Posted = new DateTime(2025, 7, 15),
                    CategoryId = 3,
                }
            );
    }
}