# Bâtiments : structure physique

## Décisions validées
- Un bâtiment peut occuper plusieurs cellules ; les personnages peuvent y entrer physiquement.
- Les murs bloquent les déplacements et la vision.
- Les portes peuvent être ouvertes, fermées et verrouillées. Une porte fermée bloque le déplacement et la vision.
- Les fenêtres permettent de voir à travers un mur, mais pas de le franchir en V1.
- Les bâtiments peuvent avoir des formes irrégulières, plusieurs entrées et plusieurs pièces.
- Un bâtiment peut être partiellement détruit ; agrandissement et modification reportés après la V1. Changement de fonction précédemment accepté, modalités et périmètre à préciser.
- Plusieurs bâtiments peuvent partager un mur.
- Un toit n'est pas obligatoire.
- Étages et sous-sols sont reportés après la V1, en cohérence avec la grille logique 3D.

## Modèle proposé
Distinguer le bâtiment fonctionnel de ses composants physiques répartis sur la grille (sols intérieurs, murs, portes, fenêtres et éventuellement toit). Une cellule intérieure praticable n'empêche pas l'occupation par un personnage ; les composants bloquants obéissent à leurs propres règles. Le partage d'un mur ne doit pas créer deux composants physiques superposés ; modalités de références et de mise en œuvre à définir ; règles métier de réparation et destruction précisées ci-dessous.

## Questions ouvertes
Définition de la complétude d'un bâtiment, intégrité des composants et du bâtiment, effets d'une destruction partielle, construction et agrandissement, visibilité exacte, accès par clé ou autre mécanisme, types et fonctions, dimensions, traitement des toits à l'affichage. Aucun choix de stockage, de dimensions ni de modèle de dégâts n'est validé.

## Propriété, accès et murs partagés — décisions validées
### Propriété
- Un bâtiment possède au plus un propriétaire : personnage, communauté ou aucun. Une faction n'est pas directement propriétaire.
- Un personnage peut posséder plusieurs bâtiments, y compris dans une communauté à laquelle il n'appartient pas ou sur le territoire d'une autre faction.
- Vente, don, abandon volontaire et revendication d'un bâtiment sans propriétaire sont autorisés.
- Au décès d'un propriétaire, sa communauté peut récupérer son bâtiment, en attendant les mécanismes d'héritage ; cas du propriétaire sans communauté à préciser.
- La confiscation par une communauté est acceptée comme évolution ultérieure.
- Le changement de faction d'une communauté ne modifie pas en lui-même la propriété de ses bâtiments.
### Accès
- Plusieurs personnages peuvent utiliser le même bâtiment. Le propriétaire peut autoriser ou interdire l'accès.
- Accès public, accès réservé aux membres d'une faction, aux habitants d'une communauté ou à des personnages individuellement autorisés.
- Une entrée physiquement possible mais non autorisée constitue une intrusion. La permission d'accès et l'état physique des portes sont distincts.
- Location reportée à une évolution ultérieure.
### Murs partagés
- Un mur partagé est un unique élément physique ; sa destruction affecte les deux bâtiments.
- Les deux propriétaires peuvent réparer ce mur.
- Sa suppression volontaire requiert l'accord des deux propriétaires.
- Modalités de consentement lorsqu'un bâtiment est sans propriétaire, arbitrage des permissions, sanctions des intrusions, revendication concurrente et modalités de vente/don restent à préciser.

Modèle proposé : Building(owner: NONE | CHARACTER | COMMUNITY, accessPolicy, cells, components, function), composants physiques partagés référencés sans duplication. Ne pas confondre propriété territoriale, propriété du bâtiment, droits d'accès et occupation physique. Aucun choix de structure de stockage ni de mécanisme de verrouillage n'est imposé.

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
Catalogue retenu pour le moment : cabane et maison (logement), entrepôt (stockage), scierie (transformation du bois), champ (production agricole), grenier (stockage alimentaire), forge (fabrication métallique), atelier (fabrication), marché (commerce), boutique (vente), auberge (hébergement temporaire), infirmerie (soins), tour de garde (surveillance), palissade et rempart (protection physique), porte fortifiée (contrôle des accès). Les dimensions, recettes, capacités et exigences fonctionnelles restent à préciser ; champs et fortifications ne comptent pas comme bâtiments de la communauté.
Pas de bâtiment carrière ou mine nécessaire : la pierre et les minerais sont récupérés directement en cassant les cellules de pierre ou de minerai. Ne pas imposer de bâtiment d'extraction. Taverne, caserne, temple, bibliothèque, école et écurie non retenus pour le moment.
- Selon sa fonction, un bâtiment peut fonctionner sans travailleur ou automatiquement, ou nécessiter un ou plusieurs travailleurs. Capacité maximale de travailleurs ; présence physique obligatoire pour le travail.
- Production non instantanée, intrants selon recette, compétence des travailleurs influençant la production.
- Capacité de stockage interne ; fonctionnement continu possible par relais de travailleurs ; inactivité temporaire autorisée.
- Transport physique des ressources entre bâtiments ; utilisation par des personnages d'autres factions selon les droits d'accès.
- Plusieurs plans prédéfinis peuvent correspondre à une même fonction ; dimensions et équipements influencent les capacités. Une seule fonction par bâtiment en V1.
Les quantités, durées, recettes, modalités de stockage et de travail restent à définir.

