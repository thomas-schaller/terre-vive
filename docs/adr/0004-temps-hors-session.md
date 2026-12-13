# ADR-0004 — Temps arrêté hors session

Date : 2026-12-13
Statut : accepté

Contexte : monde autonome durant le jeu.
Décision : aucune évolution lorsque le jeu est fermé ; reprendre l'état et le temps de simulation sauvegardés sans rattrapage du temps réel.
Conséquences : persister horloge et état. Tester sauvegarde/reprise après durée réelle arbitraire. Politique de pause et session multijoueur à définir ultérieurement.
