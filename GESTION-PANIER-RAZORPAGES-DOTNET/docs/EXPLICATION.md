# Présenter le panier à l’oral

**La galerie envoie l’identifiant du produit. Le service enregistre l’identifiant et la quantité dans un cookie. La page Panier relit la liste et récupère les détails des produits dans SQLite.**

## Où montrer le code

| Question du professeur | Fichier et code à montrer |
|---|---|
| Où commence l’ajout ? | [Galerie.cshtml](../Pages/Galerie.cshtml), formulaire `asp-page-handler="AddToCart"` qui envoie `produit.Id`, puis [Galerie.cshtml.cs](../Pages/Galerie.cshtml.cs), méthode `OnPostAddToCart`. |
| Qu’est-ce qui est stocké ? | [LignePanier.cs](../Models/LignePanier.cs) contient deux valeurs, `ProduitId` et `Quantite`. Le navigateur conserve le cookie nommé `Panier`. |
| Où lit-on le cookie ? | [PanierService.cs](../Services/PanierService.cs), dans `GetPanier`, via `Request.Cookies[NomCookie]`. |
| Où est la désérialisation ? | Dans `GetPanier`, `JsonSerializer.Deserialize<List<LignePanier>>(json)` transforme le texte JSON en liste C#. |
| Où est la sérialisation ? | Dans `Sauver`, `JsonSerializer.Serialize(lignes)` transforme la liste C# en texte JSON. |
| Où écrit-on le cookie ? | Dans `Sauver`, `Response.Cookies.Append(NomCookie, json, ...)` envoie le cookie au navigateur. `Expires` fixe son expiration à sept jours après l’écriture. |
| Où modifie-t-on la quantité ? | `OnPostModifyQuantity` dans [Panier.cshtml.cs](../Pages/Panier.cshtml.cs) appelle `ModifierQuantite` dans le service. Une quantité supérieure à 99 est ramenée à 99 et une quantité de zéro retire la ligne. |
| Où supprime-t-on un produit ? | `OnPostRemoveFromCart` appelle `Supprimer`, qui réutilise `ModifierQuantite` avec zéro. `Sauver` expire le cookie avec `Response.Cookies.Delete` quand le panier devient vide. |
| D’où vient le prix ? | `PanierModel.OnGet` récupère les produits dans SQLite. `SousTotal` multiplie le prix par la quantité, puis `Total` additionne les sous-totaux. |

## Démonstration rapide

1. Ajouter un produit depuis la galerie. `PanierService.Ajouter` vérifie son existence, crée une ligne de quantité 1 et appelle `Sauver`. Un second clic conserve la quantité en cours. Le handler redirige ensuite vers la galerie.
2. Ouvrir **Mon panier**, puis les outils de développement du navigateur. Dans l’onglet **Stockage** ou **Application**, ouvrir **Cookies** et repérer `Panier`.
3. Passer la quantité à 2 et cliquer sur **Mettre à jour**. Après décodage de la valeur du cookie, le JSON ressemble à `[{"ProduitId":1,"Quantite":2}]`. Le compteur de la navigation additionne les quantités.
4. Supprimer le dernier produit. Le panier se vide et la réponse expire le cookie.

## Responsabilités des classes

- Les vues `.cshtml` affichent les produits et définissent les formulaires. Les PageModels `.cshtml.cs` reçoivent les requêtes GET et POST. Les formulaires POST utilisent le jeton antiforgery généré par Razor Pages.
- `PanierService` centralise la lecture, la validation, la sérialisation et l’écriture du panier. À la lecture, il retire les lignes invalides, les doublons et les références à des produits supprimés.
- `AppDbContext` donne accès au catalogue SQLite. [Program.cs](../Program.cs) enregistre le contexte et le service du panier dans l’injection de dépendances.
- Retrouvez les classes du panier et leurs méthodes dans le [diagramme et son index des fichiers C#](../README.md#diagramme-de-classes-uml).
