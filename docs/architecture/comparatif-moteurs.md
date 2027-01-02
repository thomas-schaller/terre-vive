# Étude comparative des moteurs et langages

> Document historique du prototype comparatif. Depuis l'[ADR-0008](../adr/0008-csharp-monogame.md), MonoGame est retenu ; pour reproduire les commandes Godot utiliser [archive/godot-p6](https://github.com/thomas-schaller/terre-vive/tree/archive/godot-p6).

Statut : étude terminée ; C# et MonoGame retenus après P6. Les propositions ci-dessous sont historiques.

## Contexte
Terre Vive est un action-RPG 2D en vue de dessus, avec monde procédural autonome, grille logique 3D, architecture hexagonale, simulation à 60 ticks/s et fréquences de systèmes découplées. Le domaine ne dépend pas du rendu. Le développement code-first, les tests automatisés, Linux et la maintenabilité sont des critères importants.

## Solutions envisagées

| Solution | Type | Atouts | Limites |
|---|---|---|---|
| Godot .NET + C# | Moteur complet MIT | Nodes, tilemaps, caméra, animation, UI, éclairage, audio, éditeur facultatif pour la composition | Interop natif/.NET, cycle de vie du moteur, contraintes d'export à vérifier |
| MonoGame + C# | Framework open source | Boucle de jeu maîtrisée, SpriteBatch, audio, entrées, pipeline assets, intégration .NET | Caméra, UI, animation, tilemaps et éclairage à intégrer ou développer |
| Raylib-cs + C# | Bindings d'une bibliothèque multimédia | API simple, contrôle direct du rendu et de la boucle, prototypage minimal | Abstractions haut niveau limitées, dépendances natives et maintenance des bindings à vérifier |
| libGDX + Java | Framework Apache 2.0 | JVM, SpriteBatch, Scene2D, tilemaps, caméra, audio, backend headless, JUnit, maîtrise existante de Java | Outillage graphique moins intégré, éclairage et animations à compléter |
| Bevy + Rust | Moteur ECS open source | ECS orienté données, parallélisation, sécurité mémoire, absence de GC | Apprentissage Rust/ECS, évolution API, outillage UI et animation à évaluer, invariants métier à organiser |

### Architecture et simulation
Godot peut être utilisé entièrement par code pour créer les nœuds et représenter un monde généré. Il ne nécessite pas de programmation visuelle. MonoGame et Raylib-cs offrent un contrôle plus direct de la boucle. libGDX est une alternative naturelle en Java. Bevy permet une approche ECS, mais celle-ci ne doit pas imposer le modèle métier. Aucun avantage de performance n'est établi sans mesure. Les cinq solutions permettent une séparation simulation/rendu ; l'effort et les contraintes diffèrent.

### Références officielles
- https://godotengine.org/ et https://docs.godotengine.org/
- https://monogame.net/ et https://docs.monogame.net/
- https://github.com/raylib-cs/raylib-cs
- https://libgdx.com/
- https://bevy.org/

Versions, licences des dépendances, support des plateformes et exigences SDK à vérifier avant installation. Cette étude est qualitative et ne constitue pas un benchmark.

## Expérimentation proposée : Godot .NET contre MonoGame
Statut : expérimentation envisagée par le porteur du projet ; protocole proposé, à confirmer. Les autres solutions restent ouvertes.

### Architecture commune
Projets .NET proposés : TerreVive.Domain, TerreVive.Application, TerreVive.Domain.Tests, TerreVive.Application.Tests, TerreVive.Prototype.Godot, TerreVive.Prototype.MonoGame. Les adaptateurs dépendent de l'application ; le domaine ne référence aucun moteur. Pas de duplication des règles métier. Même graine, données, commandes, assets et scénarios. Simulation sans affichage possible. Aucun choix de framework de test ni de version SDK définitif.

### Périmètre proposé
1. Grille de test 32 × 32, Z=0, cellules de 32 pixels, mêmes textures temporaires.
2. Déplacement cardinal case par case, obstacles et occupation validés par le domaine, interpolation visuelle, caméra suivant le joueur, clavier et manette.
3. Génération procédurale simple avec graine commune, chargement de zones et affichage des seules cellules utiles.
4. PNJ de test, ordonnanceur commun à 60 ticks/s, traitements périodiques et événementiels, sans IA complexe.
5. Animation simple, éclairage jour/nuit et interface minimale (jauges, inventaire fictif) pour comparer les fonctionnalités haut niveau.
6. Scénarios de charge croissante identiques, sans introduire de règles métier non validées.

### Protocole de comparaison
Même machine, OS, résolution, assets, configuration Release, fréquence de simulation, scénarios, durée et conditions de synchronisation verticale. Mesurer séparément simulation headless et rendu, avec échauffement et répétitions. Comparer FPS et temps de frame (médiane/p95/p99), temps de tick, ticks en retard, CPU, mémoire RSS, allocations/GC si mesurables, démarrage, temps de compilation. Consigner matériel, versions et paramètres. Vérifier l'égalité des états métier après un même nombre de ticks et les mêmes commandes ; aucun moteur ne doit changer les règles.

Comparer également temps de développement, quantité de code spécifique au moteur, dépendances, facilité de débogage et d'utilisation de Codex, animations, UI, caméra, éclairage, maintenance et export. Ne pas confondre temps d'apprentissage et qualité intrinsèque du moteur. Documenter les limites des mesures.

| Critère | Godot | MonoGame |
|---|---|---|
| Tests métier communs | À mesurer | À mesurer |
| Temps de développement | À mesurer | À mesurer |
| Temps de frame / tick | À mesurer | À mesurer |
| CPU / mémoire | À mesurer | À mesurer |
| Code spécifique et dépendances | À mesurer | À mesurer |
| UI / animation / éclairage | À évaluer | À évaluer |
| Workflow IDE / Codex | À évaluer | À évaluer |

## Décision ultérieure
Comparer les résultats et formaliser le choix dans un ADR. Ne pas maintenir deux moteurs pour le jeu final sans décision explicite. Le domaine commun et ses tests doivent rester réutilisables. Aucun prototype n'est implémenté par cette étude.

## Jeux de référence
Voir [les choix techniques de RimWorld et Dwarf Fortress](references-rimworld-dwarf-fortress.md) et leurs enseignements pour Terre Vive.
