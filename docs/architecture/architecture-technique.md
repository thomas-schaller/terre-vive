# Architecture technique

## Contraintes exprimées
Godot, 2D, monde autonome et transformable.

## Architecture proposée (non validée)
Modèle de domaine indépendant des scènes ; application pour commandes et orchestration ; infrastructure pour sauvegarde/génération ; présentation Godot pour entrées, affichage et audio.
Le modèle constitue la source de vérité ; les scènes et TileMapLayer projettent son état.
Structure candidate : game/domain, game/application, game/infrastructure, game/presentation, game/assets, game/data, game/tests.
Grille logique Vector3i et chunks (32×32 à expérimenter). Navigation entre niveaux par connexions explicites.
Simulation par ticks avec RNG injectable, identifiants stables, ordre déterministe et événements significatifs. Sauvegardes versionnées : état, horloge, RNG et historique utile.
Tests sans rendu : invariants, reproductibilité, scénarios avec/sans joueur, sauvegarde/reprise, cohérence local/distant.
## À décider
Version Godot, GDScript ou C#, moteur de rendu, formats de données, framework de test et budget de performance.
Aucun code ni dépendance sélectionné à ce stade.
