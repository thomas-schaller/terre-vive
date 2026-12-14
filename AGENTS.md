# Consignes pour les agents

Lire README.md, docs/conception/vision.md et les documents concernés avant toute modification.
Documentation en français ; identifiants de code en anglais (convention proposée).
Ne pas transformer une proposition en décision validée sans accord du propriétaire.
Préserver l'autonomie du monde : mêmes règles métier pour joueur et PNJ, effets observables mais non garantis.
Respecter l'architecture hexagonale validée : ports et adaptateurs, dépendances vers le cœur, pas de dépendance aux scènes Godot dans le domaine. Vue du dessus, grille 3D avec génération verticale à la demande. Solo initial, prévoir l'extension multijoueur sans l'implémenter prématurément. Aucune progression hors session. Aucun choix d'IA (FSM, Utility AI, BT, HTN, GOAP) n'est encore validé.
Privilégier des modifications petites, testables et documentées. Ne pas ajouter de dépendance sans justification.
Documenter les décisions structurantes dans docs/adr/. Indiquer les tests exécutés et les limites.
Ne pas créer de prototype ni choisir de langage sans validation du périmètre.

Respecter les contraintes spatiales validées : cellule de taille d'un personnage, déplacement discret, une seule entité par case, aucun relief en V1 ; génération probabiliste selon voisins visibles et altitude/profondeur. Déplacement temps réel dans quatre directions cardinales (sans diagonale) avec animation fluide ; objets au sol non bloquants ; voisins visibles = déjà générés, indépendamment du joueur. Les PNJ peuvent déclencher la génération. Génération horizontale selon les huit cellules adjacentes du même niveau Z (voisinage de Moore), si déjà générées. Ne pas décider sans validation des coefficients, du voisinage vertical ou de la classification des autres éléments.

Respecter le rapport temporel validé : 1 minute réelle = 1 heure virtuelle pendant le jeu actif ; aucune accélération à la demande du joueur, aucun sommeil obligatoire pour son personnage. Cycle jour/nuit et sommeil nécessaire aux PNJ en V1 ; exception volontaire pour le joueur. Saisons, calendrier complet, années et vieillissement reportés. En solo, inventaire, carte et dialogues suspendent la simulation sans rattrapage. PNJ : sommeil moyen cible de 8 heures virtuelles, chronotype diurne/nocturne et jauge d'énergie dont la consommation augmente durant la période défavorable. Ne pas présumer des horaires, paramètres chiffrés de fatigue, pause multijoueur ou mécanisme de transmission entre personnages.

Cycle quotidien validé : lever à 7 h, coucher à 19 h. Ne pas introduire d'autres besoins des PNJ sans validation progressive ; transition lumineuse et paramètres de fatigue restent ouverts.

Jauges V1 limitées à santé, endurance et fatigue/énergie (sommeil des PNJ seulement), bornées 0–100. Le catalogue des autres besoins est une proposition, pas une exigence. Utiliser un modèle commun de communauté pour camp de brigands et village agricole, avec faction distincte ; préférences comportementales à valider ; guerres permanentes symétriques.

Chaque communauté active appartient obligatoirement à exactement une faction ; chaque personnage peut être sans faction ; une faction peut avoir plusieurs communautés et a un chef. Création, changement et destruction possibles ; perte de faction sans rattachement direct n'entraîne plus de création automatique. Ne pas décider sans validation de la succession, des transferts collectifs, du regroupement des survivants ou des conditions de destruction.

Chaque personnage peut être sans communauté et sans faction ; un habitant d'une communauté a obligatoirement une faction. Chaque communauté a un chef. Le chef de faction appartient à sa faction et dirige également une communauté. Une faction peut exister avec un seul personnage. Une communauté peut accueillir des personnages d'autres factions. Le joueur peut devenir chef d'une communauté et d'une faction. Les guerres permanentes sont symétriques.
Ne pas fixer les règles de succession, rattachement, accueil et création de communauté individuelle sans validation.

Une communauté active est sédentaire, possède au moins un personnage et normalement au moins un bâtiment opérationnel ; exception de survie après perte des bâtiments si un membre reste physiquement sur son territoire. Sa faction est celle de son chef, lequel est rattaché à cette communauté. Un personnage ne dirige qu'une seule communauté à la fois. Les personnages peuvent être rattachés à une communauté d'une autre faction. Une communauté sans habitant est abandonnée. Les caravanes sont les seuls groupes mobiles modélisés pour le moment et sont rattachées à une communauté ; tribus nomades et compagnies itinérantes hors périmètre.
Ne pas introduire de communautés mobiles ; distinguer un lieu abandonné d'une communauté active. Les modalités de succession restent ouvertes.

Un personnage peut être sans faction et sans communauté de rattachement. Chaque rattachement est au plus unique. La perte du dernier bâtiment ne détruit pas automatiquement la communauté : elle subsiste si un membre reste physiquement sur son territoire. En cas de disparition effective, ses habitants survivants perdent leur rattachement communautaire mais conservent leur faction tant qu'elle existe. La perte de faction n'impose plus la création automatique d'une nouvelle faction. Une communauté active conserve obligatoirement une faction, celle de son chef.
Ne pas supposer que la destruction d'une communauté détruit nécessairement toute sa faction ; appliquer les règles de succession et de dissolution ci-dessous.

