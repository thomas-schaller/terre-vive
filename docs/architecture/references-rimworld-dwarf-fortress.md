# Références architecturales : RimWorld et Dwarf Fortress

## RimWorld
- C# et Unity ; moteur de simulation spécifique (notamment les abstractions Verse).
- Tynan Sylvester expliquait en 2013 avoir privilégié ses propres objets de simulation plutôt que le système standard de GameObjects Unity pour les nombreux objets du monde.
- Simulation à ticks, cadence nominale de 60 ticks/s à vitesse normale ; traitements à cadences différentes.
- Définitions de contenu XML, entités et composants métier, cartes, tâches des PNJ et narration émergente.
- Concepts observables dans l'écosystème de modding : Thing, ThingDef, ThingComp, Pawn, Map, World, Faction, Job, JobDriver, ThinkTree, TickManager, Storyteller.
- Unity fournit des services graphiques et techniques ; la simulation possède ses abstractions propres. Il ne s'agit pas d'une preuve que RimWorld respecte une architecture hexagonale.

Sources : [déclaration du créateur sur le moteur (2013)](https://ludeon.com/forums/index.php?topic=258.0), [documentation communautaire du modding](https://rimworldwiki.com/wiki/Modding_Tutorials).

## Dwarf Fortress
- Moteur spécifique développé principalement en C/C++, sans moteur généraliste.
- Technologies rapportées dans l'entretien technique de 2021 : SDL, OpenGL, FMOD, Visual Studio, générateurs pseudo-aléatoires Mersenne Twister et SplitMix64. Ces indications sont historiques, non un inventaire vérifié des dépendances actuelles.
- Monde procédural, grille tridimensionnelle, simulation historique, civilisations, personnages, géologie, fluides, économie et combat.
- Définitions de contenu dans des fichiers RAW.
- Rendu classique textuel puis présentation graphique plus élaborée ; le mode Aventure permet d'incarner un individu dans le monde simulé.
- Le développement d'un moteur spécifique donne une grande liberté mais impose la maintenance des fonctionnalités graphiques et techniques.

Source : [entretien technique de Tarn Adams (2021)](https://stackoverflow.blog/2021/12/31/700000-lines-of-code-20-years-and-one-developer-how-dwarf-fortress-is-built/).

## Comparaison et enseignements pour Terre Vive

| Sujet | RimWorld | Dwarf Fortress | Terre Vive |
|---|---|---|---|
| Langage | C# | C/C++ | Ouvert |
| Présentation | Unity | Moteur spécifique | Godot .NET / MonoGame à comparer |
| Simulation | Spécifique | Spécifique | Spécifique, indépendante du rendu |
| Monde | Cartes locales et monde global | Grille 3D et histoire simulée | Grille logique 3D, vue 2D, génération progressive |
| Gameplay | Gestion de colonie | Gestion et mode Aventure | Action-RPG individuel en temps réel |
| Contenu | Définitions XML | RAW | Format ouvert |

### Décisions déjà validées
Architecture hexagonale, grille logique 3D, monde autonome, ticks fixes à 60 Hz, périodes configurables, ordonnanceur central, traitements périodiques et événementiels, rendu indépendant et interpolation, simulation sans moteur graphique, exécution monothread initiale, tests avec horloge contrôlée. Ces décisions sont propres à Terre Vive et ne supposent pas une reproduction exacte des moteurs étudiés.

### Pistes non validées
Définitions de contenu externalisées (JSON/XML/YAML), représentation graphique limitée aux zones utiles, structures orientées données ou ECS selon profiling, détails de l'indexation spatiale et des niveaux de simulation. Ne pas imposer un Node ou GameObject par entité métier. Le choix du langage et du moteur reste ouvert ; voir [comparatif des moteurs](comparatif-moteurs.md).

## Limites
Synthèse des discussions et des références publiques historiques, sans audit des sources propriétaires ni vérification récente des versions. Les architectures décrites sont conceptuelles ; aucun benchmark comparatif n'a été réalisé.
