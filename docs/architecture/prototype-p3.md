# Prototype P3 — temps et simulation autonome

> Document historique du prototype comparatif. Depuis l'[ADR-0008](../adr/0008-csharp-monogame.md), MonoGame est retenu ; pour reproduire les commandes Godot utiliser [archive/godot-p6](https://github.com/thomas-schaller/terre-vive/tree/archive/godot-p6).

Extension expérimentale du prototype P1/P2 confirmée par le propriétaire. Ce document décrit l'état historique P3 ; les fonctionnalités suivantes sont détaillées dans [P4](prototype-p4.md) et [P5](prototype-p5.md). Le choix du moteur reste ouvert ; aucun choix définitif d'architecture IA n'est effectué.

## Comportements communs

- Pas fixe de 60 ticks par seconde réelle ; le tick entier sur 64 bits représente une seconde virtuelle. Le prototype commence à 07:00:00 et l'affichage revient à 00:00:00 à minuit.
- Un ordonnanceur commun exécute les systèmes à leurs périodes respectives dans un ordre défini. Dans P3, déplacement toutes les 12 ticks (vitesse P1 conservée), décisions individuelles tous les 30 ticks, décalées par identifiant pour répartir les recherches. Périodes paramétrables dans le constructeur.
- Les adaptateurs transmettent le temps de trame et la direction à `PrototypeSession.Advance`. L'accumulateur conserve la fraction de tick ; la simulation est indépendante du rendu et peut être pilotée manuellement avec `Tick`. Espace suspend le compteur et l'accumulateur, sans rattrapage à la reprise.
- Joueur et PNJ utilisent les mêmes règles atomiques d'occupation de World. A* cardinal utilise les obstacles et l'occupation courante ; en cas de blocage en cours de trajet, le PNJ abandonne ce trajet et choisit une nouvelle destination à sa prochaine décision.
- La destination est aléatoire dans un rayon horizontal/vertical de huit cellules, avec graine fixe 42 pour la comparaison. Ce comportement minimal n'est pas le choix d'une IA de production. Ordre des mouvements stable : joueur, puis PNJ par identifiant.
- Personnages de même forme et taille : une texture RGBA commune générée en mémoire (disque 22×22, bleu pour le joueur et rouge pour les PNJ). Pas de dépendance de rendu dans le domaine. Les deux vues utilisent les mêmes couleurs, la même grille et les mêmes positions interpolées.
- La caméra suit le joueur. Les deux moteurs limitent les dessins aux cellules et personnages dans la zone visible ; les PNJ hors écran continuent de simuler.

## Lancement sous Ubuntu

.NET 10 SDK et Godot .NET correspondant au projet (cf. P1). Depuis la racine :

```bash
dotnet test tests/TerreVive.Domain.Tests
dotnet test tests/TerreVive.Application.Tests
dotnet build TerreVive.slnx
TERRE_VIVE_NPCS=100 dotnet run --project src/TerreVive.MonoGame
TERRE_VIVE_NPCS=100 godot --path src/TerreVive.Godot --editor
```

Dans Godot, lancer la scène avec F5 après compilation. Adapter le nom de l'exécutable si la distribution Godot .NET porte un nom différent. La variable d'environnement doit être présente lors du démarrage de l'éditeur/processus. Sans variable : 10 PNJ ; 0 permet de retrouver le prototype sans PNJ.

Commandes : flèches directionnelles, Espace (pause/reprise), F3 (afficher/masquer les diagnostics), Échap (quitter).

## Comparaison

| PNJ | Carte |
|---:|---:|
| 10 | 32×32 |
| 50 | 32×32 |
| 100 | 32×32 |
| 500 | 64×64 |
| 1000 | 96×96 |

