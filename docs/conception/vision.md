# Vision de Terre Vive

## Exigences exprimées
- Action-aventure avec progression de type RPG, univers médiéval fantastique, 2D ; initialement Godot, remplacé par MonoGame selon l'ADR-0008 validé le 2 janvier 2027.
- Le monde évolue même sans intervention du joueur : communautés, conflits, migrations et paysage.
- Les actions du joueur ont des répercussions suffisamment visibles avec le temps, sans que tout tourne autour de lui.
- Les communautés peuvent prospérer, décliner, disparaître ou se transformer ; les brigands peuvent eux-mêmes constituer une communauté.
- D'autres héros peuvent intervenir indépendamment du joueur.
- Le terrain est transformable : coupe d'arbres, abandon de champs, creusement, accès à des niveaux supérieurs ou inférieurs.

## Décisions validées le 13 décembre 2026
- Architecture hexagonale, vue du dessus en 2D.
- Grille logique 3D : niveaux supérieurs et inférieurs générés uniquement à la demande.
- Solo initial, évolution future vers le multijoueur.
- Aucune évolution du monde lorsque le jeu est fermé.

- Cellule de taille équivalente à un personnage ; déplacement de case en case et une seule entité par case pour la première version.
- Pas de relief en première version ; conserver la grille 3D lazy.
- Génération probabiliste selon les cases adjacentes visibles et la hauteur/profondeur.

- Déplacement en temps réel dans quatre directions cardinales (sans diagonale), de case en case, avec animation fluide.
- Les objets au sol ne bloquent pas l'occupation ; les entités bloquantes restent exclusives.
- Une case adjacente visible signifie une case déjà générée, indépendamment du champ de vision du joueur.

- Génération horizontale : huit cellules voisines du même niveau, diagonales comprises.

- Rapport temporel fixe en jeu : 1 minute réelle = 1 heure virtuelle, sans accélération à la demande du joueur.
- Aucun besoin de sommeil obligatoire pour le personnage joueur.

- Cycle jour/nuit en V1 ; les PNJ ont besoin de sommeil, contrairement au joueur. Les populations présentes et comportements varient selon le moment de la journée.
- Saisons, calendrier complet, années et vieillissement reportés. La succession du personnage joueur et les mécanismes de transmission seront à concevoir avec le vieillissement.

- En solo, inventaire, carte et dialogues suspendent la simulation.
- PNJ : sommeil moyen cible de 8 heures virtuelles, chronotype diurne/nocturne, horaires variables et jauge d'énergie sensible au cycle jour/nuit.

- Lever du soleil à 7 h, coucher à 19 h ; autres besoins des PNJ étudiés progressivement.

- Jauges bornées de 0 à 100 ; V1 limitée à santé, fatigue/sommeil (PNJ uniquement) et endurance.
- Camp de brigands et village agricole partagent le même modèle de communauté ; la faction les distingue, sans classe métier spécifique.

## Décisions validées le 14 décembre 2026
- Chaque communauté active appartient à exactement une faction ; une faction peut regrouper plusieurs communautés.
- Changement, création et destruction de factions possibles ; aucune création automatique lors de la perte d'appartenance.
- Chaque faction a un chef.

- Chaque personnage peut être sans communauté et sans faction ; un habitant d'une communauté a obligatoirement une faction. Chaque communauté a un chef. Le chef de faction appartient à sa faction et dirige également une communauté. Une faction peut exister avec un seul personnage. Une communauté peut accueillir des personnages d'autres factions. Le joueur peut devenir chef d'une communauté et d'une faction. Les guerres permanentes sont symétriques.

- Une communauté active est sédentaire, possède au moins un personnage et normalement au moins un bâtiment opérationnel ; exception de survie après perte des bâtiments si un membre reste physiquement sur son territoire. Sa faction est celle de son chef, lequel est rattaché à cette communauté. Un personnage ne dirige qu'une seule communauté à la fois. Les personnages peuvent être rattachés à une communauté d'une autre faction. Une communauté sans habitant est abandonnée. Les caravanes sont les seuls groupes mobiles modélisés pour le moment et sont rattachées à une communauté ; tribus nomades et compagnies itinérantes hors périmètre.

