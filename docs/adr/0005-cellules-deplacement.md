# ADR-0005 — Cellules, déplacement et occupation

Date : 2026-12-13
Statut : accepté

Décision : une cellule correspond à la taille d'un personnage ; déplacement case par case ; une seule entité par case ; première version sans relief. La grille 3D lazy reste la cible.
Conséquences : vérifier l'exclusivité de l'occupation lors de chaque déplacement. Complément accepté : déplacement dans quatre directions cardinales (sans diagonale) en temps réel, par cellules, avec animation fluide. Les objets au sol ne bloquent pas l'occupation exclusive des entités bloquantes. Réservations et classification des autres éléments restent à préciser.

Révision du 13 décembre 2026 : le choix antérieur de huit directions est annulé ; seuls les déplacements orthogonaux sont autorisés. Le voisinage de génération reste une décision distincte.
