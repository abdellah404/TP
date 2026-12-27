using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services;

// SRP : ce service porte les opérations Produit ; DIP : les pages dépendent de l'interface.
public class ProduitService : IProduitService
{
    private readonly AppDbContext c;

    // Injection de dépendances.
    public ProduitService(AppDbContext c)
    {
        this.c = c;
    }

    // READ - LINQ construit une requête lisible ; EF Core la traduit en SQL.
    public List<Produit> GetAll() => c.Produits.OrderBy(p => p.Nom).ToList();

    public Produit? GetById(int id) => c.Produits.Find(id);

    // CREATE : le Change Tracker suit l'entité, puis SaveChanges() écrit en base.
    public void Ajouter(Produit produit)
    {
        c.Produits.Add(produit);
        c.SaveChanges();
    }

    // UPDATE : on modifie l'entité déjà suivie pour éviter deux instances du même ID.
    public void Modifier(Produit produit)
    {
        var existant = c.Produits.Find(produit.Id);

        if (existant is null)
        {
            return;
        }

        existant.Nom = produit.Nom;
        existant.Description = produit.Description;
        existant.Prix = produit.Prix;
        existant.ImageUrl = produit.ImageUrl;
        c.SaveChanges();
    }

    // DELETE : Find, Remove, puis SaveChanges().
    public void Supprimer(int id)
    {
        var produit = c.Produits.Find(id);

        if (produit is null)
        {
            return;
        }

        c.Produits.Remove(produit);
        c.SaveChanges();
    }
}