- Un personnage peut être sans faction et sans communauté de rattachement. Chaque rattachement est au plus unique. La perte du dernier bâtiment ne détruit pas automatiquement la communauté : elle subsiste si un membre reste physiquement sur son territoire. En cas de disparition effective, ses habitants survivants perdent leur rattachement communautaire mais conservent leur faction tant qu'elle existe. La perte de faction n'impose plus la création automatique d'une nouvelle faction. Une communauté active conserve obligatoirement une faction, celle de son chef.

## Propositions
Les factions pourraient avoir des comportements favoris ; modalités des guerres permanentes et autres relations à préciser.
Gameplay émergent, causalité, persistance, liberté d'implication et absence de résultat garanti.
Devise de travail : « Un monde dont vous êtes acteur, mais pas le maître. »

## Questions ouvertes
Étendue du monde, rythmes des systèmes et pause multijoueur, modalités du futur multijoueur, place d'une intrigue principale.

## Cycle de vie et rattachements — décisions validées le 14 décembre 2026
Destruction d'une communauté : ses habitants survivants perdent uniquement leur rattachement communautaire ; ils conservent leur faction tant qu'elle existe. Une faction sans communauté est dissoute ; ses membres rattachés à une communauté active adoptent la faction de celle-ci et les autres deviennent indépendants. Un personnage sans faction ni communauté qui construit son premier bâtiment fonde simultanément une communauté et une faction. À la mort du chef de communauté, désigner un nouveau chef parmi ses habitants ; à la mort du chef de faction, désigner un successeur parmi les chefs de communauté de cette faction. Tout personnage peut changer directement de faction, mais ne peut pas renoncer volontairement à sa faction sans en rejoindre une autre. Seule la dissolution de sa faction peut lui faire perdre celle-ci sans remplacement. Un personnage sans communauté ne peut pas non plus quitter volontairement sa faction sans en rejoindre une autre. Seule sa dissolution peut le rendre indépendant. Quitter une communauté supprime uniquement le rattachement communautaire. Un personnage sans faction rejoignant une communauté adopte la faction de son chef. Une caravane dont la communauté est détruite est dissoute.
Le leadership est retenu pour la sélection des successeurs ; les règles de départage, la gestion d'une communauté sans candidat admissible et le devenir des membres et biens d'une caravane dissoute restent à définir. La dissolution ne supprime pas les personnages ni leurs rattachements communautaires valides : les habitants adoptent la faction de leur communauté. Respecter les invariants de direction et traiter les transitions liées dans une même opération métier.

## Gouvernance et leadership — complément validé le 14 décembre 2026
Un habitant appartient obligatoirement à une faction : un personnage sans faction qui devient habitant adopte celle du chef. Un habitant peut conserver une faction différente de celle de sa communauté. Le nouveau chef d'une communauté est désigné parmi ses habitants ; une compétence de leadership des personnages sert à sélectionner les candidats à la succession, au niveau communautaire et de faction. Un chef peut démissionner volontairement et changer de faction (ce qui modifie la faction de sa communauté). Une communauté peut refuser l'admission d'un personnage. Destitution et contestation d'un changement de chef par départ de la communauté sont acceptées comme évolutions ultérieures.
À préciser : mode de classement et départage des ex æquo ; conséquences d'une démission ou d'un changement de faction du chef de faction ; traitement des transitions de direction liées aux changements de faction. Un habitant ne peut pas quitter volontairement sa faction sans en rejoindre une autre. La dissolution est le seul événement permettant la perte de faction sans remplacement pour un habitant ; un habitant adopte automatiquement la faction de sa communauté si sa faction disparaît. La disparition d'une faction ne détruit pas les personnages ni les autres communautés.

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
Bâtiments multicellulaires avec intérieurs accessibles ; murs bloquant déplacement et vision ; portes ouvrables, fermables et verrouillables, bloquantes lorsqu'elles sont fermées ; fenêtres laissant passer la vision mais non les personnages en V1. Formes irrégulières, pièces et entrées multiples, murs partagés, destruction partielle et toit facultatif autorisés. Agrandissement et modification reportés après la V1 ; changement de fonction précédemment accepté, modalités et périmètre à préciser. Étages et sous-sols après la V1. Détails et questions ouvertes : batiments.md ; modèle fonctionnel distinct des composants physiques proposé, propriété et intégrité précisées dans les décisions ultérieures.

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

