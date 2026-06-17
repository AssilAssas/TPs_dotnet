using Microsoft.EntityFrameworkCore;
using TP04_Architecture_Services_Layout.Models;

namespace TP04_Architecture_Services_Layout.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
}
