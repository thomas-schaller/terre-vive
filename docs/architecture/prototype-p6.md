# P6 — Benchmark comparatif et choix du moteur (terminé)

> Document historique du prototype comparatif. Depuis l'[ADR-0008](../adr/0008-csharp-monogame.md), MonoGame est retenu ; pour reproduire les commandes Godot utiliser [archive/godot-p6](https://github.com/thomas-schaller/terre-vive/tree/archive/godot-p6).

Le propriétaire a validé P5 après correction des jauges et raccourcis Godot. P3 maintenait environ 60 ticks/s avec 100 et 1 000 PNJ sur son poste Ubuntu. Il ne faut pas extrapoler cette observation à P6.

## Scénarios

| PNJ | Zone initiale de peuplement |
|---:|---:|
| 100 | 32×32 |
| 1 000 | 96×96 |
| 5 000 | 224×224 |
| 10 000 | 320×320 |

La taille de la zone est adaptée pour conserver une densité approximativement comparable ; elle n'est pas une limite de monde. Le joueur reste immobile et les PNJ exécutent la même simulation autonome (graine 42, fréquences et A* inchangés). Le rendu conserve les fonctionnalités P5 et le HUD. Les entrées utilisateur sont ignorées pendant le benchmark. C'est un scénario de charge de simulation, pas 10 000 personnages visibles simultanément.

### Modes

- **Godot et MonoGame graphiques** : échauffement de 10 s puis mesure de 30 s réels par défaut ; fermeture automatique après écriture d'un JSON. La durée réelle est mesurée par horloge monotone. Les deux utilisent la boucle de simulation temps réel existante. Les FPS correspondent aux intervalles de la boucle _Process ou Draw, pas à une mesure GPU directe. En surcharge, les ticks exécutés et les états finaux peuvent diverger en fonction du temps réellement simulé.
- **Headless** : exécutable sans dépendance de moteur. Échauffement et mesure du même nombre nominal de ticks (secondes configurées × 60), exécutés aussi vite que possible. FPS non applicable. Mesure la capacité brute du cœur commun, pas le débit en jeu. Permet de comparer les empreintes des positions et nombres de cellules à tick identique entre répétitions.

## Lancer sur Ubuntu

Depuis la racine du dépôt, après avoir récupéré implementation :

```bash
bash scripts/benchmark.sh
```

Prérequis : .NET SDK 10, Python 3, Godot **.NET** (exécutable accessible via GODOT_BIN), session graphique Linux, commande GNU timeout. Aucun nouveau paquet NuGet/Python. Lancer les moteurs séparément, ne pas interagir avec leurs fenêtres, ne pas redimensionner ni changer d'application pendant la mesure. Laisser refroidir le poste au besoin. Le script compile puis ouvre chaque moteur, attend le JSON, alterne l'ordre sur les répétitions paires, et produit le rapport. Un processus bloqué est interrompu après un timeout configurable ; les échecs sont conservés, non assimilés à zéro FPS.

Essai rapide :

```bash
COUNTS="100 1000" WARMUP_SECONDS=3 DURATION_SECONDS=10 bash scripts/benchmark.sh
```

Campagne complète (environ 16 min de fenêtres graphiques pour 3 répétitions, hors compilation et headless) :

```bash
REPEATS=3 bash scripts/benchmark.sh
```

| Variable | Défaut | Rôle |
|---|---|---|
| COUNTS | 100 1000 5000 10000 | Charges |
| REPEATS | 1 | Répétitions |
| WARMUP_SECONDS | 10 | Échauffement, 0–120 s |
| DURATION_SECONDS | 30 | Mesure, 1–300 s |
| VSYNC | 0 | 0 désactivé / 1 activé ; le compositeur ou pilote peut imposer une limite |
| GODOT_BIN | godot | Chemin de Godot .NET (Debug) |
| RUN_HEADLESS | 1 | Inclure le cœur sans rendu |
| RUN_TIMEOUT_SECONDS | 900 | Limite par processus, incluant la préparation |
| CONFIGURATION | Debug | Même configuration pour les deux moteurs |

Le défaut Debug permet de lancer directement le projet Godot .NET non exporté, sans templates d'export. Le protocole idéal est Release : exporter le jeu Godot .NET **depuis exactement le même commit** et renseigner son exécutable :

```bash
CONFIGURATION=Release GODOT_RELEASE_EXE=/chemin/vers/TerreVive REPEATS=3 bash scripts/benchmark.sh
```

L'export n'est pas automatisé et le script ne peut pas vérifier son commit ; ne pas mélanger Debug et Release. Le script fixe la résolution nominale 960×640, consigne la résolution vue par chaque moteur ainsi que la configuration effective. Une différence de résolution ou de VSync rend la comparaison moins fiable. Les résultats restent locaux dans benchmark-results/<date> ; aucun envoi automatique.

## Mesures et rapport

- FPS/TPS effectifs, compteur de ticks et déficit estimé par rapport à 60 TPS.
- Latences de frame et de tick : moyenne, médiane, p95, p99, max (percentile de rang le plus proche).
- CPU du processus : 100 % = un cœur logique, peut dépasser 100 %. Mémoire RSS moyenne et maximum des échantillons environ toutes les secondes (pas la mémoire GPU).
- Allocations gérées, GC par génération, cellules générées de début/fin.
- Graine, runtime, OS, architecture, nombre de processeurs, version du moteur, résolution/configuration. machine.txt contient les informations système accessibles et la révision Git.
- Empreinte SHA-256 des positions et du compteur de ticks, plus nombre de cellules ; pas une preuve d'égalité de tout l'état du monde, des RNG et des tâches internes.

Le JSON par processus et son log sont conservés ; rapport.md agrège les médianes par scénario (pas un percentile global). Pour recalculer le rapport : python3 scripts/benchmark-report.py benchmark-results/<date>. Les temps de collecte, rendu du HUD, GC et interop font partie de la charge observée ; les coûts de tick couvrent le scheduler, hors rendu. Les FPS uncapped et les TPS mesurés sur une boucle peuvent varier avec le pilote et le système. Les benchmarks synthétiques ne représentent pas encore la simulation du jeu complet.

## Comparaison qualitative (constats P1–P5)

| Critère | Godot .NET | MonoGame |
|---|---|---|
| Cœur métier et tests | Commun | Commun |
| Caméra | Native | Calcul explicite |
| UI / clics | Contrôles natifs, thème, événements ; correction initiale AZERTY/jauges validée | Rendu bitmap partagé, zones de clic explicites |
| Éclairage ambiant | CanvasModulate | Teinte de chaque dessin |
| Animations du prototype | Frames communes | Frames communes |
| Code-first | Possible, code C# et scènes | Boucle C# explicite |
| Maintenance / export | À évaluer sur le jeu réel | À évaluer sur le jeu réel |

Une bibliothèque UI externe pourrait modifier le comparatif MonoGame, mais n'a pas été ajoutée pour cette expérimentation. Pas de mesure objective du temps de développement ; ne pas déduire une supériorité générale de la seule quantité de code. Les mesures graphiques doivent être réalisées sur le poste du propriétaire ; les tests CI vérifient la compilation, invariants et production du rapport, pas un seuil matériel.

## Décision

Les [trois rapports transmis](resultats-p6/README.md) ont été analysés. Le propriétaire valide C# et MonoGame le 2 janvier 2027 ([ADR-0008](../adr/0008-csharp-monogame.md)). Le protocole actif est désormais le [benchmark de régression](benchmark-regression.md).
