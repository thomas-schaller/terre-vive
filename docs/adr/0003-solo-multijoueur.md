# ADR-0003 — Solo puis multijoueur

Date : 2026-12-13
Statut : accepté

Contexte : limiter le périmètre initial sans fermer l'extension réseau.
Décision : jeu solo d'abord, évolution future vers le multijoueur.
Conséquences : séparer commandes, état et présentation ; privilégier identifiants stables et validation métier. Serveur autoritaire envisagé, non décidé. Aucun réseau à implémenter maintenant. Réexaminer synchronisation, hébergement et droits lors du cadrage multijoueur.