## Orientation Action-RPG et périmètre des personnages — décisions validées
Terre Vive est prioritairement un Action-RPG 2D en vue de dessus dans un monde autonome, et non un jeu de gestion. La simulation sert l'expérience de jeu ; limiter sa profondeur dans les premières versions et privilégier une tranche jouable. Les règles de simulation déjà validées constituent un cadre de conception, pas une obligation de tout implémenter dès le premier prototype. Le détail du phasage reste à valider.
Pas de système général de caractéristiques intrinsèques (force, constitution, agilité, dextérité, intelligence, perception, volonté, charisme) dans les premières versions. Des caractéristiques pourront être introduites ultérieurement, mais elles seront fixes pour chaque personnage, sans progression. Les compétences et jauges précédemment validées restent distinctes. Les traits de personnalité binaires différencient les PNJ ; le joueur n'en possède pas. Catalogue et évolution à préciser. Le leadership est une compétence, non un trait ni une caractéristique.

## Échelle de jeu, traits et finalité de la simulation — décisions validées
- Pour le moment, une seule échelle jouable : celle de l'individu, en 2D vue de dessus. Le personnage parcourt physiquement le monde continu ; pas de déplacement abstrait ou automatique sur une carte du monde dans le prototype. La carte sert à localiser le joueur et s'orienter, non à déplacer son personnage. La génération locale à la demande reste déclenchable par joueur et PNJ conformément aux décisions antérieures. Le chargement/rendu local ne signifie pas effacement du monde ni persistance limitée aux constructions du joueur.
- La simulation sert trois finalités : évolution organique du monde où évolue le joueur ; quêtes reliées par un fil rouge ; aventures personnalisées. Prioriser les effets perceptibles et le gameplay d'action plutôt que la simulation exhaustive ou la gestion obligatoire.
- Boucle de gameplay validée : explorer → rencontrer → combattre ou interagir → récupérer → s'équiper → progresser → explorer. Le monde évolue parallèlement ; le joueur peut intervenir sans devoir administrer une communauté.
- Traits de personnalité binaires : présents ou absents, uniquement pour les PNJ ; le joueur n'en possède pas. Pas de jauge de trait. Catalogue exact, effets, attribution et évolution éventuelle restent à préciser.
- La persuasion remplace le leadership et constitue une compétence (0–100, progression par pratique, joueur et PNJ), non une caractéristique ou un trait. Elle conserve le rôle précédemment validé dans les successions. Modalités précises des interactions sociales à définir.
- Restent ouverts : taille du monde, densité des points d'intérêt, vitesse, distance et durée des trajets, zoom, découverte/cartographie, stratégie de simulation hors écran, mécanismes de fil rouge et personnalisation, phasage exact des prototypes. Ne pas imposer de voyage rapide, carte stratégique interactive ou simulation globale détaillée sans validation.

## Priorités de conception — complément validé
Ordre des prochains sujets : combat, équipement et progression, intrigues et quêtes émergentes. Persuasion est le nom retenu de la seizième compétence, anciennement leadership ; conserver son rôle de sélection des chefs. Prioriser le gameplay Action-RPG et les trois finalités de la simulation. Les mécanismes de combat, les paramètres de déplacement, les niveaux de simulation et les algorithmes narratifs ne sont pas encore arrêtés.
