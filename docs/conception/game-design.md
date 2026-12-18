# Game design

## Exigences
Explorer, combattre, faire évoluer son personnage et interagir avec un monde autonome et transformable.

## Décisions validées
Vue du dessus ; solo initial, évolution future vers le multijoueur.

Déplacement case par case, une seule entité par case, cellule de taille équivalente à un personnage. Pas de relief en première version.

Déplacement en temps réel dans quatre directions cardinales (sans diagonale) avec interpolation graphique fluide entre cellules. Les objets au sol ne bloquent pas l'occupation d'une cellule par une entité bloquante.

Une minute réelle correspond à une heure virtuelle. Pas d'accélération du temps à la demande du joueur ni de besoin de sommeil obligatoire pour son personnage. Le repos facultatif reste à définir. Les PNJ ont besoin de dormir, contrairement au joueur : asymétrie voulue. Le cycle jour/nuit influence les populations présentes et leurs comportements. Saisons, calendrier complet, années et vieillissement sont des évolutions ultérieures ; la transmission lors du changement de personnage joueur reste à concevoir.

En solo, ouvrir l'inventaire, consulter la carte ou engager un dialogue suspend la simulation du monde. Les PNJ dorment en moyenne 8 heures virtuelles, avec horaires variables selon leur chronotype diurne ou nocturne et leur jauge d'énergie. Le joueur reste exempt de besoin de sommeil.

Lever du soleil à 7 h et coucher à 19 h. Les autres besoins des PNJ seront étudiés progressivement.

Jauges 0–100 : santé et endurance pour joueur et PNJ ; fatigue liée au sommeil uniquement pour PNJ. Aucun autre besoin retenu pour la V1.

## Propositions
Réservation de destination pour éviter les conflits simultanés ; modalités à valider.
Boucle : observer une situation, choisir un objectif, agir, percevoir les conséquences, revenir constater l'évolution.
Retours immédiats (témoins, récompenses), intermédiaires (trafic, stocks) et longs (constructions, démographie).
Les actions modifient des conditions, pas nécessairement un résultat prédéterminé.
Exemple : éliminer des brigands améliore la sécurité ; le commerce peut reprendre, puis attirer des habitants si les ressources le permettent. Une mauvaise récolte peut contrarier cette trajectoire.
Prévoir des rumeurs, des dialogues, des changements visuels et des services nouveaux pour communiquer les conséquences.

## À valider
Contrôles, paramètres de caméra, combat, difficulté, rythme, liberté de construction et place du scénario.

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

## Combat déterministe — décisions validées
Combat temps réel sans transition, attaques manuelles du joueur, règles communes PNJ/joueur, préparation-impact-récupération, coût d'endurance, interruption possible, pas de déplacement pendant l'attaque. Déplacement cardinal, attaque dans huit directions, zones et cibles multiples selon arme, dégâts aux objets/bâtiments et alliés possibles. Résolution déterministe par position et interception, aucun coup critique pour le moment. Santé 0–100, mort à zéro, mort définitive des PNJ et mort des animaux. Pas de régénération naturelle de santé : récupération par bandages ou alimentation ; médecine améliore les soins. Armures réduisent les dégâts et perdent de l'intégrité en protégeant ; arme perd de l'intégrité lorsqu'elle frappe quelque chose, pas lors d'un coup dans le vide. Endurance se régénère automatiquement, pas pendant une attaque ; endurance insuffisante interdit l'attaque, marche possible à zéro ; compétences réduisent le coût, armes lourdes coûtent davantage. Défense par déplacement hors zone, blocage au bouclier, parade lorsque l'arme attaquante touche celle du défenseur. Pas d'esquive spéciale requise pour le moment. Coûts d'endurance proposés et acceptés pour course, attaque, blocage, parade, extraction et construction ; marche normale sans coût de base, effet de charge déjà validé. Restent à définir : géométrie et temporalité des collisions d'armes, géométrie directionnelle du bouclier, conditions d'échec du blocage, interruptions, coûts et durées chiffrés, soins alimentaires et bandages, mort du joueur, paramètres des projectiles. Ne pas introduire de hasard dans la résolution des touches ni de régénération passive de santé.

