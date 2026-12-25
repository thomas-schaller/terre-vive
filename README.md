# Terre Vive

Action-RPG médiéval fantastique en 2D sous Godot. Le monde évolue indépendamment du joueur, qui peut néanmoins modifier durablement son histoire.

## Documentation

- [Vision](docs/conception/vision.md)
- [Game design](docs/conception/game-design.md)
- [Monde](docs/conception/monde.md)
- [Simulation](docs/conception/simulation.md)
- [Économie](docs/conception/economie.md)
- [Intelligence artificielle](docs/conception/intelligence-artificielle.md)
- [Missions](docs/conception/missions.md)
- [Bâtiments](docs/conception/batiments.md)
- [Environnement](docs/conception/environnement.md)
- [Besoins et aspirations](docs/conception/besoins-personnages.md)
- [Progression](docs/conception/progression.md)
- [Architecture technique](docs/architecture/architecture-technique.md)
- [Décisions architecturales](docs/adr/README.md)
- [Feuille de route](docs/feuille-de-route.md)
- [Consignes pour les agents](AGENTS.md)

## État du projet

Phase de conception. Aucun prototype Godot ni système de jeu implémenté.
Les documents distinguent les exigences exprimées, les propositions et les questions ouvertes.

## Prototype comparatif
Voir [initialisation technique](docs/architecture/initialisation-prototype.md). Sur la branche implementation, utiliser .NET 10 SDK et `dotnet build TerreVive.slnx`, puis `dotnet test TerreVive.slnx`. Les projets sont initialisés sans gameplay ; compilation à vérifier.

## Premier prototype P1
Voir [les instructions de lancement](docs/architecture/prototype-p1.md). Deux adaptateurs et tests métier présents ; compilation et exécution à vérifier.
