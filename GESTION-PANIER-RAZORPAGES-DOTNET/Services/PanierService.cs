using System.Text.Json;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class PanierService(IHttpContextAccessor accessor, AppDbContext db)
{
    private const string NomCookie = "Panier";
    public const int QuantiteMax = 99;

    public List<LignePanier> GetPanier()
    {
        var json = accessor.HttpContext?.Request.Cookies[NomCookie];

        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        List<LignePanier> lignes;

        try
        {
            lignes = JsonSerializer.Deserialize<List<LignePanier>>(json) ?? [];
        }
        catch (JsonException)
        {
            Sauver([]);
            return [];
        }

        var ids = lignes
            .Where(ligne => ligne is not null)
            .Select(ligne => ligne.ProduitId);

        var produitsExistants = db.Produits
            .Where(produit => ids.Contains(produit.Id))
            .Select(produit => produit.Id)
            .ToHashSet();

        var lignesValides = lignes
            .Where(ligne => ligne is not null
                && ligne.Quantite > 0
                && produitsExistants.Contains(ligne.ProduitId))
            .DistinctBy(ligne => ligne.ProduitId)
            .Select(ligne => ligne with { Quantite = Math.Min(ligne.Quantite, QuantiteMax) })
            .ToList();

        if (!lignes.SequenceEqual(lignesValides))
        {
            Sauver(lignesValides);
        }

        return lignesValides;
    }

    public bool Ajouter(int produitId)
    {
        if (db.Produits.Find(produitId) is null)
        {
            return false;
        }

        var lignes = GetPanier();

        if (!lignes.Any(ligne => ligne.ProduitId == produitId))
        {
            lignes.Add(new LignePanier(produitId, 1));
        }

        Sauver(lignes);
        return true;
    }

    public void ModifierQuantite(int produitId, int quantite)
    {
        var lignes = GetPanier();
        var index = lignes.FindIndex(ligne => ligne.ProduitId == produitId);

        if (index < 0)
        {
            return;
        }

        if (quantite <= 0)
        {
            lignes.RemoveAt(index);
        }
        else
        {
            lignes[index] = new LignePanier(produitId, Math.Min(quantite, QuantiteMax));
        }

        Sauver(lignes);
    }

    public void Supprimer(int produitId) => ModifierQuantite(produitId, 0);

    public int GetNombreArticles() => GetPanier().Sum(ligne => ligne.Quantite);

    private void Sauver(List<LignePanier> lignes)
    {
        var context = accessor.HttpContext;

        if (context is null)
        {
            return;
        }

        if (lignes.Count == 0)
        {
            context.Response.Cookies.Delete(NomCookie);
            return;
        }

        var json = JsonSerializer.Serialize(lignes);
        context.Response.Cookies.Append(NomCookie, json, new CookieOptions
        {
            Expires = DateTimeOffset.UtcNow.AddDays(7),
            HttpOnly = true,
            SameSite = SameSiteMode.Lax,
            Secure = context.Request.IsHttps,
            IsEssential = true
        });
    }
}
