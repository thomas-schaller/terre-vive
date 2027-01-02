# P5 — Comparaison des fonctionnalités graphiques

> Document historique du prototype comparatif. Depuis l'[ADR-0008](../adr/0008-csharp-monogame.md), MonoGame est retenu ; pour reproduire les commandes Godot utiliser [archive/godot-p6](https://github.com/thomas-schaller/terre-vive/tree/archive/godot-p6).

Prototype comparatif, non version de production. Les comportements de P3 et P4 restent actifs et communs aux deux moteurs.

| Fonction | Godot .NET | MonoGame |
|---|---|---|
| Terrain | Textures 32×32 et DrawTexture | Textures 32×32 et SpriteBatch |
| Personnage | Frames de texture directionnelles | Frames de texture directionnelles |
| Éclairage ambiant | CanvasModulate natif | Multiplication explicite des teintes à chaque dessin du monde |
| Interface | CanvasLayer, Panel, Label, ProgressBar, Button natifs | Textures bitmap, rendu écran et zones de clic explicites |
| Carte locale | TextureRect native | Texture affichée dans le panneau bitmap |
| Diagnostics | CanvasLayer existant | SpriteBatch existant |

## Fonctionnalités

- Quatre terrains avec textures pixel art temporaires originales communes. Personnages de même taille (22 px), bleu joueur et rouge PNJ, quatre directions et quatre poses (repos + trois pas). La pose dépend des ticks et du mouvement interpolé, et se fige pendant une pause. Il ne s'agit pas encore d'un pipeline d'animation de production.
- Lumière ambiante variable en fonction de l'heure virtuelle : jour de 7 h à 19 h, pleine lumière autour de midi, teinte bleutée nocturne. Transition expérimentale autour du lever et coucher (6–8 h et 18–20 h), sans règle métier nouvelle. Éclairage global uniquement : pas d'ombres ni de lumière locale. Le HUD n'est pas teinté. Les différences de gamma/rendu natif peuvent produire des écarts de couleur.
- HUD de démonstration avec deux jauges fictives fixes (santé/endurance, sans logique métier), boutons Carte et Inventaire.
- Carte locale centrée sur le joueur sur 81×81 cellules, avec terrains déjà générés (par joueur ou PNJ), cases non générées sombres et positions des personnages. Elle est en lecture seule et ne déclenche pas de génération. Cette carte technique n'est pas encore la carte de connaissance du joueur.
- Inventaire fictif en lecture seule avec les six emplacements validés, vides ; pas d'objets, de collecte, de transfert, de progression ou de système d'équipement implémentés.
- Ouverture de la carte ou de l'inventaire suspend la simulation et l'horloge, sans rattrapage. Fermer restaure la pause manuelle éventuelle.
- Diagnostics P3 conservés, enrichis du nombre de cellules générées et des coordonnées du joueur.

## Commandes

| Commande | Action |
|---|---|
| Flèches | Déplacement cardinal |
| Espace | Pause manuelle / reprise hors écran |
| F3 | Afficher/masquer les diagnostics |
| M / bouton Carte | Carte locale, ouvrir/fermer |
| I / bouton Inventaire | Inventaire fictif, ouvrir/fermer |
| Échap | Fermer l'écran ouvert ; sinon quitter |

## Protocole comparatif P6 (à réaliser après validation P5)

Relancer Godot .NET et MonoGame comme dans [P3](prototype-p3.md), séparément, même nombre de PNJ, résolution 960×640 et configuration équivalente. Observer les FPS, TPS, coûts moyen/maximal, mémoire RSS et compteur de cellules à 100 et 1 000 PNJ. Vérifier les déplacements, pose orientée et animation, transitions lumineuses (à cadence normale 1 minute réelle = 1 heure virtuelle ; coucher environ 12 minutes après 7 h), commandes et clics, et pause sans rattrapage sur carte/inventaire. Comparer facilité de modification, débogage et quantité de code spécifique au moteur. Les résultats P3 du propriétaire (environ 60 ticks/s dans les deux moteurs) ne constituent pas une mesure de P5.

Les fonctions natives utilisées par Godot facilitent la création de contrôles, tandis que MonoGame requiert ici un rendu et une gestion de clics dédiés ; une bibliothèque UI MonoGame pourrait modifier ce constat et n'est pas incluse. L'animation est volontairement commune et ne compare pas encore AnimatedSprite2D, AnimationPlayer ou un pipeline externe. P6 et la décision finale restent ouverts.

## Validation automatisée

Les tests de génération et de présentation ont été écrits avant l'implémentation. Le [run RED](https://github.com/thomas-schaller/terre-vive/actions/runs/53190319407) échoue sur les types de génération absents. Le [run GREEN](https://github.com/thomas-schaller/terre-vive/actions/runs/53190867177) valide les deux adaptateurs et 38 tests, puis le [run final](https://github.com/thomas-schaller/terre-vive/actions/runs/53191186661) valide 18 tests domaine, 23 tests application (41 au total) et la compilation de toute la solution sans erreur ni avertissement. La recette graphique et les mesures de performance restent à effectuer manuellement sur Ubuntu.

## Retour de recette et correction Godot

Le propriétaire observe l'assombrissement à 19 h dans les deux moteurs, conforme au cycle prévu. Dans Godot, les jauges apparaissaient comme un cadre gris transparent et les raccourcis M/I ne réagissaient pas, alors que les boutons fonctionnaient.

Correction limitée à l'adaptateur Godot : styles explicites de fond et remplissage des ProgressBar, plage 0–100 et valeur de démonstration 100 après ajout au parent ; traitement des événements clavier logiques dans _Input, avant la GUI, avec caractère Unicode en complément pour les dispositions AZERTY/QWERTY. Les événements de répétition et raccourcis avec Ctrl/Alt/Meta sont ignorés. Aucun changement de simulation, de luminosité ou de MonoGame.

Recette à répéter dans Godot, avec le jeu ayant le focus : vérifier le remplissage vert de Santé et jaune d'Endurance, appuyer sur M puis M (ouvrir/fermer), I puis I, maintenir une touche (pas de basculements répétés), et vérifier les boutons, Échap et la pause sans rattrapage. Tester si possible en jeu intégré à l'éditeur et dans une fenêtre indépendante. La compilation et les tests du cœur ne remplacent pas cette recette visuelle.

Le propriétaire confirme sur son poste Ubuntu que les jauges sont désormais visibles dans Godot et que M/I fonctionnent. La correction est validée par l'utilisateur. L'assombrissement a également été observé dans les deux moteurs. Les mesures quantitatives restent à réaliser dans [P6](prototype-p6.md).
