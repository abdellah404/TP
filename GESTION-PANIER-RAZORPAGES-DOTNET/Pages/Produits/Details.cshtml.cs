using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Produits;

public class DetailsModel(ApplicationDbContext db) : PageModel
{
    public Produit Produit { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Produit = await db.Produits.FindAsync(id) ?? new();
        return Produit.Id == 0 ? NotFound() : Page();
    }
}
