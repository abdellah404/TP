const fs = require('fs');
const fichier = 'noms.json';

function lireProfils() {
  return JSON.parse(fs.readFileSync(fichier, 'utf8'));
}

function ajouterProfil(profil) {
  const profils = lireProfils();
  profils.push(profil);
  fs.writeFileSync(fichier, JSON.stringify(profils, null, 2));
}

module.exports = { lireProfils, ajouterProfil };
