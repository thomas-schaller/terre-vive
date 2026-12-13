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
Les PNJ ont besoin de sommeil, contrairement au joueur. Le cycle jour/nuit influence les populations présentes et leurs comportements. Décisions : sommeil moyen cible de 8 heures virtuelles, horaires variables, caractéristique de chronotype diurne/nocturne. Jauge décroissante d'énergie à l'éveil, consommation plus rapide pendant la nuit pour les diurnes et pendant le jour pour les nocturnes ; récupération en dormant. Jauge 0–100 validée. Pistes non validées : consommation favorable 5 points/h, défavorable 10 points/h, récupération 10 points/h, recherche de sommeil à 20 points ; arbitrage du repos selon danger, tâches et lieu disponible. Ces valeurs sont illustratives, à calibrer sur plusieurs cycles ; elles ne garantissent pas une moyenne stable de 8 h/jour. Horaires, conséquences du manque de sommeil et algorithmes restent à définir.

Cycle de référence validé : jour de 7 h à 19 h, nuit de 19 h à 7 h. Les autres besoins (faim, soif, etc.) seront étudiés progressivement, sans présumer de leur inclusion ni de leurs paramètres.

Périmètre V1 des jauges : santé, fatigue/énergie (PNJ seulement), endurance. Autres besoins et aspirations : [catalogue de propositions](besoins-personnages.md). Les préférences de faction restent des pistes à étudier ; les guerres permanentes sont symétriques, leurs effets comportementaux restent à définir.

## Gouvernance des factions
Chaque faction et chaque communauté a un chef ; le chef de faction appartient à sa faction et dirige aussi une communauté (validé). Le joueur peut exercer ces fonctions. Proposition : le chef oriente les objectifs stratégiques ; les communautés et personnages gardent une autonomie opérationnelle. Mode de décision, succession et autorité locale à valider.

Communautés sédentaires : le chef est rattaché à sa communauté et sa faction détermine celle de la communauté ; il ne dirige qu'une seule communauté. Les caravanes sont rattachées à une communauté, sans constituer des communautés mobiles. Modalités de décision des caravanes à définir.

Les personnages peuvent être sans faction et sans communauté ; les survivants d'une communauté détruite perdent leur rattachement communautaire, mais conservent leur faction tant qu'elle existe. Pistes non validées : recherche d'un refuge, nouvelle affiliation ou fondation d'une communauté. Pas de création automatique de faction.

## Cycle de vie et rattachements — décisions validées le 14 décembre 2026
Destruction d'une communauté : ses habitants survivants perdent uniquement leur rattachement communautaire ; ils conservent leur faction tant qu'elle existe. Une faction sans communauté est dissoute et ses membres deviennent sans faction. Un personnage sans faction ni communauté qui construit son premier bâtiment fonde simultanément une communauté et une faction. À la mort du chef de communauté, désigner un nouveau chef ; à la mort du chef de faction, désigner un successeur parmi les chefs de communauté de cette faction. Quitter une faction rend indépendant, quitter une communauté supprime uniquement le rattachement communautaire. Un personnage sans faction rejoignant une communauté adopte la faction de son chef. Une caravane dont la communauté est détruite est dissoute.
Les critères de sélection des successeurs, la gestion d'une communauté sans candidat admissible et le devenir des membres et biens d'une caravane dissoute restent à définir. La dissolution d'une faction ne supprime pas les personnages ni leurs rattachements communautaires encore valides. Respecter les invariants de direction et traiter les transitions liées dans une même opération métier.
