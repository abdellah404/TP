const express = require('express');
const deezer = require('./providers/deezer');
const itunes = require('./providers/itunes');

const app = express();
// Associe la valeur du menu au module du fournisseur.
const providers = new Map([
  ['deezer', deezer],
  ['itunes', itunes]
]);

app.get('/musiques', async function (req, res) {
  // Sans paramètre provider, le classement iTunes est utilisé.
  const nomProvider = req.query.provider ?? 'itunes';
  const provider = providers.get(nomProvider);

  if (!provider) {
    return res.status(400).json({ erreur: 'Choisissez deezer ou itunes.' });
  }

  try {
    // Limite l’attente de la réponse externe à 10 secondes.
    const reponse = await fetch(provider.url, {
      signal: AbortSignal.timeout(10000)
    });

    if (!reponse.ok) {
      throw new Error('Réponse HTTP ' + reponse.status);
    }

    const donnees = await reponse.json();
    // Convertit les titres dans le format attendu par la page.
    const musiques = provider.normaliser(donnees);
    res.json(musiques);
  } catch (erreur) {
    console.error(nomProvider, erreur);
    res.status(502).json({ erreur: 'Impossible de charger le classement.' });
  }
});

// Écoute sur toutes les interfaces du conteneur pour recevoir les requêtes de Nginx.
app.listen(3000, '0.0.0.0', function () {
  console.log('Backend prêt sur le port 3000');
});
