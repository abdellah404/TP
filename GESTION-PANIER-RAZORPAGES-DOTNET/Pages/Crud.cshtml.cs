using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Pages;

public class CrudModel(IProduitService service, ImageService images) : PageModel
{
    private readonly IProduitService service = service;
    private readonly ImageService images = images;

    public List<Produit> Produits { get; set; } = new();

    [BindProperty]
    public Produit Produit { get; set; } = new();

    [BindProperty]
    public IFormFile? Image { get; set; }

    public bool ModeEdition => Produit.Id != 0;

    // READ : OnGet charge les données avant l'affichage Razor.
    public void OnGet() => ChargerProduits();

    // CREATE / Model Binding / OnPost : Razor lie le formulaire à Produit.
    public IActionResult OnPostAjouter()
    {
        Produit.Id = 0;

        if (!ModelState.IsValid)
        {
            return RetourAvecProduits();
        }

        if (!EnregistrerImageSiPresente())
        {
            return RetourAvecProduits();
        }

        service.Ajouter(Produit);
        return RedirectToPage();
    }

    // UPDATE : le GET prépare le formulaire avec l'entité existante.
    public IActionResult OnGetModifier(int id)
    {
        Produit = service.GetById(id) ?? new Produit();

        if (Produit.Id == 0)
        {
            return NotFound();
        }

        ChargerProduits();
        return Page();
    }

    public IActionResult OnPostModifier()
    {
        var ancien = service.GetById(Produit.Id);

        if (ancien is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return RetourAvecProduits();
        }

        Produit.ImageUrl = ancien.ImageUrl;

        if (!EnregistrerImageSiPresente())
        {
            return RetourAvecProduits();
        }

        service.Modifier(Produit);
        return RedirectToPage();
    }

    // DELETE : le formulaire POST séparé protège contre les suppressions accidentelles.
    public IActionResult OnPostSupprimer(int id)
    {
        service.Supprimer(id);
        return RedirectToPage();
    }

    private bool EnregistrerImageSiPresente()
    {
        if (Image is null)
        {
            return true;
        }

        try
        {
            Produit.ImageUrl = images.Enregistrer(Image);
            return true;
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("Image", ex.Message);
            return false;
        }
    }

    private IActionResult RetourAvecProduits()
    {
        ChargerProduits();
        return Page();
    }

    private void ChargerProduits() => Produits = service.GetAll();
}
