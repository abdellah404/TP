using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Produits;

public class DeleteModel(ApplicationDbContext db) : PageModel
{
    [BindProperty] public Produit Produit { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Produit = await db.Produits.FindAsync(id) ?? new();
        return Produit.Id == 0 ? NotFound() : Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var existing = await db.Produits.FindAsync(id);
        if (existing == null) return NotFound();
        db.Produits.Remove(existing);
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
