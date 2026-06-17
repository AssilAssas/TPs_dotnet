using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TP03_EFCore_Relations_SeedData.Models;

namespace TP03_EFCore_Relations_SeedData.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<MembershipType> membershiptypes { get; set; }
        public DbSet<Customer> customers { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder model)
        {
            base.OnModelCreating(model);

            // --- Seed MembershipTypes ---
            model.Entity<MembershipType>().HasData(
                new MembershipType { Id = 1, Name = "Membership 1", SignUpFee = 0,   DurationInMonth = 0,  DiscountRate = 0  },
                new MembershipType { Id = 2, Name = "Membership 2", SignUpFee = 30,  DurationInMonth = 1,  DiscountRate = 10 },
                new MembershipType { Id = 3, Name = "Membership 3", SignUpFee = 90,  DurationInMonth = 3,  DiscountRate = 20 },
                new MembershipType { Id = 4, Name = "Membership 4", SignUpFee = 300, DurationInMonth = 12, DiscountRate = 30 }
            );

            // --- Seed Genres from Genres.json ---
            // JsonSerializer.Deserialize converts the JSON file content into a List<Genre>
            string genreJsonPath = Path.Combine(AppContext.BaseDirectory, "Genres.json");

            // Fallback to project directory if not found in output directory
            if (!File.Exists(genreJsonPath))
                genreJsonPath = "Genres.json";

            if (File.Exists(genreJsonPath))
            {
                string genreJson = File.ReadAllText(genreJsonPath);
                List<Genre>? genres = JsonSerializer.Deserialize<List<Genre>>(genreJson);

                if (genres != null)
                {
                    foreach (Genre g in genres)
                        model.Entity<Genre>().HasData(g);
                }
            }

            // --- Relations ---
            // MembershipType 1:N Customer
            model.Entity<Customer>()
                .HasOne(c => c.Membershiptype)
                .WithMany(m => m.Customers)
                .HasForeignKey(c => c.MembershiptypeID)
                .OnDelete(DeleteBehavior.Restrict);

            // Genre 1:N Movie
            model.Entity<Movie>()
                .HasOne(m => m.Genre)
                .WithMany(g => g.Movies)
                .HasForeignKey(m => m.GenreId)
                .OnDelete(DeleteBehavior.Restrict);

            // Customer optional 1:N Movie
            model.Entity<Movie>()
                .HasOne(m => m.Customer)
                .WithMany(c => c.Movies)
                .HasForeignKey(m => m.CustomerId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
