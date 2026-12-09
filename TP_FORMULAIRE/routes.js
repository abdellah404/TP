const express = require('express');
const { lireProfils, ajouterProfil } = require('./stockage');
const routes = express.Router();

// Retourne tous les profils enregistrés.
routes.get('/noms', (req, res) => res.json(lireProfils()));

// Reçoit et enregistre un nouveau profil.
routes.post('/noms', (req, res) => {
  const profil = {};
  for (const champ of ['nom', 'prenom', 'email', 'ville', 'filiere', 'niveau', 'projet']) {
    profil[champ] = typeof req.body[champ] === 'string' ? req.body[champ].trim() : '';
  }
  if (!profil.nom) return res.status(400).send('Saisissez un nom.');
  // Sauvegarde le profil dans noms.json.
  ajouterProfil(profil);
  res.send('Profil enregistré !');
});

module.exports = routes;
