using Microsoft.EntityFrameworkCore;
using TP02_EFCore_CRUD.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// SQLite — fonctionne sans installation de serveur (par défaut pour VS Code)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// SQL Server — décommenter et remplacer la ligne SQLite pour utiliser SQL Server :
// builder.Services.AddDbContext<ApplicationDbContext>(options =>
//     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// ConnectionString SQL Server dans appsettings.json :
// "DefaultConnection": "Data Source=(localdb)\\mssqllocaldb;Database=TP02MoviesDB;Integrated Security=True"

var app = builder.Build();

// Seeding : initialise la base avec les données de départ au premier lancement
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    DbInitializer.Initialize(context);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movie}/{action=Index}/{id?}");

app.Run();
