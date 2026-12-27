using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Client
{
    public int Id { get; set; }
    [Required, StringLength(60, MinimumLength = 2)] public string NomComplet { get; set; } = "";
    [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = "";
    [Required] public string MotDePasseHash { get; set; } = "";
    [Required, StringLength(150, MinimumLength = 4)] public string AdresseLivraison { get; set; } = "";
    [StringLength(20)] public string? Telephone { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public RoleUtilisateur Role { get; set; } = RoleUtilisateur.Client;
    public string ObtenirPrenom() => NomComplet.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? NomComplet;
    public bool EstAdmin() => Role == RoleUtilisateur.Admin;
}
