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
Pas de système général de caractéristiques intrinsèques (force, constitution, agilité, dextérité, intelligence, perception, volonté, charisme) dans les premières versions. Des caractéristiques pourront être introduites ultérieurement, mais elles seront fixes pour chaque personnage, sans progression. Les compétences et jauges précédemment validées restent distinctes. Les traits de personnalité permettent de différencier le comportement des personnages ; catalogue, échelle et évolution des traits restent à valider. Le leadership déjà validé pour les successions reste à préserver ; son reclassement éventuel comme trait de personnalité en V1 est une proposition, non une décision. Ne pas introduire de nouveau système de caractéristiques pour le seul leadership sans validation.
