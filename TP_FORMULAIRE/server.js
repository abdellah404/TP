const express = require('express');
const routes = require('./routes');
const app = express();

// Sert les fichiers de la page web.
app.use(express.static(__dirname + '/public'));
// Permet de lire les données envoyées par le formulaire.
app.use(express.urlencoded({ extended: false }));
// Ajoute les routes du formulaire à l'application.
app.use(routes);

// Démarre le serveur sur le port 3000.
app.listen(3000, () => console.log('Ouvrez http://localhost:3000'));
