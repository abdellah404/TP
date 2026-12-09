const fs = require('fs');
const fichier = 'noms.json';

// Lit les profils du fichier JSON.
function lireProfils() {
  return JSON.parse(fs.readFileSync(fichier, 'utf8'));
}

// Ajoute un profil puis réécrit le fichier JSON.
function ajouterProfil(profil) {
  const profils = lireProfils();
  profils.push(profil);
  fs.writeFileSync(fichier, JSON.stringify(profils, null, 2));
}

module.exports = { lireProfils, ajouterProfil };
