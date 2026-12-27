# Top 10 des chansons

Ce TP affiche jusqu’à dix titres du provider sélectionné. **Deezer** fournit son classement général et **iTunes** utilise le classement des titres les plus écoutés sur Apple Music aux États-Unis. Les deux classements s’affichent sur la même page, un provider à la fois.

## Lancer le projet

Avec Docker et Docker Compose installés, ouvrez un terminal dans le dossier qui contient `compose.yaml` et lancez les deux services.

```sh
docker compose up --build
```

Ouvrez [localhost:3000](http://localhost:3000) et choisissez **iTunes (Apple Music)** ou **Deezer** dans le menu. Pour arrêter les services, appuyez sur `Ctrl+C` dans le terminal.

## Communication entre les conteneurs

```text
Navigateur → localhost:3000 → frontend (Nginx)
                                 │ réseau Docker musique
                                 ↓
                             backend:3000 (Express) → API du provider
```

Le service `frontend` sert la page HTML, le CSS et le JavaScript avec Nginx. Docker publie son port `80` sur le port `3000` de la machine. Le service `backend` exécute Express sur le port `3000` du réseau Docker `musique`. Nginx transmet les requêtes pour `/musiques` à `backend:3000`, où `backend` est le nom du service dans [compose.yaml](compose.yaml).

## Diagramme de classes de conception

![Diagramme de classes des modules JavaScript et du type Musique](docs/diagramme-classes.png)

Dans le diagramme, `«module»` désigne un fichier JavaScript et les flèches en pointillés représentent des dépendances.

| Élément | Rôle |
| --- | --- |
| `frontend/formulaire.js` | Lance `chargerMusiques()` à l’ouverture de la page et à chaque changement de provider, puis affiche les titres reçus. |
| `backend/server.js` | Déclare la route `GET /musiques` et utilise la table `providers` pour retrouver le module correspondant au choix de l’utilisateur. |
| `backend/providers/deezer.js` et `backend/providers/itunes.js` | Chaque module fournit l’URL de son classement et une fonction `normaliser(donnees)` qui convertit la réponse en une liste de zéro à dix titres. |
| `Musique` | Décrit la structure d’un objet JSON avec les champs `position`, `titre`, `artiste`, `image` et `lien`. |

## Diagramme de séquence de conception

![Diagramme de séquence du chargement du Top 10 via Nginx et Express](docs/diagramme-sequence.png)

1. L’utilisateur choisit Deezer ou iTunes. Le JavaScript de la page envoie `GET /musiques?provider=deezer` ou `GET /musiques?provider=itunes` à Nginx.
2. Nginx relaie la requête à Express sur le réseau Docker `musique`.
3. Express sélectionne le module demandé, lit son URL et récupère le classement auprès de l’API correspondante.
4. Express appelle `normaliser(donnees)` sur ce module et renvoie la liste JSON à la page en passant par Nginx.
5. La page affiche le rang, le titre, l’artiste, la pochette et le lien vers la plateforme.

Les deux diagrammes sont modifiables dans StarUML. [Projet StarUML](diagrammes-conception.mdj)

## Tester l’API

Depuis la machine hôte, passez par le frontend.

```sh
curl 'http://localhost:3000/musiques?provider=deezer'
curl 'http://localhost:3000/musiques?provider=itunes'
```

Sans paramètre, `GET /musiques` utilise iTunes. Un provider inconnu donne une réponse HTTP `400`. Si l’appel au provider choisi ou la conversion échoue, Express renvoie une réponse HTTP `502` et la page affiche un message d’erreur.
