# Économie

## Décision validée
Les caravanes sont rattachées à une communauté sédentaire ; elles ne constituent pas une communauté mobile. Les tribus nomades et compagnies itinérantes ne sont pas modélisées pour le moment. Composition, destination, mission, rattachement des membres et devenir en cas d'abandon (distinct de la destruction) restent à définir.

## Proposition
Stocks, production, consommation, échanges et capacités de stockage par communauté.
Chaînes : champ → blé → moulin → farine → boulangerie ; forêt → bois → scierie ; mine → minerai → forge.
Les bâtiments demandent des travailleurs, intrants et capacités. La population consomme nourriture et logement ; les déficits influencent moral et migration.
Les caravanes relient producteurs et consommateurs ; les attaques perturbent les flux.
La croissance exige des excédents durables et des capacités disponibles.
Invariants : stocks non négatifs, transferts conservant les quantités, production limitée par les intrants.
## À valider
Ressources, monnaie, prix, recettes, temps de production, commerce et granularité des stocks.

## Cycle de vie et rattachements — décisions validées le 14 décembre 2026
Destruction d'une communauté : ses habitants survivants perdent uniquement leur rattachement communautaire ; ils conservent leur faction tant qu'elle existe. Une faction sans communauté est dissoute et ses membres deviennent sans faction. Un personnage sans faction ni communauté qui construit son premier bâtiment fonde simultanément une communauté et une faction. À la mort du chef de communauté, désigner un nouveau chef ; à la mort du chef de faction, désigner un successeur parmi les chefs de communauté de cette faction. Quitter une faction rend indépendant, quitter une communauté supprime uniquement le rattachement communautaire. Un personnage sans faction rejoignant une communauté adopte la faction de son chef. Une caravane dont la communauté est détruite est dissoute.
Les critères de sélection des successeurs, la gestion d'une communauté sans candidat admissible et le devenir des membres et biens d'une caravane dissoute restent à définir. La dissolution d'une faction ne supprime pas les personnages ni leurs rattachements communautaires encore valides. Respecter les invariants de direction et traiter les transitions liées dans une même opération métier.

## Propriété et accès aux bâtiments — validés
Propriétaire unique facultatif (personnage ou communauté, jamais faction directement), propriété indépendante du territoire et de la faction ; vente, don, abandon, revendication autorisés ; récupération possible par la communauté du propriétaire décédé. Confiscation et location ultérieures. Accès configurable par le propriétaire (public, faction, communauté, individus), utilisateurs multiples, intrusion si accès physique sans permission. Mur partagé unique, destruction affectant les deux bâtiments, réparation par les deux propriétaires, suppression volontaire avec accord des deux. Voir docs/conception/batiments.md pour les règles complètes et questions ouvertes.
