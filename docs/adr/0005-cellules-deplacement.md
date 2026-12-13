# ADR-0005 — Cellules, déplacement et occupation

Date : 2026-12-13
Statut : accepté

Décision : une cellule correspond à la taille d'un personnage ; déplacement case par case ; une seule entité par case ; première version sans relief. La grille 3D lazy reste la cible.
Conséquences : vérifier l'exclusivité de l'occupation lors de chaque déplacement. Interpolation, réservation, diagonales, temporalité et définition précise d'entité restent à valider.
