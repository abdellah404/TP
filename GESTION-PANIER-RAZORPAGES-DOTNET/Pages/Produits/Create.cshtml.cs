using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Pages.Produits;

public class CreateModel(ApplicationDbContext db, ImageService images) : PageModel
{
    [BindProperty] public Produit Produit { get; set; } = new();
    [BindProperty] public IFormFile? ImageFile { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        if (ImageFile != null)
        {
            try { Produit.ImageUrl = images.Enregistrer(ImageFile); }
            catch (InvalidOperationException ex) { ModelState.AddModelError(nameof(ImageFile), ex.Message); return Page(); }
        }
        Produit.Id = (await db.Produits.MaxAsync(p => (int?)p.Id) ?? 0) + 1;
        db.Produits.Add(Produit);
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
