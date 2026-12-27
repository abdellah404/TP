namespace WebApplication1.Models;

public class Commande
{
    public int Id { get; set; }
    public string NumeroCommande { get; set; } = $"CMD-{Guid.NewGuid():N}"[..16].ToUpperInvariant();
    public string EmailClient { get; set; } = "";
    public DateTime DateCommande { get; set; } = DateTime.UtcNow;
    public StatutCommande Statut { get; set; } = StatutCommande.Validee;
    public decimal Total { get; set; }
    public List<LigneCommande> Lignes { get; set; } = [];
}

public class LigneCommande
{
    public int Id { get; set; }
    public int CommandeId { get; set; }
    public Commande? Commande { get; set; }
    public int? ProduitId { get; set; }
    public Produit? Produit { get; set; }
    public string NomProduit { get; set; } = "";
    public decimal PrixUnitaire { get; set; }
    public int Quantite { get; set; }
    public decimal CalculerSousTotal() => PrixUnitaire * Quantite;
}
