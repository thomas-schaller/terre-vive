# Architecture technique

## Contraintes exprimées
Godot, 2D, monde autonome et transformable.

## Architecture hexagonale (validée)
Domaine et cas d'utilisation indépendants des adaptateurs Godot, persistance et futur réseau. Ports entrants pour commandes/requêtes, ports sortants pour besoins techniques ; dépendances vers le cœur. Solo avec adaptateurs locaux ; serveur autoritaire envisagé pour le multijoueur, non décidé. Ne pas implémenter le réseau prématurément.

## Contraintes spatiales validées
Cellule de taille équivalente à un personnage, déplacement de case en case, une seule entité par case. Première version sans relief, grille 3D conservée. Génération probabiliste selon les cases adjacentes visibles et hauteur/profondeur.

Déplacement en temps réel dans quatre directions cardinales (sans diagonale), interpolation graphique fluide, objets au sol non bloquants. Les voisins visibles sont les cellules déjà générées, indépendamment du joueur ; les PNJ peuvent aussi déclencher la génération.

Génération horizontale : voisinage de Moore (8 cellules du même Z), distinct des quatre directions de déplacement. Seules les cellules déjà générées contribuent au contexte.

## Contraintes temporelles validées
Facteur temporel 60 pendant le jeu actif : 1 seconde réelle = 1 minute virtuelle. Aucune accélération à la demande du joueur, aucune progression hors session, aucun besoin de sommeil obligatoire pour le joueur. Cycle jour/nuit et besoin de sommeil des PNJ en V1, contrairement au joueur. Calendrier complet, saisons, années et vieillissement reportés. En solo, inventaire, carte et dialogues suspendent l'ensemble de la simulation et son horloge sans rattrapage. Les PNJ ont un chronotype diurne/nocturne et une jauge d'énergie dépendant du cycle jour/nuit ; sommeil moyen cible de 8 heures virtuelles. Lever à 7 h et coucher à 19 h validés. Paramètres de fatigue, horaires individuels de sommeil, transition lumineuse, cadence et politique de pause multijoueur à définir. Tester l'absence de progression pendant la pause et la cohérence du sommeil sur plusieurs cycles.

## Contraintes métier validées
Jauges bornées 0–100 ; V1 : santé, endurance, fatigue liée au sommeil (PNJ uniquement). Un modèle de communauté commun aux camps de brigands et villages agricoles, distingués par leur faction. Les comportements favoris restent des propositions ; les guerres permanentes sont symétriques.

Chaque personnage et communauté a exactement une faction existante ; une faction peut posséder plusieurs communautés et a un chef. Création, changement et destruction autorisés ; perte d'appartenance sans rattachement direct entraîne la création d'une faction. Préserver ces invariants lors des opérations métier. Succession, transferts collectifs et modalités de création/destruction restent à définir.

Chaque personnage appartient obligatoirement à une communauté et à une faction. Chaque communauté a un chef. Le chef de faction appartient à sa faction et dirige également une communauté. Une faction peut exister avec un seul personnage. Une communauté peut accueillir des personnages d'autres factions. Le joueur peut devenir chef d'une communauté et d'une faction. Les guerres permanentes sont symétriques.
Invariant : le chef de faction doit être membre de sa faction et être chef d'une communauté ; une faction active ne peut donc pas être sans communauté dirigée. Distinguer références de faction, communauté de rattachement et position. Vérifier les invariants lors des créations, changements, destructions et successions. L'appartenance politique du chef de communauté, la concordance des factions de la communauté dirigée et du chef de faction, et les transitions restent à préciser.

## Modalités proposées (non validées)
Validation atomique des déplacements et éventuelles réservations de destination ; modalités de synchronisation entre interpolation et position logique. Politique de génération paramétrable derrière un port, avec graine et contexte de voisinage. Tester occupation exclusive, absence de relief en V1, persistance du terrain et distributions conditionnelles.
Modèle de domaine indépendant des scènes ; application pour commandes et orchestration ; infrastructure pour sauvegarde/génération ; présentation Godot pour entrées, affichage et audio.
Le modèle constitue la source de vérité ; les scènes et TileMapLayer projettent son état.
Structure candidate : game/domain, game/application, game/infrastructure, game/presentation, game/assets, game/data, game/tests.
Grille logique 3D, vue du dessus et génération verticale à la demande validées. Chunks creux (32×32 à expérimenter) et type de coordonnées indépendant du moteur proposés. Navigation entre niveaux par connexions explicites.
Simulation par ticks avec RNG injectable, identifiants stables, ordre déterministe et événements significatifs. Sauvegardes versionnées : état, horloge, RNG et historique utile. Aucun rattrapage du temps réel à la reprise.
Tests sans rendu : invariants, reproductibilité, scénarios avec/sans joueur, sauvegarde/reprise, cohérence local/distant.
## À décider
Version Godot, GDScript ou C#, moteur de rendu, formats de données, framework de test et budget de performance.
Aucun code ni dépendance sélectionné à ce stade.
