# Intelligence artificielle

## Exigence
Les autres héros peuvent intervenir sans le joueur, notamment contre des brigands.

## Propositions
Séparer choix d'objectif, planification et exécution. Aucun paradigme n'est validé.

| Technique | Usage candidat | Coût et limites |
|---|---|---|
| FSM | États locaux simples | Peu coûteuse en général ; complexité des transitions |
| Utility AI | Prioriser besoins et objectifs | Nombre d'options et fréquence d'évaluation ; pas de planification intrinsèque |
| Behavior Trees | Exécution réactive, combat, tâches | Nœuds visités et fréquence des ticks ; branches à concevoir |
| HTN | Décomposer les tâches par méthodes hiérarchiques | Recherche guidée, backtracking possible ; coût de conception |
| GOAP | Trouver une séquence selon préconditions et effets | Recherche potentiellement coûteuse, selon espace d'états, heuristique et replans |

Hypothèse à tester : Utility AI pour objectifs, BT/FSM pour exécution, HTN pour tâches complexes ; GOAP optionnel pour des plans plus libres. Aucun classement universel des coûts. Décisions espacées, budgets de planification, replans sur événements, simulation agrégée à distance. Comparer sur mêmes scénarios et graines : CPU moyen/p95, mémoire, réussite, réactivité, replans, maintenabilité. Référence : https://www.jmis.org/archive/view_article?pid=jmis-10-4-321 .

Actions communes : voyager, commercer, récolter, combattre, accepter une mission.
Les héros peuvent progresser, échouer ou mourir. Les actions distantes peuvent être résolues par un modèle agrégé cohérent.
Aucun LLM requis pour le prototype.
## À valider
Personnalités, connaissances partielles, mémoire, relations, règles de sélection et résolution des missions.

## Décision validée : sommeil et cycle quotidien
Les PNJ ont besoin de sommeil, contrairement au joueur. Le cycle jour/nuit influence les populations présentes et leurs comportements. Pistes non validées : fatigue progressive, rythmes diurnes/nocturnes, arbitrage du repos selon le danger, les tâches et la disponibilité d'un lieu de repos. Les valeurs, horaires, conséquences du manque de sommeil et algorithmes restent à définir.
