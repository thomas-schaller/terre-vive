# Terre Vive

Action-RPG médiéval fantastique en 2D. Le choix définitif du moteur graphique reste ouvert. Le monde évolue indépendamment du joueur, qui peut néanmoins modifier durablement son histoire.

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

## Prototype comparatif
Voir [initialisation technique](docs/architecture/initialisation-prototype.md). Sur la branche implementation, utiliser .NET 10 SDK et `dotnet build TerreVive.slnx`, puis `dotnet test TerreVive.slnx`. Les deux adaptateurs partagent le cœur C# expérimental.

## Premier prototype P1
Voir [les instructions de lancement](docs/architecture/prototype-p1.md). Les deux adaptateurs ont été lancés avec succès par le propriétaire sur Ubuntu.

## Prototype P3 — simulation autonome
Voir [les instructions et le protocole de comparaison](docs/architecture/prototype-p3.md). Horloge, ordonnanceur, PNJ, occupation exclusive, A* et diagnostics communs.

## Prototype P4/P5 — génération et fonctionnalités graphiques
Voir [P4 — génération du monde](docs/architecture/prototype-p4.md) et [P5 — comparaison graphique](docs/architecture/prototype-p5.md). Carte extensible, textures et animations, éclairage, carte locale et inventaire fictif ; le choix du moteur reste ouvert.

## Prototype P6 — benchmark comparatif
Voir [P6 — protocole, mesures et rapport](docs/architecture/prototype-p6.md). Lancer `bash scripts/benchmark.sh` sur Ubuntu ; les résultats restent dans `benchmark-results/`. Le choix final du moteur reste ouvert.
