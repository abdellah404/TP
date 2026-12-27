# TP Docker Compose — Top 10 Deezer et iTunes

## Objectifs du TP

Le projet met en œuvre deux fournisseurs de classements musicaux, Deezer et iTunes, ainsi que la communication entre un frontend et un backend exécutés dans deux conteneurs Docker Compose.

L’interface présente jusqu’à dix titres du fournisseur sélectionné. Deezer fournit son classement général. Le module iTunes utilise le classement des titres les plus écoutés sur Apple Music aux États-Unis.

## Architecture et communication réseau

| Service    | Responsabilité                                                                                 | Accès                                                                       |
| ---------- | ---------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------- |
| `frontend` | Nginx sert l’interface HTML, CSS et JavaScript et relaie les requêtes vers l’API.              | Le port `80` du conteneur est publié sur le port `3000` de la machine hôte. |
| `backend`  | Express sélectionne le fournisseur, interroge son API et renvoie le classement au format JSON. | Le port `3000` est accessible aux services du réseau Docker `musique`.      |

Les deux services rejoignent le réseau `musique`. Le navigateur appelle `/musiques` sur le frontend. Nginx transmet la requête à `http://backend:3000`. Docker résout le nom `backend` à partir du nom du service déclaré dans [compose.yaml](compose.yaml).

## Diagramme de classes de conception

![Diagramme de classes des modules JavaScript et du type Musique](TP_PROVIDER_TOP_SONGS/docs/diagramme-classes.png)

Le stéréotype `« module »` désigne un fichier JavaScript. Les flèches en pointillés indiquent les dépendances entre modules et vers le type de données `Musique`.

| Élément                                                        | Rôle                                                                                                                                      |
| -------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------- |
| `frontend/formulaire.js`                                       | Lance `chargerMusiques()` à l’ouverture de la page et à chaque changement de provider, puis affiche les titres reçus.                     |
| `backend/server.js`                                            | Déclare la route `GET /musiques` et utilise la table `providers` pour retrouver le module correspondant au choix de l’utilisateur.        |
| `backend/providers/deezer.js` et `backend/providers/itunes.js` | Chaque module fournit l’URL de son classement et une fonction `normaliser(donnees)` qui convertit la réponse de son API au format commun. |
| `Musique`                                                      | Décrit la structure d’un objet JSON avec les champs `position`, `titre`, `artiste`, `image` et `lien`.                                    |

Le format commun permet à l’interface d’utiliser le même code d’affichage pour les deux fournisseurs.

## Diagramme de séquence de conception

![Diagramme de séquence du chargement du Top 10 via Nginx et Express](TP_PROVIDER_TOP_SONGS/docs/diagramme-sequence.png)

1. L’utilisateur choisit Deezer ou iTunes. Le JavaScript de la page envoie `GET /musiques?provider=deezer` ou `GET /musiques?provider=itunes` à Nginx.
2. Nginx relaie la requête à Express sur le réseau Docker `musique`.
3. Express sélectionne le module demandé, lit son URL et récupère le classement auprès de l’API correspondante.
4. Express appelle `normaliser(donnees)` sur ce module et renvoie la liste JSON à la page en passant par Nginx.
5. La page affiche le rang, le titre, l’artiste, la pochette et le lien vers la plateforme.

Les deux diagrammes sont disponibles dans le [projet StarUML](diagrammes-conception.mdj).

## Exécution et vérification

Docker et Docker Compose doivent être installés. La commande suivante se lance depuis le dossier contenant `compose.yaml`.

```sh
docker compose up --build
```

L’interface est accessible sur [http://localhost:3000](http://localhost:3000). Le menu permet de passer d’un classement à l’autre. Les commandes suivantes vérifient l’API en passant par le frontend.

```sh
curl 'http://localhost:3000/musiques?provider=deezer'
curl 'http://localhost:3000/musiques?provider=itunes'
curl -i 'http://localhost:3000/musiques?provider=inconnu'
```

Les deux premières requêtes renvoient un tableau JSON avec un statut HTTP `200` lorsque le fournisseur répond correctement. La troisième renvoie `400`. Sans paramètre `provider`, la route utilise iTunes. Si l’appel externe ou la conversion échoue, Express renvoie `502` et l’interface affiche un message d’erreur.
