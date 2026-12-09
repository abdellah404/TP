const express = require('express');
const fs = require('fs');
const app = express();

app.use(express.static(__dirname + '/public'));

app.get('/musiques', function (req, res) {
  fetch('http://ax.itunes.apple.com/WebObjects/MZStoreServices.woa/ws/RSS/topsongs/limit=10/json')
    .then(function (reponse) {
      if (!reponse.ok) throw new Error('Réponse Apple Music invalide');
      return reponse.json();
    })
    .then(function (donnees) {
      var musiques = [];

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

      fs.writeFileSync('result.json', JSON.stringify(musiques, null, 2));
      res.json(musiques);
    })
    .catch(function (erreur) {
      console.error(erreur);
      res.status(500).send('Impossible de charger les musiques');
    });
});

app.listen(3000, () => console.log('Ouvrez http://localhost:3000'));
