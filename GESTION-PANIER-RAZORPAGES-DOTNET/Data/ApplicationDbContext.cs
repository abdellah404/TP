using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Produit> Produits => Set<Produit>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Commande> Commandes => Set<Commande>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var produit = modelBuilder.Entity<Produit>();
        produit.ToTable("Produits");
        produit.HasKey(p => p.Id);
        produit.Property(p => p.Prix).HasPrecision(18, 2);

        modelBuilder.Entity<Client>().HasIndex(c => c.Email).IsUnique();
        modelBuilder.Entity<Commande>().HasIndex(c => c.NumeroCommande).IsUnique();

    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        RemplirDescription();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        RemplirDescription();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void RemplirDescription()
    {
        foreach (var entry in ChangeTracker.Entries<Produit>().Where(e => e.State == EntityState.Added))
            if (string.IsNullOrWhiteSpace(entry.Entity.Description)) entry.Entity.Description = entry.Entity.Nom;
    }
}
