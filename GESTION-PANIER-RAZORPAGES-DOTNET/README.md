# ProductGallery

Application pédagogique ASP.NET Core Razor Pages en C# et .NET 10 avec galerie, CRUD et images locales.

## Arborescence

```text
Data/AppDbContext.cs              contexte EF Core SQLite
Models/Produit.cs                 modèle et validations
Services/IProduitService.cs       contrat CRUD
Services/ProduitService.cs        logique CRUD synchrone
Services/ImageService.cs          validation et stockage local
Pages/Index.*                     accueil
Pages/Galerie.*                   galerie
Pages/Crud.*                      administration unique
Pages/Shared/_Layout.cshtml       navigation
wwwroot/css/site.css              styles responsive
wwwroot/storage/placeholder.svg   image de secours
Migrations/ProductGallery/        migration AppDbContext
produits.db                       base SQLite
```

Les anciennes pages `/Produits` et leurs modèles sont conservés. Les anciennes migrations SQL Server sont gardées comme archive, mais seules les migrations ProductGallery sont compilées.

## Communication

```mermaid
flowchart LR
  Page[Razor Page + PageModel] -->|injection| Service[IProduitService]
  Service --> Context[AppDbContext]
  Context --> DB[(produits.db SQLite)]
  Crud --> Image[ImageService]
  Image --> Storage[wwwroot/storage]
```

Razor fait le Model Binding vers `Produit`. Le service applique les opérations CRUD et EF Core suit les objets avec son Change Tracker ; `SaveChanges()` persiste les changements.

## Images locales

`ImageService` accepte JPG, JPEG, PNG et WEBP, limite la taille à 5 Mo, vérifie la signature binaire, génère un nom Guid et renvoie une URL `/storage/...`. La base conserve seulement `ImageUrl`. Une modification sans nouveau fichier conserve l'ancienne URL. Les fichiers ne sont pas supprimés lors d'une modification ou suppression de produit pour éviter une perte accidentelle. Les images existantes ont été recopiées dans `wwwroot/storage` sans supprimer les originaux.

## Notions étudiées

- Razor Pages regroupe une vue et son PageModel, contrairement à MVC classique qui sépare Controllers et Views. Ce projet ne contient aucun Controller.
- Code First décrit le modèle C# puis produit une migration. `Database.Migrate()` applique les migrations ; `EnsureCreated()` n'est pas utilisé.
- LINQ (`OrderBy(p => p.Nom)`) décrit le tri C# et EF Core le traduit en SQL.
- L'injection fournit `IProduitService` et `ImageService`. Sans injection, il faudrait créer manuellement `new ProduitService(...)`, ce qui couple la page à la configuration. Sans service, la page appellerait directement le contexte et mélangerait interface et persistance.
- SRP donne une responsabilité à chaque classe ; DIP fait dépendre la page de l'interface. Larman est illustré par faible couplage et forte cohésion.

## CRUD

`OnPostAjouter` valide puis appelle `Ajouter` (CREATE). `OnGet` et `GalerieModel.OnGet` lisent via `GetAll` (READ). `OnGetModifier` prépare le formulaire et `OnPostModifier` met à jour l'entité suivie (UPDATE). `OnPostSupprimer` appelle `Supprimer` (DELETE). Les formulaires POST gardent la protection antiforgery Razor Pages.

## Commandes

```bash
dotnet restore
dotnet build
dotnet ef migrations list --context AppDbContext
dotnet run
```

La page d'administration est locale et pédagogique. Elle n'offre pas d'authentification et ne doit pas être exposée telle quelle à Internet en production.

URLs après `dotnet run` : `/Galerie` et `/Crud` (le port exact est indiqué par Kestrel).
