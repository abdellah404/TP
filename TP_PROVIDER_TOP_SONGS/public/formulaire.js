fetch('/musiques')
  .then(function (reponse) {
    return reponse.json();
  })
  .then(function (musiques) {
    var liste = document.getElementById('top-musiques');

    for (var i = 0; i < musiques.length; i++) {
      var musique = musiques[i];
      var carte = document.createElement('div');
      carte.className = 'carte-musique';
      carte.innerHTML =
        '<img src="' + musique.image + '" alt="Pochette">' +
        '<div class="informations-musique">' +
        '<strong>#' + musique.position + '</strong>' +
        '<h2>' + musique.titre + '</h2>' +
        '<p>' + musique.artiste + '</p>' +
        '<a href="' + musique.lien + '" target="_blank">Écouter</a>' +
        '</div>';
      liste.append(carte);
    }
  })
  .catch(function () {
    document.getElementById('top-musiques').textContent =
      'Impossible de charger les musiques.';
  });
