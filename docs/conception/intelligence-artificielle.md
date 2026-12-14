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
Destruction d'une communauté : ses habitants survivants perdent uniquement leur rattachement communautaire ; ils conservent leur faction tant qu'elle existe. Une faction sans communauté est dissoute ; ses membres rattachés à une communauté active adoptent la faction de celle-ci et les autres deviennent indépendants. Un personnage sans faction ni communauté qui construit son premier bâtiment fonde simultanément une communauté et une faction. À la mort du chef de communauté, désigner un nouveau chef parmi ses habitants ; à la mort du chef de faction, désigner un successeur parmi les chefs de communauté de cette faction. Un habitant peut changer directement de faction, mais ne peut pas renoncer volontairement à sa faction sans en rejoindre une autre. Seule la dissolution de sa faction peut lui faire perdre celle-ci sans remplacement. Un personnage sans communauté peut quitter volontairement sa faction et devenir indépendant. Quitter une communauté supprime uniquement le rattachement communautaire. Un personnage sans faction rejoignant une communauté adopte la faction de son chef. Une caravane dont la communauté est détruite est dissoute.
Le leadership est retenu pour la sélection des successeurs ; son échelle et les règles de départage, la gestion d'une communauté sans candidat admissible et le devenir des membres et biens d'une caravane dissoute restent à définir. La dissolution ne supprime pas les personnages ni leurs rattachements communautaires valides : les habitants adoptent la faction de leur communauté. Respecter les invariants de direction et traiter les transitions liées dans une même opération métier.

## Gouvernance et leadership — complément validé le 14 décembre 2026
Un habitant appartient obligatoirement à une faction : un personnage sans faction qui devient habitant adopte celle du chef. Un habitant peut conserver une faction différente de celle de sa communauté. Le nouveau chef d'une communauté est désigné parmi ses habitants ; une caractéristique de leadership des personnages sert à sélectionner les candidats à la succession, au niveau communautaire et de faction. Un chef peut démissionner volontairement et changer de faction (ce qui modifie la faction de sa communauté). Une communauté peut refuser l'admission d'un personnage. Destitution et contestation d'un changement de chef par départ de la communauté sont acceptées comme évolutions ultérieures.
À préciser : échelle du leadership, mode de classement et départage des ex æquo ; conséquences d'une démission ou d'un changement de faction du chef de faction ; traitement des transitions de direction liées aux changements de faction. Un habitant ne peut pas quitter volontairement sa faction sans en rejoindre une autre. La dissolution est le seul événement permettant la perte de faction sans remplacement pour un habitant ; la règle de résolution entre cette perte et l'interdiction d'un habitant sans faction reste à définir (nouvelle affiliation ou fin du rattachement communautaire). La disparition d'une faction ne détruit pas les personnages ni les autres communautés.

## Révision — perte de faction d'un habitant
Un habitant peut changer directement de faction. Il ne peut pas abandonner volontairement sa faction pour devenir sans faction en restant habitant ; seule la disparition de sa faction peut lui faire perdre son appartenance sans remplacement. Le devenir de son rattachement communautaire en cas de dissolution reste à préciser ; ne pas imposer automatiquement une expulsion ni une adhésion à la faction du chef sans validation. Un personnage sans communauté peut devenir indépendant volontairement.

## Appartenance politique — règle révisée et validée
Un personnage déjà affilié ne peut jamais quitter volontairement sa faction sans en rejoindre une autre, qu'il soit habitant ou non. Seule la dissolution de sa faction entraîne la perte de cette appartenance : s'il est rattaché à une communauté active, il adopte automatiquement la faction du chef de cette communauté ; sinon il devient indépendant. Un changement direct de faction ne supprime pas le rattachement communautaire. Un personnage indépendant qui rejoint une communauté adopte également la faction de son chef.
Appliquer la dissolution et les réaffiliations après résolution des changements de chef et de communauté liés ; ne pas créer de faction automatiquement pour les membres d'une faction dissoute. Les modalités de succession non encore validées restent ouvertes.

