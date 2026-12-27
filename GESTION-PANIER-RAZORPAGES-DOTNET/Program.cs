using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=produits.db";

// AddDbContext enregistre le contexte EF Core avec une durée de vie Scoped par requête.
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));
// Les pages d'administration /Produits utilisent ce contexte sur la même base SQLite.
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connection));
builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();
// Injection : une page reçoit l'interface, et ASP.NET crée l'implémentation enregistrée.
// Cela évite de faire new ProduitService(...) dans chaque page.
builder.Services.AddScoped<IProduitService, ProduitService>();
builder.Services.AddScoped<ImageService>();
builder.Services.AddScoped<PanierService>();

var app = builder.Build();
Directory.CreateDirectory(Path.Combine(app.Environment.WebRootPath ?? "wwwroot", "storage"));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();
app.MapGet("/", () => Results.Redirect("/Galerie"));
app.Run();
