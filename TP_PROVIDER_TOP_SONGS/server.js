const express = require('express');
const fs = require('fs');
const app = express();

// Sert les fichiers HTML, CSS et JavaScript du dossier public.
app.use(express.static(__dirname + '/public'));

// Route qui récupère et prépare le Top 10 Apple Music.
app.get('/musiques', function (req, res) {
  // Demande les données au provider iTunes.
  fetch('http://ax.itunes.apple.com/WebObjects/MZStoreServices.woa/ws/RSS/topsongs/limit=10/json')
    .then(function (reponse) {
      // Transforme la réponse reçue en objet JSON.
      if (!reponse.ok) throw new Error('Réponse Apple Music invalide');
      return reponse.json();
    })
    .then(function (donnees) {
      var musiques = [];

      // Parcourt les chansons reçues et garde les informations nécessaires.
      for (var i = 0; i < donnees.feed.entry.length; i++) {
        var musique = donnees.feed.entry[i];
        var lien = Array.isArray(musique.link)
          ? musique.link[0].attributes.href
          : musique.link.attributes.href;

        musiques.push({
          position: i + 1,
          titre: musique['im:name'].label,
          artiste: musique['im:artist'].label,
          image: musique['im:image'][2].label,
          lien: lien
        });
      }

      // Sauvegarde les 10 chansons dans un fichier JSON.
      fs.writeFileSync('result.json', JSON.stringify(musiques, null, 2));

      // Envoie les chansons au navigateur.
      res.json(musiques);
    })
    .catch(function (erreur) {
      console.error(erreur);
      res.status(500).send('Impossible de charger les musiques');
    });
});

// Démarre le serveur sur le port 3000.
app.listen(3000, () => console.log('Ouvrez http://localhost:3000'));