## Fabrication, extraction, agriculture et animaux — décisions validées
- Espèces retenues : mouton (viande, cuir, laine ; élevage), cerf (viande, cuir ; chasse), loup (menace pour les personnages et potentiellement les animaux ; comportement précis et produits éventuels à définir). Vache et sanglier non retenus pour le moment. Chasse, élevage et reproduction animale en V1.
- Équipements de fabrication validés : scie (bois vers planches), four (argile vers briques ou farine vers pain), fourneau (fer vers lingots), enclume (lingots vers outils, armes, armures), meule (blé vers farine), établi (planches vers mobilier), établi de couture (laine/cuir vers vêtements et bandages). Les équipements de production doivent obligatoirement être installés à l'intérieur d'un bâtiment ; installation extérieure interdite. Scierie, forge et atelier sont les bâtiments associés ; moulin et boulangerie avaient été proposés comme alternatives à l'atelier, leur éventuelle introduction comme nouveaux types de bâtiment reste à préciser.
- Fabrication sans bâtiment possible uniquement pour les recettes ne nécessitant pas d'équipement de fabrication installé. Une recette définit ses intrants et sa durée ; la compétence influence vitesse et qualité ; la qualité des intrants influence celle du produit. Fabrication interruptible avec conservation de la progression.
- Les outils perdent de l'intégrité lors de leur utilisation et peuvent être réparés. Abattage des arbres et extraction de pierre nécessitent un outil ; récolte du blé et extraction de terre/argile possibles sans outil, mais plus lentes. Outils précis et règles d'extraction du fer à définir.
- Arbres à régénération naturelle ; gisements de pierre, fer et argile non renouvelables. Les cultures prennent du temps à pousser ; le blé récolté peut servir de semence.
- Les recettes exactes, durées, capacités, qualité, mécanismes de reproduction, domestication, alimentation animale, comportement du loup, conditions de croissance et de régénération restent à définir. Aucun nouveau besoin individuel de faim n'est introduit par cette décision.

## Compétences et professions — décisions validées
La profession n'est pas une mécanique de jeu ni une affectation métier autonome : elle est uniquement descriptive et indicative des compétences du personnage. Aucun changement de profession explicite, bonus ou restriction d'action lié à une profession. Les modalités de calcul ou d'affichage d'une appellation indicative restent à définir. La chasse est une activité et non une compétence autonome ; elle utilise principalement le combat à distance ou au corps à corps. Une éventuelle compétence permettant d'éviter l'agressivité animale reste une proposition non validée. Ne pas introduire de compétence de chasse générique. Le catalogue, l'échelle et les principes de progression sont validés ci-dessous ; leurs paramètres chiffrés restent à définir.

## Catalogue et progression des compétences — décisions validées
- Quinze compétences : construction, abattage, extraction, agriculture, élevage, menuiserie, forge, maçonnerie, couture, cuisine, médecine, commerce, combat au corps à corps, combat à distance, défense. Pas de compétence de chasse ; leadership reste une caractéristique distincte.
- Chaque personnage peut posséder toutes les compétences, chacune de 0 à 100. Un niveau zéro n'interdit pas l'action associée, sous réserve des autres prérequis (outils, ressources, équipements, etc.). Aucune limite du nombre de compétences maîtrisées.
- Progression par la pratique, plus lente à mesure que le niveau augmente ; une action échouée peut aussi faire progresser, mais moins. Pas de diminution en l'absence de pratique. Niveaux initiaux variables ; même système pour joueur et PNJ. Transmission de connaissances reportée après la V1.
- La communauté peut attribuer des tâches selon les compétences de ses habitants ; ceux-ci peuvent refuser et agir de leur propre initiative. Pas de profession comme entité métier ou restriction : appellation uniquement indicative.
- Restent ouverts : formule de progression, granularité des points, fréquence de gain, niveaux initiaux, effets chiffrés sur les actions, critères de sélection et de refus de tâches, affichage des professions indicatives. Les critères de disponibilité, fatigue, santé, distance et urgence sont des pistes d'IA, non des règles validées.

## Économie, inventaires et échanges — décisions validées
- Les ressources et objets transportables n'ont pas de propriétaire propre : leur rattachement économique découle de leur emplacement (inventaire d'un personnage, coffre d'un personnage, coffre d'une communauté, ou sol sans rattachement). Pas d'ownerId sur une ressource ou un objet transportable ; propriété des bâtiments inchangée. Un personnage peut transporter des ressources destinées à sa communauté, mais elles ne rejoignent le stock communautaire qu'au dépôt dans un coffre communautaire. Pas de distinction de propriété individuelle/communautaire dans un même inventaire. Don, transfert et abandon se traduisent par des déplacements physiques d'objets. Les factions ne disposent pas de stock propre. Modalités de propriété et d'accès des coffres, notamment pendant leur transport, à préciser.
- Une monnaie unique, sous forme d'objets physiques ; personnages et communautés peuvent disposer de monnaie via leurs inventaires/coffres. Troc autorisé. Échanges entre personnages, entre communautés, et entre personnage et communauté, avec accord des deux parties. Prix variables selon offre et demande, influencés par la compétence de commerce. Échanges entre factions différentes selon leurs relations.
- Une communauté peut définir des objectifs de production et niveaux de stocks souhaités, produire des excédents pour commercer, acheter au lieu de produire, vendre ses surplus, rémunérer habitants et personnages extérieurs. Travail gratuit pour sa communauté autorisé. Endettement et impôts reportés après la V1.
- Les objectifs de production ne constituent pas des stocks abstraits : stocks calculés à partir des coffres communautaires. Restent à définir les transactions, prix, unité monétaire, rémunérations, permissions, arbitrage des tâches, réservation des ressources et transport. Ne pas introduire de propriété individuelle par objet ni de monnaie virtuelle distincte des objets physiques.
