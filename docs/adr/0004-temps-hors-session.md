# ADR-0004 — Temps arrêté hors session

Date : 2026-12-13
Statut : accepté

Contexte : monde autonome durant le jeu.
Décision : aucune évolution lorsque le jeu est fermé ; reprendre l'état et le temps de simulation sauvegardés sans rattrapage du temps réel.
Conséquences : persister horloge et état. Tester sauvegarde/reprise après durée réelle arbitraire. Politique de pause multijoueur à définir ultérieurement.

Complément accepté : rapport fixe de 1 minute réelle pour 1 heure virtuelle pendant le jeu actif, sans accélération à la demande du joueur. Aucun besoin de sommeil obligatoire pour le joueur ; les règles de pause sont précisées ci-dessous. Tester le rapport temporel indépendamment du rendu et l'absence de rattrapage hors session.

Complément accepté : cycle jour/nuit en V1, sommeil nécessaire aux PNJ mais non au joueur ; comportements et populations présentes varient selon le moment de la journée. Calendrier complet, saisons, années et vieillissement reportés à des évolutions ultérieures. Horaires, fatigue et règles de récupération non définis.

Complément accepté : en solo, inventaire, carte et dialogues suspendent la simulation sans rattrapage à la reprise. PNJ : sommeil moyen cible de 8 heures virtuelles, horaires variables, chronotype diurne/nocturne et jauge d'énergie décroissante plus vite pendant la période défavorable. Paramètres chiffrés de la jauge non validés.

Complément accepté : lever du soleil à 7 h, coucher à 19 h (12 heures de jour et 12 heures de nuit). Transition lumineuse non définie. Les autres besoins des PNJ seront étudiés progressivement.
