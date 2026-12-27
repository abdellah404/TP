using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Produit> Produits { get; set; }
    public DbSet<Commande> Commandes { get; set; }
    public DbSet<LigneCommande> LignesCommande { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produit>().Property(p => p.Prix).HasPrecision(18, 2);
        modelBuilder.Entity<Commande>().Property(c => c.Total).HasPrecision(18, 2);
        modelBuilder.Entity<LigneCommande>().Property(l => l.PrixUnitaire).HasPrecision(18, 2);
        modelBuilder.Entity<Commande>().HasIndex(c => c.NumeroCommande).IsUnique();
        modelBuilder.Entity<LigneCommande>()
            .HasOne(l => l.Commande).WithMany(c => c.Lignes)
            .HasForeignKey(l => l.CommandeId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<LigneCommande>()
            .HasOne(l => l.Produit).WithMany()
            .HasForeignKey(l => l.ProduitId).OnDelete(DeleteBehavior.SetNull);
    }
}
