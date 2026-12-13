# ADR-0004 — Temps arrêté hors session

Date : 2026-12-13
Statut : accepté

Contexte : monde autonome durant le jeu.
Décision : aucune évolution lorsque le jeu est fermé ; reprendre l'état et le temps de simulation sauvegardés sans rattrapage du temps réel.
Conséquences : persister horloge et état. Tester sauvegarde/reprise après durée réelle arbitraire. Politique de pause et session multijoueur à définir ultérieurement.

Complément accepté : rapport fixe de 1 minute réelle pour 1 heure virtuelle pendant le jeu actif, sans accélération à la demande du joueur. Aucun besoin de sommeil obligatoire pour le joueur ; les besoins des PNJ et les règles de pause restent ouverts. Tester le rapport temporel indépendamment du rendu et l'absence de rattrapage hors session.
