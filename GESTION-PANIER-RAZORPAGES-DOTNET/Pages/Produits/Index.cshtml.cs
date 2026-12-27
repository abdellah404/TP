using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages.Produits;

public class IndexModel(ApplicationDbContext db) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? SearchNom { get; set; }
    [BindProperty(SupportsGet = true)] public decimal? PrixMax { get; set; }
    [BindProperty(SupportsGet = true)] public string? EtatStock { get; set; }
    public List<Produit> Produits { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var query = db.Produits.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(SearchNom))
            query = query.Where(p => p.Nom.ToUpper().Contains(SearchNom.Trim().ToUpper()));
        if (PrixMax.HasValue) query = query.Where(p => p.Prix <= PrixMax.Value);
        if (EtatStock == "en_stock") query = query.Where(p => p.Stock > 0);
        if (EtatStock == "rupture") query = query.Where(p => p.Stock == 0);
        Produits = await query.OrderBy(p => p.Id).ToListAsync();
    }
}