## Cycle de vie et rattachements — décisions validées le 14 décembre 2026
Destruction d'une communauté : ses habitants survivants perdent uniquement leur rattachement communautaire ; ils conservent leur faction tant qu'elle existe. Une faction sans communauté est dissoute ; ses membres rattachés à une communauté active adoptent la faction de celle-ci et les autres deviennent indépendants. Un personnage sans faction ni communauté qui construit son premier bâtiment fonde simultanément une communauté et une faction. À la mort du chef de communauté, désigner un nouveau chef parmi ses habitants ; à la mort du chef de faction, désigner un successeur parmi les chefs de communauté de cette faction. Tout personnage peut changer directement de faction, mais ne peut pas renoncer volontairement à sa faction sans en rejoindre une autre. Seule la dissolution de sa faction peut lui faire perdre celle-ci sans remplacement. Un personnage sans communauté ne peut pas non plus quitter volontairement sa faction sans en rejoindre une autre. Seule sa dissolution peut le rendre indépendant. Quitter une communauté supprime uniquement le rattachement communautaire. Un personnage sans faction rejoignant une communauté adopte la faction de son chef. Une caravane dont la communauté est détruite est dissoute.
Le leadership est retenu pour la sélection des successeurs ; son échelle et les règles de départage, la gestion d'une communauté sans candidat admissible et le devenir des membres et biens d'une caravane dissoute restent à définir. La dissolution ne supprime pas les personnages ni leurs rattachements communautaires valides : les habitants adoptent la faction de leur communauté. Respecter les invariants de direction et traiter les transitions liées dans une même opération métier.

## Gouvernance et leadership — complément validé le 14 décembre 2026
Un habitant appartient obligatoirement à une faction : un personnage sans faction qui devient habitant adopte celle du chef. Un habitant peut conserver une faction différente de celle de sa communauté. Le nouveau chef d'une communauté est désigné parmi ses habitants ; une caractéristique de leadership des personnages sert à sélectionner les candidats à la succession, au niveau communautaire et de faction. Un chef peut démissionner volontairement et changer de faction (ce qui modifie la faction de sa communauté). Une communauté peut refuser l'admission d'un personnage. Destitution et contestation d'un changement de chef par départ de la communauté sont acceptées comme évolutions ultérieures.
À préciser : échelle du leadership, mode de classement et départage des ex æquo ; conséquences d'une démission ou d'un changement de faction du chef de faction ; traitement des transitions de direction liées aux changements de faction. Un habitant ne peut pas quitter volontairement sa faction sans en rejoindre une autre. La dissolution est le seul événement permettant la perte de faction sans remplacement pour un habitant ; la règle de résolution entre cette perte et l'interdiction d'un habitant sans faction reste à définir (nouvelle affiliation ou fin du rattachement communautaire). La disparition d'une faction ne détruit pas les personnages ni les autres communautés.

## Révision — perte de faction d'un habitant
Un habitant peut changer directement de faction. Il ne peut pas abandonner volontairement sa faction pour devenir sans faction en restant habitant ; seule la disparition de sa faction peut lui faire perdre son appartenance sans remplacement. Le devenir de son rattachement communautaire en cas de dissolution reste à préciser ; ne pas imposer automatiquement une expulsion ni une adhésion à la faction du chef sans validation. Un personnage sans communauté peut devenir indépendant volontairement.

## Appartenance politique — règle révisée et validée
Un personnage déjà affilié ne peut jamais quitter volontairement sa faction sans en rejoindre une autre, qu'il soit habitant ou non. Seule la dissolution de sa faction entraîne la perte de cette appartenance : s'il est rattaché à une communauté active, il adopte automatiquement la faction du chef de cette communauté ; sinon il devient indépendant. Un changement direct de faction ne supprime pas le rattachement communautaire. Un personnage indépendant qui rejoint une communauté adopte également la faction de son chef.
Appliquer la dissolution et les réaffiliations après résolution des changements de chef et de communauté liés ; ne pas créer de faction automatiquement pour les membres d'une faction dissoute. Les modalités de succession non encore validées restent ouvertes.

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
Bâtiments multicellulaires avec intérieurs accessibles ; murs bloquant déplacement et vision ; portes ouvrables, fermables et verrouillables, bloquantes lorsqu'elles sont fermées ; fenêtres laissant passer la vision mais non les personnages en V1. Formes irrégulières, pièces et entrées multiples, murs partagés, destruction partielle et toit facultatif autorisés. Agrandissement et modification reportés après la V1 ; changement de fonction précédemment accepté, modalités et périmètre à préciser. Étages et sous-sols après la V1. Détails et questions ouvertes : docs/conception/batiments.md ; modèle fonctionnel distinct des composants physiques proposé, propriété et intégrité précisées dans les décisions ultérieures.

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
- À définir : bâtiments/équipements nécessaires à la mouture, cuisson du pain, cuisson des briques, transformation du fer et confection ; élevage/chasse et obtention de viande, cuir et laine ; recettes, quantités, poids, qualité, capacités, outils, durées et usages de terre/pierre. Ne pas présumer que des bâtiments supplémentaires (moulin, boulangerie, four, élevage) sont validés.