## Ressources et aménagements — décisions validées
- Seuls les bâtiments fonctionnels comptent comme bâtiments pour la communauté. Champs (zones de production), palissades/remparts/portes fortifiées (fortifications), routes/ponts (infrastructures) et lits/coffres/établis (équipements) ne comptent pas à ce titre. L'exception de maintien d'une communauté existante sans bâtiment opérationnel si un membre reste sur son territoire demeure applicable.
- Catalogue naturel V1 retenu : terre, pierre, bois, argile, fer (extrait de cellules de minerai). Catalogue agricole/animal simplifié : blé, viande, cuir, laine. Pas d'autres ressources agricoles ou minerais à introduire sans validation.
- Chaînes validées : bois → planches ; argile → briques ; fer → lingots → outils, armes, armures ; blé → farine → pain ; planches → lits, coffres, établis ; laine et cuir → vêtements et bandages (recettes exactes et répartition des matières à préciser). Terre, pierre et viande également retenues ; usages et modalités précises à définir.
- Ressources physiques, empilables en inventaire, poids, pas de volume en V1, capacité de transport limitée des personnages. Dépôt au sol autorisé et non bloquant.
- Ressources naturelles avec intégrité ; extraction prenant du temps, pouvant requérir un outil ; compétence d'extraction influençant vitesse et quantité obtenue. Certaines ressources se régénèrent, d'autres sont définitivement épuisables. Qualité variable des ressources ; vol et destruction possibles. Péremption alimentaire après la V1.
- Stockage physique ; pas de stock communautaire abstrait indépendant des ressources réellement présentes. Stock communautaire agrégé calculé à partir des coffres de la communauté ; pas de propriété distincte au niveau des ressources.
- À définir : affectation précise des équipements aux bâtiments, modalités d'élevage/chasse et de collecte des ressources animales, recettes, quantités, poids, qualité, capacités, outils, durées et usages de terre/pierre. Ne pas présumer que des bâtiments supplémentaires (moulin, boulangerie, four, élevage) sont validés.

## Fabrication, extraction, agriculture et animaux — décisions validées
- Espèces retenues : mouton (viande, cuir, laine ; élevage), cerf (viande, cuir ; chasse), loup (menace pour les personnages et potentiellement les animaux ; comportement précis et produits éventuels à définir). Vache et sanglier non retenus pour le moment. Chasse, élevage et reproduction animale en V1.
- Équipements de fabrication validés : scie (bois vers planches), four (argile vers briques ou farine vers pain), fourneau (fer vers lingots), enclume (lingots vers outils, armes, armures), meule (blé vers farine), établi (planches vers mobilier), établi de couture (laine/cuir vers vêtements et bandages). Les équipements de production doivent obligatoirement être installés à l'intérieur d'un bâtiment ; installation extérieure interdite. Scierie, forge et atelier sont les bâtiments associés ; moulin et boulangerie avaient été proposés comme alternatives à l'atelier, leur éventuelle introduction comme nouveaux types de bâtiment reste à préciser.
- Fabrication sans bâtiment possible uniquement pour les recettes ne nécessitant pas d'équipement de fabrication installé. Une recette définit ses intrants et sa durée ; la compétence influence vitesse et qualité ; la qualité des intrants influence celle du produit. Fabrication interruptible avec conservation de la progression.
- Les outils perdent de l'intégrité lors de leur utilisation et peuvent être réparés. Abattage des arbres et extraction de pierre nécessitent un outil ; récolte du blé et extraction de terre/argile possibles sans outil, mais plus lentes. Outils précis et règles d'extraction du fer à définir.
- Arbres à régénération naturelle ; gisements de pierre, fer et argile non renouvelables. Les cultures prennent du temps à pousser ; le blé récolté peut servir de semence.
- Les recettes exactes, durées, capacités, qualité, mécanismes de reproduction, domestication, alimentation animale, comportement du loup, conditions de croissance et de régénération restent à définir. Aucun nouveau besoin individuel de faim n'est introduit par cette décision.

