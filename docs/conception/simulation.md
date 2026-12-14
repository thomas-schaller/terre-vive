# Simulation du monde

## Exigences
Autonomie et effets visibles du joueur sans centralité systématique.

## Décision validée
Le monde ne progresse pas lorsque le jeu est fermé. La reprise restaure l'état et le temps sauvegardés sans rattrapage du temps réel.

Rapport temporel : 1 minute réelle = 1 heure virtuelle (facteur 60), soit 24 minutes réelles pour une journée virtuelle de 24 heures. Pas de mécanique d'accélération du temps pour le joueur. Pas de besoin de sommeil obligatoire pour le joueur ; les PNJ ont besoin de dormir.

Cycle jour/nuit en V1, avec des populations présentes et des comportements différents selon l'heure. Calendrier complet, saisons, années et vieillissement reportés à une évolution ultérieure ; un compteur de jours et d'heures suffit comme piste pour la V1.

En solo, consultation de l'inventaire, de la carte et dialogues mettent toute la simulation en pause, sans progression de l'horloge ni rattrapage à la reprise. Sommeil des PNJ : durée moyenne cible de 8 heures virtuelles, horaires variables et chronotype diurne/nocturne. Jauge d'énergie décroissante à l'éveil, consommation accrue pendant la période défavorable au chronotype, récupération pendant le sommeil ; coefficients et seuils à valider.

Cycle quotidien validé : lever du soleil à 7 h, coucher à 19 h ; jour de 7 h à 19 h, nuit de 19 h à 7 h. Les autres besoins des PNJ seront étudiés progressivement.

## Propositions
Horloge de simulation distincte du rendu. Pas de temps explicites par système : décisions locales fréquentes, économie quotidienne, démographie et végétation plus lentes.
Appliquer les mêmes règles aux commandes du joueur et des PNJ, sauf asymétries explicitement validées (notamment le besoin de sommeil).
Événements significatifs : identifiant, date, lieu, acteurs, entités affectées, changements et causes connues.
Exemple : menace supprimée → sécurité accrue → échanges possibles → migration si logement et nourriture disponibles.
Limiter les effets boule de neige par des coûts de croissance, contraintes logistiques, épuisement des ressources et rivalités.
Simulation à plusieurs niveaux de détail : local détaillé, distant agrégé ; réconcilier les états sans créer de ressources ou de personnages en double.
Utiliser une graine aléatoire et un ordre de traitement stable pour les tests reproductibles.

## Validation proposée
Comparer des simulations issues du même état : joueur inactif, intervention du joueur, intervention autonome d'un PNJ. Vérifier les chaînes causales, invariants et transformations visibles.
## Questions ouvertes
Cadence des systèmes, transition lumineuse, paramètres de sommeil, politique de pause multijoueur, règles chiffrées, résolution des combats distants, conservation de l'historique.

## Objectifs, tâches, autonomie et logistique — décisions validées
- Trois niveaux de décision : faction (objectifs stratégiques), communauté (objectifs économiques et organisationnels), personnage (actions concrètes). Un objectif peut générer plusieurs tâches, une tâche plusieurs actions ; ce découpage ne prescrit pas une architecture IA.
- Une communauté peut poursuivre plusieurs objectifs simultanément, les prioriser et les abandonner. Les tâches peuvent avoir des dépendances et une priorité.
- Plusieurs personnages peuvent participer à une même tâche. Un personnage peut avoir plusieurs tâches attribuées mais n'en exécute qu'une à la fois. Une tâche peut être interrompue, reprise par un autre personnage, annulée, échouer ou être réattribuée après échec. Un personnage extérieur peut accepter une tâche.
- États de tâche retenus : PENDING (en attente), BLOCKED (prérequis manquants), ASSIGNED (attribuée), IN_PROGRESS (en cours), SUSPENDED (interrompue), COMPLETED (réussie), FAILED (échouée), CANCELLED (annulée). Modalités exactes des transitions et du suivi des contributions multiples à préciser.
- Le personnage peut interrompre une tâche pour satisfaire un besoin ou fuir un danger, abandonner une tâche acceptée, choisir parmi les tâches proposées, demander de l'aide et refuser une tâche dangereuse. La communauté peut retirer une tâche à un personnage et connaître la progression de ses tâches. La rémunération peut influencer l'acceptation. Les changements de situation peuvent entraîner une réévaluation. L'initiative individuelle reste autorisée.
- Tout personnage peut transporter des ressources sans compétence spécifique. Le poids transporté influence la vitesse de déplacement et la consommation d'endurance. Une livraison peut nécessiter plusieurs allers-retours, plusieurs participants, être interrompue ; le chargement peut être temporairement déposé au sol. La communauté peut créer des tâches exclusivement dédiées au transport. La distance intervient dans le choix d'un fournisseur ou coffre.
- Restent ouverts : calcul des priorités, arbitrage des besoins et engagements, attribution et réattribution, persistance de la progression, gestion des réservations lors des transitions, rémunération partielle, coefficients de charge, sélection des itinéraires et architecture IA. Les caravanes restent à étudier séparément. Ne pas introduire de téléportation de ressources.
