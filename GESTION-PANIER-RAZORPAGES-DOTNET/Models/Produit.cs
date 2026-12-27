using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Produit
{
    public int Id { get; set; }
    [Required] [StringLength(100)] public string Nom { get; set; } = "";
    [Required] public string Description { get; set; } = "";
    [Range(0.01, 1000000)] public decimal Prix { get; set; }
    public string ImageUrl { get; set; } = "/storage/placeholder.svg";

    // Conservées pour les pages e-commerce historiques déjà présentes dans le projet.
    [Range(0, 10000)] public int Stock { get; set; }
    [StringLength(40)] public string Categorie { get; set; } = "Général";
    public bool EstDisponible(int quantite = 1) => quantite > 0 && Stock >= quantite;
    public void RetirerDuStock(int quantite) { if (!EstDisponible(quantite)) throw new InvalidOperationException("Stock insuffisant."); Stock -= quantite; }
    public void RestaurerStock(int quantite) { if (quantite > 0) Stock += quantite; }
    public string ObtenirSourceImage() => string.IsNullOrWhiteSpace(ImageUrl) ? "/storage/placeholder.svg" : ImageUrl;
}
