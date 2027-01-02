# Terre Vive

Action-RPG médiéval fantastique en 2D. C# et MonoGame sont retenus ([ADR-0008](docs/adr/0008-csharp-monogame.md)). Le monde évolue indépendamment du joueur, qui peut néanmoins modifier durablement son histoire.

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

Phase de conception et d'expérimentation technique sur la branche implementation.
Les documents distinguent les exigences exprimées, les propositions et les questions ouvertes.

## Développement actif

.NET SDK 10 ; depuis la racine :

```bash
dotnet build TerreVive.slnx
dotnet test TerreVive.slnx
dotnet run --project src/TerreVive.MonoGame
```

Les jalons [P1](docs/architecture/prototype-p1.md), [P3](docs/architecture/prototype-p3.md), [P4](docs/architecture/prototype-p4.md) et [P5](docs/architecture/prototype-p5.md) sont documentés. Le prototype comparatif P0–P6 est conservé dans [archive/godot-p6](https://github.com/thomas-schaller/terre-vive/tree/archive/godot-p6).

## Benchmarks

Voir [résultats P6](docs/architecture/resultats-p6/README.md) et [benchmark actif](docs/architecture/benchmark-regression.md). Lancer `bash scripts/benchmark.sh` sur Ubuntu ; les résultats restent dans `benchmark-results/`. Godot n'est plus nécessaire.

## Tranche jouable P7–P11

Voir [fonctionnalités, commandes et recette](docs/architecture/prototype-p7-p11.md). Les paramètres chiffrés sont provisoires. P12 (sauvegarde) et P13 (premières communautés) sont disponibles : [commandes et recette](docs/architecture/prototype-p12-p13.md). Cases affichées en 64 × 64 px.
