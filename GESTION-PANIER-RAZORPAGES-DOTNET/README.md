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

## Diagramme de classes UML

[Ouvrir le projet modifiable dans StarUML](docs/ClassDiagram.mdj)

[![Diagramme de classes UML de la galerie, du panier et du CRUD](docs/classes-galerie-panier.png)](docs/classes-galerie-panier.png)

Les trois vues couvrent les PageModels et les types des dossiers `Services`, `Data` et `Models`. Les symboles `+`, `-` et `#` indiquent respectivement les membres publics, privés et protégés. `PageModel` et `DbContext` proviennent du framework.

<details>
<summary>Pages /Produits, contextes EF Core et modèles</summary>

[![Diagramme de classes UML des pages /Produits](docs/classes-pages-produits.png)](docs/classes-pages-produits.png)

[![Diagramme de classes UML des contextes EF Core et des modèles](docs/classes-contextes-modeles.png)](docs/classes-contextes-modeles.png)

</details>

### Retrouver une classe dans le code

| Classe du diagramme | Fichier C# |
|---|---|
| `GalerieModel` | [Pages/Galerie.cshtml.cs](Pages/Galerie.cshtml.cs) |
| `PanierModel`, `LigneAffichee` (type imbriqué) | [PanierModel](Pages/Panier.cshtml.cs#L9), [LigneAffichee](Pages/Panier.cshtml.cs#L14) |
| `CrudModel` | [Pages/Crud.cshtml.cs](Pages/Crud.cshtml.cs) |
| `IndexModel` de l’accueil | [Pages/Index.cshtml.cs](Pages/Index.cshtml.cs) |
| `IProduitService` | [Services/IProduitService.cs](Services/IProduitService.cs) |
| `ProduitService` | [Services/ProduitService.cs](Services/ProduitService.cs) |
| `PanierService` | [Services/PanierService.cs](Services/PanierService.cs) |
| `ImageService` | [Services/ImageService.cs](Services/ImageService.cs) |
| `AppDbContext` | [Data/AppDbContext.cs](Data/AppDbContext.cs) |
| `ApplicationDbContext` | [Data/ApplicationDbContext.cs](Data/ApplicationDbContext.cs) |
| `Produit` | [Models/Produit.cs](Models/Produit.cs) |
| `LignePanier` | [Models/LignePanier.cs](Models/LignePanier.cs) |
| `Client` | [Models/Client.cs](Models/Client.cs) |
| `Commande`, `LigneCommande` | [Commande](Models/Commande.cs#L3), [LigneCommande](Models/Commande.cs#L14) |
| `RoleUtilisateur` | [Models/RoleUtilisateur.cs](Models/RoleUtilisateur.cs) |
| `StatutCommande` | [Models/StatutCommande.cs](Models/StatutCommande.cs) |
| `ErrorViewModel` | [Models/ErrorViewModel.cs](Models/ErrorViewModel.cs) |
| `IndexModel` de `/Produits` | [Pages/Produits/Index.cshtml.cs](Pages/Produits/Index.cshtml.cs) |
| `CreateModel` | [Pages/Produits/Create.cshtml.cs](Pages/Produits/Create.cshtml.cs) |
| `EditModel` | [Pages/Produits/Edit.cshtml.cs](Pages/Produits/Edit.cshtml.cs) |
| `DeleteModel` | [Pages/Produits/Delete.cshtml.cs](Pages/Produits/Delete.cshtml.cs) |
| `DetailsModel` | [Pages/Produits/Details.cshtml.cs](Pages/Produits/Details.cshtml.cs) |

Pour suivre l’ajout d’un produit au panier à l’oral, partez de `GalerieModel.OnPostAddToCart`, ouvrez `PanierService.Ajouter`, puis repérez l’écriture du cookie dans `PanierService.Sauver`. Le guide de présentation répertorie aussi les méthodes de lecture et de modification. [Présenter le panier à l’oral](docs/EXPLICATION.md)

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
