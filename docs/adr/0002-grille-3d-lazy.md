# ADR-0002 — Vue du dessus et grille 3D lazy

Date : 2026-12-13
Statut : accepté

Contexte : terrain transformable avec niveaux verticaux et affichage 2D.
Décision : vue du dessus, grille logique tridimensionnelle, génération des niveaux supérieurs ou inférieurs seulement si nécessaire.
Conséquences : distinguer absence de génération et vide ; sauvegarder les modifications ; gérer les passages entre niveaux. Stockage creux par chunks proposé mais non validé, taille et déclencheurs à définir. Mesurer mémoire, latence et cohérence.
