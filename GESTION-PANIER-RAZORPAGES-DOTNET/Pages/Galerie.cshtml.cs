using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Pages;

public class GalerieModel(IProduitService produitService, PanierService panierService) : PageModel
{
    public List<Produit> Produits { get; private set; } = [];

    public void OnGet() => Produits = produitService.GetAll();

    public IActionResult OnPostAddToCart(int id)
    {
        if (!panierService.Ajouter(id))
        {
            return NotFound();
        }

        TempData["Message"] = "Le produit est dans votre panier.";
        return RedirectToPage();
    }
}
