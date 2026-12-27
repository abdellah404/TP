using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Pages.Produits;

public class EditModel(ApplicationDbContext db, ImageService images) : PageModel
{
    [BindProperty] public Produit Produit { get; set; } = new();
    [BindProperty] public IFormFile? ImageFile { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Produit = await db.Produits.FindAsync(id) ?? new();
        return Produit.Id == 0 ? NotFound() : Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var existing = await db.Produits.FindAsync(Produit.Id);
        if (existing == null) return NotFound();
        existing.Nom = Produit.Nom;
        existing.Prix = Produit.Prix;
        existing.Stock = Produit.Stock;
        existing.Categorie = Produit.Categorie;
        existing.Description = Produit.Description;
        if (ImageFile != null)
        {
            try { existing.ImageUrl = images.Enregistrer(ImageFile); }
            catch (InvalidOperationException ex) { ModelState.AddModelError(nameof(ImageFile), ex.Message); return Page(); }
        }
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