## Économie, inventaires et échanges — décisions validées
- Les ressources et objets transportables n'ont pas de propriétaire propre : leur rattachement économique découle de leur emplacement (inventaire d'un personnage, coffre d'un personnage, coffre d'une communauté, ou sol sans rattachement). Pas d'ownerId sur une ressource ou un objet transportable ; propriété des bâtiments inchangée. Un personnage peut transporter des ressources destinées à sa communauté, mais elles ne rejoignent le stock communautaire qu'au dépôt dans un coffre communautaire. Pas de distinction de propriété individuelle/communautaire dans un même inventaire. Don, transfert et abandon se traduisent par des déplacements physiques d'objets. Les factions ne disposent pas de stock propre. Modalités de propriété et d'accès des coffres, notamment pendant leur transport, à préciser.
- Une monnaie unique, sous forme d'objets physiques ; personnages et communautés peuvent disposer de monnaie via leurs inventaires/coffres. Troc autorisé. Échanges entre personnages, entre communautés, et entre personnage et communauté, avec accord des deux parties. Prix variables selon offre et demande, influencés par la compétence de commerce. Échanges entre factions différentes selon leurs relations.
- Une communauté peut définir des objectifs de production et niveaux de stocks souhaités, produire des excédents pour commercer, acheter au lieu de produire, vendre ses surplus, rémunérer habitants et personnages extérieurs. Travail gratuit pour sa communauté autorisé. Endettement et impôts reportés après la V1.
- Les objectifs de production ne constituent pas des stocks abstraits : stocks calculés à partir des coffres communautaires. Restent à définir les transactions, prix, unité monétaire, rémunérations, permissions, arbitrage des tâches, réservation des ressources et transport. Ne pas introduire de propriété individuelle par objet ni de monnaie virtuelle distincte des objets physiques.

## Économie, inventaires et échanges — décisions validées
- Une ressource ou un objet transportable ne possède pas de propriétaire individuel (pas de ownerId sur les ressources). Sa possession découle de sa localisation physique : inventaire d'un personnage, coffre personnel, coffre communautaire ou sol. Distinguer propriété des bâtiments/contenants et localisation du contenu. Une ressource collectée, y compris pour une tâche communautaire, rejoint l'inventaire du collecteur avant son éventuel dépôt ; la tâche peut définir une destination, sans propriété attachée à l'objet. Les dons, échanges, abandons et transports sont des transferts physiques, pas des changements d'un propriétaire de ressource. Pas de stock abstrait ni de trésorerie abstraite de faction.
- Monnaie unique, physique, transportable et stockable par les personnages et communautés. Commerce direct entre personnages, entre communautés et entre personnage et communauté ; troc autorisé ; accord des deux parties requis. Prix variables selon offre et demande ; compétence de commerce influençant les prix négociés. Échanges inter-factions possibles selon leurs relations.
- Une communauté peut définir des objectifs de production et niveaux de stocks souhaités, produire des excédents pour commercer, acheter plutôt que produire et vendre ses surplus. Elle peut rémunérer ses habitants et les personnages extérieurs ; un habitant peut travailler gratuitement pour sa communauté. Dette et impôts reportés après la V1.
- Restent ouverts : modalités détaillées des permissions des coffres, qualification du vol, stockage de chantier et d'équipement, mécanisme de création et circulation monétaire, prix et négociation, paiement des tâches, priorisation économique et logistique. Ne pas introduire de propriété individuelle sur les ressources pour résoudre ces questions.

## Inventaires, coffres et réservations — décisions validées
- Chaque personnage possède un seul inventaire, limité par le poids total, sans limite de nombre d'emplacements. La capacité de transport varie selon le personnage ; les objets équipés comptent dans le poids transporté. Aucun dépassement volontaire de la capacité maximale. À sa mort, son inventaire devient récupérable ; modalités de récupération à préciser.
- Les objets identiques peuvent être empilés, uniquement si leur qualité et leur intégrité sont identiques (inclure intégrité actuelle et maximale dans la compatibilité des piles). Aucun propriétaire individuel sur les objets transportables.
- Coffres de différentes tailles, capacité maximale en poids ; propriétaire facultatif, personnage ou communauté. Installation extérieure autorisée pour les coffres (distincts des équipements de production, obligatoirement intérieurs). Coffres verrouillables ; droits d'accès définis par le propriétaire. Par défaut, tous les habitants peuvent accéder aux coffres communautaires. Un coffre placé bloque les déplacements ; il ne peut être déplacé tant qu'il contient des objets. Sa destruction dépose son contenu au sol.
- Le stock d'une communauté est calculé à partir du contenu de ses coffres communautaires, qu'elle connaît. Les coffres personnels et inventaires des habitants sont exclus. Prélèvement nécessitant un accès physique au coffre. Un coffre peut être réservé à certaines catégories de ressources.
- La communauté peut réserver des quantités de ressources pour une tâche sans déplacement physique immédiat. La réservation n'empêche pas le vol : gérer la disponibilité réelle et invalider ou replanifier si le stock devient insuffisant. Distinguer stock physique, stock réservé et stock disponible ; éviter les doubles réservations.
- Restent ouverts : poids et capacités chiffrés, accès physique et verrouillage, récupération des inventaires des morts, règles de fusion/scission des piles, mécanisme de réservation concurrente, annulation et libération des réservations, ordre de sélection des coffres et conséquences du vol. Ne pas introduire d'inventaire communautaire fictif.
