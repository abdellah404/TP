const formulaire = document.getElementById('formulaire');
const liste = document.getElementById('liste');

// Charge et affiche les profils enregistrés.
function afficherProfils() {
  fetch('/noms')
    .then(reponse => reponse.json())
    .then(profils => {
      liste.innerHTML = '';
      // Parcourt chaque profil pour l'afficher dans la page.
      profils.forEach(profil => {
        liste.innerHTML += '<p>' + profil.prenom + ' ' + profil.nom + ' - ' + profil.email + '</p>';
      });
    });
}

// Envoie les données du formulaire au serveur.
formulaire.onsubmit = function (event) {
  event.preventDefault();
  fetch('/noms', { method: 'POST', body: new URLSearchParams(new FormData(formulaire)) })
    .then(reponse => reponse.text())
    .then(message => { alert(message); formulaire.reset(); afficherProfils(); });
};

afficherProfils();
