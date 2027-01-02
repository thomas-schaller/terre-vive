# P4 — Génération procédurale du monde

> Document historique du prototype comparatif. Depuis l'[ADR-0008](../adr/0008-csharp-monogame.md), MonoGame est retenu ; pour reproduire les commandes Godot utiliser [archive/godot-p6](https://github.com/thomas-schaller/terre-vive/tree/archive/godot-p6).

Périmètre expérimental validé ; le moteur final reste ouvert. Ce prototype remplace la carte fixe de P3 par un monde horizontal extensible.

## Domaine commun

- TerrainMap conserve les cellules en dictionnaire creux indexé par GridPosition (X, Y, Z). En P4 seul Z=0 est jouable, conformément à la V1 sans relief. Les coordonnées négatives sont valides ; il n'y a pas de bord de carte prédéfini. Les coordonnées entières et la mémoire physique imposent néanmoins des limites techniques.
- Les terrains provisoires sont herbe, forêt, roche et eau. Dans cet essai seulement, herbe et forêt sont praticables, roche et eau bloquantes. L'occupation par un personnage demeure exclusive.
- La génération est contextuelle : poids de base expérimentaux (65,20,10,5), bonus 15 par voisin déjà généré du même type parmi les huit voisins horizontaux, tirage pondéré par générateur pseudo-aléatoire avec graine fixe 42. Ces paramètres sont injectables dans TerrainGenerationSettings ; ni les coefficients, ni les classifications, ni l'algorithme définitif ne sont décidés. Même graine **et même ordre de génération** donnent les mêmes cellules. Un autre ordre peut changer le résultat ; il faudrait conserver les cellules et l'état aléatoire pour une future sauvegarde.
- Une clairière initiale 5×5 garantit le départ du joueur. Les surfaces 32×32, 64×64 et 96×96 de P3 deviennent des zones initiales de peuplement, non des limites. Chaque personnage révèle un carré de rayon 17 cellules à son apparition, puis seulement la nouvelle bande de cellules lors d'un déplacement. Joueur et PNJ suivent les mêmes règles, y compris hors écran.
- Une lecture de terrain, un rendu, la carte ou une recherche de chemin ne génèrent jamais de cellule. Une cellule non générée n'est pas praticable. Les cellules générées restent en mémoire, sans régénération ni éviction.
- Les PNJ choisissent une destination locale sans clamp aux anciennes limites ; A* traverse uniquement le terrain connu et praticable, avec une limite expérimentale de 512 expansions pour contenir le coût sur grande carte. En cas d'échec, nouvelle décision périodique. Aucune IA définitive.
- Les deux adaptateurs parcourent uniquement les cellules de la fenêtre et lisent les positions des personnages ; le rendu n'influence pas la génération.

## Vérification manuelle

- Lancer les deux moteurs avec le même nombre de PNJ (100, puis 1 000).
- Se déplacer au-delà de la zone initiale (coordonnées négatives possibles), en contournant les obstacles ; vérifier l'évolution du compteur CELLULES du panneau F3.
- Rester immobile et observer l'exploration des PNJ ; avec 0 PNJ, le compteur reste stable sans déplacement du joueur.
- Revenir sur ses pas : les terrains doivent être identiques.
- Tester la pause : ni l'heure, ni les positions, ni le compteur CELLULES ne doivent évoluer.
- Observer les TPS, le coût max et la mémoire RSS pendant l'exploration. Les performances P3 ne garantissent pas celles de P4 ; P4 conserve toutes les cellules et peut donc faire croître la mémoire au fil du temps.

La génération verticale, le streaming/éviction, la sauvegarde, la génération par chunks et les règles de biome définitives sont hors périmètre. L'affichage peut montrer du noir au-delà de la zone révélée, notamment si la fenêtre est fortement agrandie.
