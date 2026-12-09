const express = require('express');
const { lireProfils, ajouterProfil } = require('./stockage');
const routes = express.Router();

routes.get('/noms', (req, res) => res.json(lireProfils()));

routes.post('/noms', (req, res) => {
  const profil = {};
  for (const champ of ['nom', 'prenom', 'email', 'ville', 'filiere', 'niveau', 'projet']) {
    profil[champ] = typeof req.body[champ] === 'string' ? req.body[champ].trim() : '';
  }
  if (!profil.nom) return res.status(400).send('Saisissez un nom.');
  ajouterProfil(profil);
  res.send('Profil enregistré !');
});

module.exports = routes;
