using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Pages;

public class PanierModel(PanierService panierService, AppDbContext db) : PageModel
{
    public List<LigneAffichee> Lignes { get; private set; } = [];
    public decimal Total => Lignes.Sum(ligne => ligne.SousTotal);

    public record LigneAffichee(Produit Produit, int Quantite)
    {
        public decimal SousTotal => Produit.Prix * Quantite;
    }

    public void OnGet()
    {
        var quantites = panierService.GetPanier()
            .ToDictionary(ligne => ligne.ProduitId, ligne => ligne.Quantite);

        if (quantites.Count == 0)
        {
            return;
        }

        var ids = quantites.Keys.ToArray();

        var produits = db.Produits
            .Where(produit => ids.Contains(produit.Id))
            .OrderBy(produit => produit.Nom)
            .ToList();

        Lignes = produits
            .Select(produit => new LigneAffichee(produit, quantites[produit.Id]))
            .ToList();
    }

    public IActionResult OnPostModifyQuantity(int id, [FromForm] int? quantite)
    {
        if (ModelState.IsValid && quantite.HasValue)
        {
            panierService.ModifierQuantite(id, quantite.Value);
        }
        else
        {
            TempData["Erreur"] = "Saisissez une quantité entière.";
        }

        return RedirectToPage();
    }

    public IActionResult OnPostRemoveFromCart(int id)
    {
        panierService.Supprimer(id);
        return RedirectToPage();
    }
}
