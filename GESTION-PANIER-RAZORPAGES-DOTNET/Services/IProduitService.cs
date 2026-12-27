using WebApplication1.Models;

namespace WebApplication1.Services;

public interface IProduitService
{
    List<Produit> GetAll();
    Produit? GetById(int id);
    void Ajouter(Produit produit);
    void Modifier(Produit produit);
    void Supprimer(int id);
}