Le panneau de diagnostic est visible par défaut en haut à gauche de la vue du jeu, indépendamment de la caméra et de la barre de titre (notamment dans l'éditeur Godot). F3 le masque ou le réaffiche sans mettre en pause la simulation. Les deux moteurs utilisent la même texture opaque générée en mémoire, avec une police bitmap provisoire, sans dépendance de rendu supplémentaire.

Toutes les 0,5 seconde réelle environ (chronomètre monotone), le panneau affiche :

- FPS : nombre de trames observées (boucle _Process dans Godot et Draw dans MonoGame) divisé par la durée réelle de l'intervalle ; il ne s'agit pas d'une mesure directe de la présentation GPU.
- Heure virtuelle, nombre de PNJ et compteur cumulatif de ticks.
- Ticks/s effectifs : nombre de ticks exécutés divisé par la durée réelle de l'intervalle.
- Coûts moyen, maximal et dernier des ticks réellement exécutés pendant cet intervalle, en ms ; le coût inclut les systèmes métier mais pas le rendu. En absence de tick, les coûts affichent un tiret et la fréquence est nulle.
- Mémoire RSS approximative du processus du jeu, en Mio (1 Mio = 1 048 576 octets), via Environment.WorkingSet ; pas la mémoire GPU ni celle de l'éditeur Godot s'il tourne séparément.

Le budget théorique à 60 ticks/s est 16,67 ms par tick ; un pic peut dépasser ce seuil même si la cadence reste satisfaisante. Les mesures continuent quand le panneau est masqué afin de garder une fenêtre comparable. La texture est actualisée à la même cadence même si elle est masquée.

Le propriétaire a constaté une fluidité similaire avec 100 et 1 000 PNJ dans les deux moteurs. Après la correction du panneau, il confirme une cadence d'environ 60 ticks/s dans les deux moteurs sur son poste Ubuntu. Les autres métriques n'ont pas été communiquées.

Effectuer les mesures en lançant les moteurs séparément sur le même poste, même résolution (960×640 nominale), même nombre de PNJ, sans autre charge significative. Laisser tourner au moins une minute après démarrage, d'abord sans déplacer le joueur, puis en mouvement. Noter les FPS, les ticks/s, les coûts moyen et maximal des ticks, la fluidité et la mémoire RSS. Lancer Godot hors éditeur pour comparer les processus dans des conditions similaires si possible. Vérifier également F3 (un seul basculement par appui), Espace (ticks/s = 0 et heure figée après une fenêtre de mesure) puis la reprise. La synchronisation verticale peut limiter les FPS ; ces chiffres ne sont pas un benchmark complet du rendu.

## Limites

Pas de cycle lumineux ni sommeil, pas de combat, génération, sauvegarde, architecture IA définitive ou multijoueur. La carte et les sprites sont temporaires. Pas de stratégie définitive de traitement du retard : tous les ticks dus sont exécutés, ce qui peut dégrader le rendu si la simulation est trop lente. Une cadence identique ne garantit pas des performances identiques. Les tests de charge automatisés vérifient les invariants et non un seuil de performance matériel. La recette graphique et les mesures comparatives sur Ubuntu restent à réaliser.

## Validation automatisée

Les tests ont été ajoutés avant l'implémentation. Le premier [run RED](https://github.com/thomas-schaller/terre-vive/actions/runs/53180721602) échoue sur les API d'occupation et de navigation encore absentes. Le [run GREEN](https://github.com/thomas-schaller/terre-vive/actions/runs/53180992591) confirme 10 tests domaine, 10 tests application et la compilation de TerreVive.slnx. Le [run suivant](https://github.com/thomas-schaller/terre-vive/actions/runs/53181149160) réussit également après harmonisation du fond. Les essais graphiques et mesures restent manuels.

Correction diagnostics : [RED](https://github.com/thomas-schaller/terre-vive/actions/runs/53184559583) sur les nouveaux types encore absents, puis [GREEN](https://github.com/thomas-schaller/terre-vive/actions/runs/53184744568) avec 10 tests domaine, 14 tests application et compilation complète sans avertissement. La recette graphique reste à faire sous Ubuntu.
