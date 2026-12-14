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
- V1 : plans prédéfinis uniquement. Construction libre, approche hybride, modifications et agrandissements de bâtiments existants reportés. La possibilité de remplacer un composant par un matériau différent (question 40) n'est pas validée ; report proposé. Modification des plans et reprise d'un chantier abandonné restent à confirmer.
- Chaque composant et chaque objet a une intégrité actuelle et une intégrité maximale ; zéro entraîne la destruction. La robustesse est représentée par l'intégrité maximale, sans coefficient de résistance distinct. Les maxima dépendent notamment du matériau ; 100 pour une palissade en bois et 1000 pour un mur en pierre sont des exemples, non un barème. Les jauges de besoins des personnages restent bornées de 0 à 100.
- Mur ou porte détruit : passage possible, sous réserve des autres obstacles. Réparation individuelle nécessitant des matériaux. Pas de dégradation temporelle des composants sauf abandon. Démantèlement volontaire avec récupération partielle des matériaux ; destruction produisant des débris.
- Un bâtiment endommagé ne fonctionne plus. Un bâtiment inutilisable ne compte plus comme bâtiment de la communauté. Une seule fonction par bâtiment en V1.
- Le matériau détermine les ressources nécessaires, influence le coût et la durée de construction ainsi que l'intégrité maximale.
- À préciser : intégrité globale éventuelle (non validée), seuil exact d'état endommagé, critères de complétude, impact de la qualité sur l'intégrité, durée et quantité des réparations, gestion des débris, reprise des chantiers abandonnés et conséquence de la perte du dernier bâtiment opérationnel sur la communauté (immédiate ou autre politique à valider). Ne pas confondre utilisation physique d'un composant et fonctionnement du bâtiment.
