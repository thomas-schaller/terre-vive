# Environnement transformable

## Exigences
Couper les arbres peut transformer une forêt en prairie ; abandonner un champ permet le retour de la végétation. Creuser ou former un relief peut donner accès à un autre niveau.

## Décisions validées
Grille logique (x,y,z), vue du dessus en 2D ; génération des couches supérieures et inférieures uniquement à la demande.

Cellule de taille équivalente à un personnage ; une seule entité par case et déplacement discret. Première version sans relief. Génération probabiliste conditionnée par les cases adjacentes visibles et la hauteur/profondeur.

Le déplacement est en temps réel dans quatre directions cardinales (sans diagonale) avec animation fluide. Les objets au sol ne comptent pas dans l'occupation exclusive des entités bloquantes. Une case adjacente visible est une case déjà générée, indépendamment du champ de vision ; joueur et PNJ peuvent déclencher la génération.

La génération horizontale utilise le voisinage de Moore : les huit cellules adjacentes du même niveau Z, diagonales comprises, lorsqu'elles sont déjà générées.

## Propositions
Pour chaque type de terrain, combiner un poids de base selon Z avec des coefficients de voisinage, puis normaliser et tirer. Interdire les incompatibilités strictes ; prévoir un traitement si tous les poids sont nuls. La caméra ne constitue pas la source de vérité. Les probabilités, la pondération des voisins et le voisinage vertical, les règles de frontière et l'ordre de génération restent à valider. Une graine seule ne garantit pas l'indépendance de l'ordre si les voisins déjà générés influencent les tirages ; conserver les cellules générées et tester la reproductibilité. Terrain et occupation distincts ; objets au sol non bloquants ; classification des arbres et structures à préciser.
Stockage creux par chunks horizontaux indexés (x,y,z), génération locale plutôt que couche entière, taille à mesurer. Distinguer non généré, solide, vide, praticable et déchargé ; une absence de chunk ne signifie pas nécessairement du vide. Séparer génération, chargement, rendu et simulation ; sauvegarder les modifications et connexions verticales. Cellule : sol, fertilité, humidité, végétation, densité, matière solide, structure et propriétaire éventuel.
Les biomes résultent des états du terrain. Transitions : forêt → terrain déboisé → prairie ; champ abandonné → friche → prairie/forêt selon conditions.
La croissance dépend du temps et du voisinage. La construction modifie les structures ; la dégradation temporelle des composants est limitée aux éléments abandonnés.
Les changements de relief nécessitent des connexions de navigation explicites et une validation des passages.
## À valider
Dimensions physiques et graphiques exactes, déclencheurs de génération, sémantique du terrain non généré, limites verticales, contraintes physiques, eau, saisons, rythme de régénération et limites de transformation.

Le voisinage de déplacement (4 directions) est distinct du voisinage de génération horizontale (8 cellules).

## Territoire des communautés — décisions validées
- Le territoire est défini cellule par cellule.
- Une cellule appartient au plus à une communauté ; elle peut être sans propriétaire.
- Le territoire d'une communauté est continu. La continuité orthogonale est validée en V1 ; les niveaux verticaux restent à préciser.
- Le territoire peut comprendre des cellules sans bâtiment.
- Une communauté ne peut pas construire hors de son territoire : acquisition préalable des cellules nécessaire pour une extension. La fondation d'une nouvelle communauté doit établir son territoire initial en cohérence avec la construction du premier bâtiment ; ordre précis à définir.
- L'exploitation de ressources hors du territoire est autorisée.
- Une communauté peut céder ou perdre des cellules.
- Les territoires de communautés d'une même faction ou de factions ennemies peuvent être adjacents.
- Le territoire appartient à la communauté et non à sa faction. Un changement de faction ne modifie donc pas en lui-même le territoire.
- Aucune limite maximale arbitraire de taille du territoire.

À définir : modalités de perte involontaire, traitement d'une division du territoire, transfert des bâtiments, passage sur un territoire tiers et motivations de l'expansion. Les règles d'acquisition, de cession et d'exploitation sont précisées ci-dessous.