## Défense, projectiles et soins — complément validé
Le joueur active manuellement son bouclier ; protection directionnelle, blocage réussi annule les dégâts à la santé et use le bouclier. Bouclier levé : aucun déplacement ni attaque ; abaisser le bouclier avant de marcher ou attaquer. Parade sans commande dédiée : collision des armes neutralise les attaques concernées, interrompt l'attaque parée et use les deux armes. Projectiles physiques, interceptables par murs et boucliers, susceptibles de toucher les alliés ; armes à distance nécessitent des munitions physiques. Manger et appliquer un bandage prennent du temps ; recevoir un coup interrompt les soins. Combat à mains nues possible ; armures à protection passive. Restent ouverts : rotation sur place avec bouclier levé, durée des transitions, endurance insuffisante lors d'un blocage, rupture du bouclier, géométrie des collisions, valeurs chiffrées et mort du joueur.

## Équipements — décisions validées
Six emplacements : tête, torse, jambes, pieds, main principale, main secondaire. Armes à une ou deux mains ; une arme à deux mains mobilise les deux mains et interdit le bouclier. Interdiction de manier deux armes simultanément, même à une main. Outil équipable en main. Changer d'équipement prend du temps et reste possible pendant le combat. Arme inutilisable à zéro d'intégrité, pleinement fonctionnelle au-dessus de zéro ; équipements réparables, qualité influençant les performances, aucun niveau minimal de compétence requis. Poids des équipements inclus dans la charge ; armures lourdes pouvant ralentir et augmenter la consommation d'endurance. Équipements visibles sur le personnage ; mêmes règles pour joueur et PNJ. Catalogue initial proposé et accepté : dague, épée, hache, masse, lance, arc, mains nues ; propriétés : dégâts, portée, zone d'attaque, préparation, récupération, coût d'endurance, intégrité actuelle/maximale, poids, nombre de mains, qualité. Les valeurs, effets des types de dégâts, combinaisons arme/outil et modalités exactes de changement restent à préciser. Magie et enchantements non prioritaires.

## Intrigues et quêtes émergentes — 18 règles validées
Les intrigues peuvent naître des événements de simulation, exister et évoluer sans intervention du joueur, coexister, générer plusieurs quêtes, concerner plusieurs communautés, se rejoindre, se terminer sans joueur et être résolues par des PNJ. Une quête peut devenir obsolète à la suite d'un événement, être refusée ou abandonnée, et avoir plusieurs solutions. Une intrigue peut rester inconnue du joueur ; celui-ci peut y intervenir sans accepter de quête et ses actions peuvent engendrer de nouvelles intrigues. Une intrigue peut être personnelle à un personnage ; un personnage hostile peut proposer une quête ; plusieurs dénouements sont possibles. Distinguer événement (fait), intrigue (situation évolutive) et quête (objectif proposé). Les transitions exactes, conditions de résolution, mécanismes de personnalisation et stratégie technique de génération restent à définir. Prioriser un prototype narratif simple au service de l'Action-RPG.

## Modèles narratifs et connaissance — décisions validées
Les intrigues possèdent un cycle de vie (créée, active, en sommeil, résolue, abandonnée) et un historique des intrigues terminées. Elles sont générées à partir de modèles réutilisables, avec participants et lieux réels du monde, événements, objectifs, quêtes et dénouements. Mort d'un participant ou destruction d'un lieu peuvent modifier l'intrigue ; participants ajoutables et retirables, objectifs évolutifs. Le joueur ne connaît pas automatiquement les intrigues, découvre les informations par interaction et son journal ne contient que les informations connues. Intrigues du monde ou personnelles ; une intrigue terminée peut en engendrer une autre ; une intrigue peut se terminer sans quête proposée. Prototype sans LLM. Catalogue de modèles retenu comme base de conception : disparition, enlèvement, vol, vengeance, conflit territorial, pénurie, menace, rivalité, succession, exploration, protection, reconstruction, fondation, trahison, sauvetage. Ce catalogue ne constitue pas un engagement à tout implémenter dans le prototype. Les transitions exactes, déclencheurs, mécanismes de connaissance et sélection des modèles restent à préciser.
