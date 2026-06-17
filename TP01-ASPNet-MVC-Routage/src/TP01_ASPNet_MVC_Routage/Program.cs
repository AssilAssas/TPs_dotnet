var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// --- Attribute Routing ---
// Handles actions decorated with [HttpGet], [Route], etc.
// Example: MovieController.ByRelease uses [HttpGet("Movie/released/{year}/{month}")]
app.MapControllers();

// --- Convention-based Routing ---
// Alternative to attribute routing for ByRelease (uncomment to use instead of [HttpGet] attribute):
// app.MapControllerRoute(
//     name: "movieByRelease",
//     pattern: "Movie/released/{year}/{month}",
//     defaults: new { controller = "Movie", action = "ByRelease" });

// Default convention route: /{controller}/{action}/{id?}
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
