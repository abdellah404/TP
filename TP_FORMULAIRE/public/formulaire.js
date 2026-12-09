const formulaire = document.getElementById('formulaire');
const liste = document.getElementById('liste');

function afficherProfils() {
  fetch('/noms')
    .then(reponse => reponse.json())
    .then(profils => {
      liste.innerHTML = '';
      profils.forEach(profil => {
        liste.innerHTML += '<p>' + profil.prenom + ' ' + profil.nom + ' - ' + profil.email + '</p>';
      });
    });
}

formulaire.onsubmit = function (event) {
  event.preventDefault();
  fetch('/noms', { method: 'POST', body: new URLSearchParams(new FormData(formulaire)) })
    .then(reponse => reponse.text())
    .then(message => { alert(message); formulaire.reset(); afficherProfils(); });
};

afficherProfils();
