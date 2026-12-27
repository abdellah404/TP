const url = 'https://api.deezer.com/chart/0/tracks?limit=10';

// Lit le classement dans data et garde les champs utilisés par la page.
function normaliser(donnees) {
  return donnees.data.slice(0, 10).map(function (musique, index) {
    return {
      position: index + 1,
      titre: musique.title,
      artiste: musique.artist.name,
      image: musique.album.cover_medium,
      lien: musique.link
    };
  });
}

module.exports = { url, normaliser };
