const choixProvider = document.getElementById('provider');
const statut = document.getElementById('statut');
const liste = document.getElementById('top-musiques');
const modele = document.getElementById('modele-musique');

async function chargerMusiques() {
  // Évite de lancer un autre chargement pendant la requête en cours.
  choixProvider.disabled = true;
  statut.textContent = 'Chargement du classement…';
  liste.replaceChildren();

  try {
    // Nginx relaie cette requête vers Express.
    const reponse = await fetch('/musiques?provider=' + choixProvider.value);

    if (!reponse.ok) {
      throw new Error('Réponse HTTP ' + reponse.status);
    }

    const musiques = await reponse.json();

    // Réutilise le modèle HTML de carte pour chaque titre reçu.
    for (const musique of musiques) {
      const carte = modele.content.cloneNode(true);
      carte.querySelector('img').src = musique.image;
      carte.querySelector('strong').textContent = '#' + musique.position;
      carte.querySelector('h2').textContent = musique.titre;
      carte.querySelector('p').textContent = musique.artiste;
      carte.querySelector('a').href = musique.lien;
      liste.append(carte);
    }

    statut.textContent = musiques.length ? '' : 'Aucune chanson dans le classement.';
  } catch (erreur) {
    statut.textContent = 'Impossible de charger le classement.';
  } finally {
    choixProvider.disabled = false;
  }
}

choixProvider.addEventListener('change', chargerMusiques);
chargerMusiques();
