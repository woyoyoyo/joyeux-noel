# Joyeux Noël

Cadeau de Noël en escape game sur téléphone (Blazor WebAssembly, .NET 10) :
**« Le Père Noël s'est cassé la figure »**. Une carte de Noël imprimée contient les indices et
un QR code ; le jeu se termine par un billet « Yoyo Airline » pour un city trip de 3 jours.

En ligne : https://woyoyoyo.github.io/joyeux-noel/

## Le scénario

Le Père Noël tombe du traîneau avec le cadeau, qui se déchire en 5 morceaux éparpillés en Europe.
Chrono de 40 min (à zéro : on recommence), indices du lutin à −2 min, mauvais vol à −1 min.
Chaque étape rapporte un morceau 🧩 ; les mots (CITY TRIP · 3 JOURS · 2 PASSAGERS) n'apparaissent qu'à la fin.

| Étape | Interface | Énigme | Sur la carte | Réponse |
|---|---|---|---|---|
| 1. Boîte noire | radar + décodeur à toucher | message « avec une lettre d'avance » | la phrase sur le langage lutin | LONDRES |
| 2. Londres | rue sous la pluie | sac à 4 molettes, heure de Londres | horloge « heure de Paris » | 0925 |
| 3. Heathrow | douane + tableau des départs | 3 questions perso, puis « dis merci » | lettres dorées : OBRIGADO | l'Instant · 22/08 · Energylandia, vol YY 2208 |
| 4. Porto | azulejos | consigne aux molettes en portugais | frise 🔔🎄🍬🧦 | 4231 |
| 5. Rome | fontaine de Trevi | ranger 3 pièces (indices des lutins) | grille du lutin | ⭐ ❄️ 🍪 puis 738 |
| 6. Barcelone | atterrissage → guichet | carré magique de la Sagrada Família | — | 14 · 13 |

Fin : le traîneau décolle, l'enveloppe est à son nom → city trip de 3 jours, au choix
Londres / Porto / Rome / Barcelone → billet à cocher (ville + dates approximatives) → PDF envoyé.
\*Offre soumise à condition de disponibilité des avions.

## Personnaliser

- [CapSurprise/Voyage.cs](CapSurprise/Voyage.cs) : chrono, message de la carte (lettres dorées entre
  crochets), horloge, frise, grille du lutin, villes, billet.
- [CapSurprise/Donnees/Scenario.cs](CapSurprise/Donnees/Scenario.cs) : codes, vols de Heathrow, indices de Rome, questions de la douane,
  carré magique, récompenses.
- [CapSurprise/Composants/Scenes/](CapSurprise/Composants/Scenes/) : textes et dialogues de chaque scène.

Un changement de code ou de carte impose de **réimprimer la carte**.

## Imprimer la carte

Sur le site en ligne, ajouter `?imprimer` à l'adresse : la page affiche les solutions (pour toi),
vérifie les lettres dorées, puis Ctrl+P (cocher « Graphiques d'arrière-plan »).

## Publier

Chaque push sur `main` publie sur GitHub Pages (`.github/workflows/deploy.yml`).
Une fois : *Settings → Pages → Source : GitHub Actions*.

## Rejouer

« Recommencer » en bas de page, ou `?reset` à la fin de l'adresse.
