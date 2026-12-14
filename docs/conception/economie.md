# Économie

## Décision validée
Les caravanes sont rattachées à une communauté sédentaire ; elles ne constituent pas une communauté mobile. Les tribus nomades et compagnies itinérantes ne sont pas modélisées pour le moment. Composition, destination, mission, rattachement des membres et devenir en cas d'abandon (distinct de la destruction) restent à définir.

## Proposition
Stocks, production, consommation, échanges et capacités de stockage par communauté.
Chaînes : champ → blé → moulin → farine → boulangerie ; forêt → bois → scierie ; cellules de minerai → extraction directe → minerai → forge (transformations intermédiaires à définir).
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

## Construction, intégrité et fonctionnement — décisions validées
- Construction avec ressources et durée ; présence physique d'un ou plusieurs constructeurs, sans profession spécialisée obligatoire. La compétence de construction influence vitesse et qualité.
- Chantier interruptible avec conservation de la progression, ou abandonnable. Transport des matériaux jusqu'au chantier. Composants construits visibles, physiquement présents et utilisables individuellement.
- V1 : plans prédéfinis uniquement. Construction libre, approche hybride, modifications et agrandissements de bâtiments existants reportés. Le remplacement d'un composant par un autre matériau est reporté après la V1. Les plans ne sont pas modifiables en V1 ; un chantier abandonné peut être repris.
- Chaque composant et chaque objet a une intégrité actuelle et une intégrité maximale ; zéro entraîne la destruction. La robustesse est représentée par l'intégrité maximale, sans coefficient de résistance distinct. Les maxima dépendent notamment du matériau ; 100 pour une palissade en bois et 1000 pour un mur en pierre sont des exemples, non un barème. Les jauges de besoins des personnages restent bornées de 0 à 100.
- Mur ou porte détruit : passage possible, sous réserve des autres obstacles. Réparation individuelle nécessitant des matériaux. Pas de dégradation temporelle des composants sauf abandon. Démantèlement volontaire avec récupération partielle des matériaux ; destruction produisant des débris.
- Un bâtiment dont les composants obligatoires restent fonctionnels continue de fonctionner malgré des dégâts partiels ; la destruction d'un composant obligatoire le rend inutilisable. Un bâtiment inutilisable ne compte plus comme bâtiment de la communauté. Une seule fonction par bâtiment en V1.
- Le matériau détermine les ressources nécessaires, influence le coût et la durée de construction ainsi que l'intégrité maximale.
- À préciser : critères de complétude des plans, formule de qualité et d'intégrité maximale, durée et quantité des réparations, gestion des débris et modalités de contrôle de présence territoriale. Ne pas confondre utilisation physique d'un composant et fonctionnement du bâtiment.

## Construction et survie des communautés — complément validé
- Un chantier abandonné peut être repris. Les plans prédéfinis ne sont pas modifiables en V1 ; construction composant par composant.
- La qualité de construction influence l'intégrité maximale. Pas de jauge d'intégrité globale du bâtiment.
- Un composant partiellement endommagé (intégrité strictement positive) reste fonctionnel ; un bâtiment dont les composants obligatoires sont présents et non détruits reste fonctionnel malgré ces dégâts. La destruction d'un composant obligatoire rend le bâtiment inutilisable.
- La réparation prend du temps, requiert une présence physique et une quantité de matériaux dépendant des dégâts.
- Les débris ne bloquent pas les déplacements, peuvent être exploités, possèdent leur propre intégrité et peuvent disparaître. Les modalités de diminution de cette intégrité, de récupération et de disparition restent à préciser.
- Le remplacement d'un composant par un composant d'un autre matériau est reporté après la V1.
- Une communauté déjà fondée qui ne possède plus de bâtiment opérationnel continue d'exister tant qu'au moins un de ses membres reste physiquement dans son territoire. Elle conserve alors son territoire et peut reconstruire. L'absence de bâtiment opérationnel ne déclenche donc pas à elle seule destruction, libération du territoire, dissolution de caravane ou perte des rattachements. Si aucun membre ne reste dans le territoire et qu'aucun bâtiment n'est opérationnel, la communauté ne bénéficie plus de cette exception ; appliquer les règles de disparition et leurs conséquences. La fondation initiale requiert toujours un premier bâtiment. Les modalités exactes de contrôle de présence (déplacements transitoires, dernier membre en déplacement, perte du dernier composant physique) restent à préciser.
- Une ouverture créée par destruction d'un mur ou d'une porte est franchissable si aucun autre obstacle bloquant ne l'occupe ; les débris ne bloquent pas le passage.

## Catalogue et fonctionnement des bâtiments — décisions validées
Catalogue retenu pour le moment : cabane et maison (logement), entrepôt (stockage), scierie (transformation du bois), champ (production agricole), grenier (stockage alimentaire), forge (fabrication métallique), atelier (fabrication), marché (commerce), boutique (vente), auberge (hébergement temporaire), infirmerie (soins), tour de garde (surveillance), palissade et rempart (protection physique), porte fortifiée (contrôle des accès). Les dimensions, recettes, capacités, exigences fonctionnelles et classification des champs et fortifications vis-à-vis du minimum de bâtiments d'une communauté restent à préciser.
Pas de bâtiment carrière ou mine nécessaire : la pierre et les minerais sont récupérés directement en cassant les cellules de pierre ou de minerai. Ne pas imposer de bâtiment d'extraction. Taverne, caserne, temple, bibliothèque, école et écurie non retenus pour le moment.
- Selon sa fonction, un bâtiment peut fonctionner sans travailleur ou automatiquement, ou nécessiter un ou plusieurs travailleurs. Capacité maximale de travailleurs ; présence physique obligatoire pour le travail.
- Production non instantanée, intrants selon recette, compétence des travailleurs influençant la production.
- Capacité de stockage interne ; fonctionnement continu possible par relais de travailleurs ; inactivité temporaire autorisée.
- Transport physique des ressources entre bâtiments ; utilisation par des personnages d'autres factions selon les droits d'accès.
- Plusieurs plans prédéfinis peuvent correspondre à une même fonction ; dimensions et équipements influencent les capacités. Une seule fonction par bâtiment en V1.
Les quantités, durées, recettes, modalités de stockage et de travail restent à définir.