## Acquisition, cession et exploitation du territoire — décisions validées
- Continuité orthogonale (quatre voisins horizontaux en V1), distincte du voisinage de génération de Moore.
- Acquisition d'une cellule libre uniquement si elle est adjacente orthogonalement au territoire existant ; acquisition gratuite et instantanée, après génération de la cellule. La fondation initiale constitue un cas particulier à définir.
- Pas d'acquisition unilatérale d'une cellule appartenant à une autre communauté. Cession volontaire autorisée, à condition de préserver la continuité du territoire ; les modalités de conquête/perte involontaire restent à définir et ne constituent pas une autorisation d'acquisition directe.
- Exploitation libre des ressources des cellules sans propriétaire et de celles des communautés de même faction. Exploitation sans autorisation sur le territoire d'une autre faction : action hostile.
- Les enclaves de cellules sans propriétaire sont autorisées.
- Abandon ou destruction d'une communauté : libération de son territoire.
- Une cellule non praticable, notamment une étendue d'eau, peut être acquise.
- Les motivations et critères de choix des acquisitions, les conséquences diplomatiques d'une exploitation hostile, les modalités de transfert des bâtiments et la résolution d'une rupture involontaire de continuité restent à définir. Aucun coût ou délai d'acquisition des cellules libres à introduire.

## Structure physique des bâtiments — validée
Bâtiments multicellulaires avec intérieurs accessibles ; murs bloquant déplacement et vision ; portes ouvrables, fermables et verrouillables, bloquantes lorsqu'elles sont fermées ; fenêtres laissant passer la vision mais non les personnages en V1. Formes irrégulières, pièces et entrées multiples, murs partagés, destruction partielle et toit facultatif autorisés. Agrandissement et modification reportés après la V1 ; changement de fonction précédemment accepté, modalités et périmètre à préciser. Étages et sous-sols après la V1. Détails et questions ouvertes : batiments.md ; modèle fonctionnel distinct des composants physiques proposé, propriété et intégrité précisées dans les décisions ultérieures.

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
- Stockage physique ; pas de stock communautaire abstrait indépendant des ressources réellement présentes. Stock agrégé calculable à partir des lieux de stockage ; périmètre des stocks privés/publics à préciser.
- À définir : affectation précise des équipements aux bâtiments, modalités d'élevage/chasse et de collecte des ressources animales, recettes, quantités, poids, qualité, capacités, outils, durées et usages de terre/pierre. Ne pas présumer que des bâtiments supplémentaires (moulin, boulangerie, four, élevage) sont validés.

## Fabrication, extraction, agriculture et animaux — décisions validées
- Espèces retenues : mouton (viande, cuir, laine ; élevage), cerf (viande, cuir ; chasse), loup (menace pour les personnages et potentiellement les animaux ; comportement précis et produits éventuels à définir). Vache et sanglier non retenus pour le moment. Chasse, élevage et reproduction animale en V1.
- Équipements de fabrication validés : scie (bois vers planches), four (argile vers briques ou farine vers pain), fourneau (fer vers lingots), enclume (lingots vers outils, armes, armures), meule (blé vers farine), établi (planches vers mobilier), établi de couture (laine/cuir vers vêtements et bandages). Les équipements de production doivent obligatoirement être installés à l'intérieur d'un bâtiment ; installation extérieure interdite. Scierie, forge et atelier sont les bâtiments associés ; moulin et boulangerie avaient été proposés comme alternatives à l'atelier, leur éventuelle introduction comme nouveaux types de bâtiment reste à préciser.
- Fabrication sans bâtiment possible uniquement pour les recettes ne nécessitant pas d'équipement de fabrication installé. Une recette définit ses intrants et sa durée ; la compétence influence vitesse et qualité ; la qualité des intrants influence celle du produit. Fabrication interruptible avec conservation de la progression.
- Les outils perdent de l'intégrité lors de leur utilisation et peuvent être réparés. Abattage des arbres et extraction de pierre nécessitent un outil ; récolte du blé et extraction de terre/argile possibles sans outil, mais plus lentes. Outils précis et règles d'extraction du fer à définir.
- Arbres à régénération naturelle ; gisements de pierre, fer et argile non renouvelables. Les cultures prennent du temps à pousser ; le blé récolté peut servir de semence.
- Les recettes exactes, durées, capacités, qualité, mécanismes de reproduction, domestication, alimentation animale, comportement du loup, conditions de croissance et de régénération restent à définir. Aucun nouveau besoin individuel de faim n'est introduit par cette décision.
