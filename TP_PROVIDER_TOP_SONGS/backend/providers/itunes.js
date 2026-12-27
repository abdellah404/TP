// Flux Apple Music des titres les plus écoutés aux États-Unis.
const url = 'https://rss.marketingtools.apple.com/api/v2/us/music/most-played/10/songs.json';

// Lit les titres dans feed.results et les convertit au format commun.
function normaliser(donnees) {
  return donnees.feed.results.slice(0, 10).map(function (musique, index) {
    return {
      position: index + 1,
      titre: musique.name,
      artiste: musique.artistName,
      image: musique.artworkUrl100,
      lien: musique.url
    };
  });
}

module.exports = { url, normaliser };
