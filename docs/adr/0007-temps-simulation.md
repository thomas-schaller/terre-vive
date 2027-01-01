# ADR-0007 — Temps de simulation et ordonnanceur

- Date de formalisation : 1 janvier 2027
- Statut : accepté (décisions préalablement validées et consignées dans AGENTS.md ; paramètres d'expérimentation distincts).

## Contexte

Le monde doit évoluer indépendamment de la fréquence de rendu. Certains systèmes nécessitent une réponse immédiate, d'autres sont coûteux ou naturellement lents. Le prototype doit pouvoir comparer plusieurs moteurs graphiques sans dupliquer les règles.

## Décision validée

- 60 ticks fixes par seconde réelle active, soit une seconde virtuelle par tick.
- Compteur entier 64 bits, indépendant du moteur et sauvegardable.
- Ordonnanceur central, ordre déterminé, périodes configurables par système, traitements périodiques et événementiels.
- Répartir les traitements coûteux sur plusieurs ticks en préservant les invariants. Les événements critiques n'attendent pas une échéance périodique.
- Simulation monothread initialement, testable sans rendu, avec avancement manuel des ticks.
- Rendu indépendant et interpolé ; pause sans rattrapage, aucune évolution hors session.
- Aucun choix définitif de langage ou moteur n'est impliqué.

## Expérimentation P3

Cœur C# partagé, accumulateur fractionnaire dans PrototypeSession, systèmes de déplacement et de décision. Déplacement P1 toutes les 12 ticks, décisions PNJ toutes les 30 ticks réparties par identifiant. Ces périodes et les comportements de navigation sont des paramètres expérimentaux, non des règles définitives. Les autres systèmes ne sont pas implémentés. La sauvegarde du compteur, les événements et la politique de retard restent à développer.

## Conséquences et réévaluation

Vérifier la reproductibilité, les invariants et le rapport temporel sous différentes fréquences de rendu. Mesurer le coût réel avant de décider d'une stratégie de retard, d'une parallélisation ou de changer le moteur. Voir [P3](../architecture/prototype-p3.md).
