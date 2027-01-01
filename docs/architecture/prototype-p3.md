# Prototype P3 — temps et simulation autonome

Extension expérimentale du prototype P1/P2 confirmée par le propriétaire. Le choix du moteur reste ouvert ; aucun choix définitif d'architecture IA n'est effectué.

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

Commandes : flèches directionnelles, Espace (pause/reprise), Échap (quitter).

## Comparaison

| PNJ | Carte |
|---:|---:|
| 10 | 32×32 |
| 50 | 32×32 |
| 100 | 32×32 |
| 500 | 64×64 |
| 1000 | 96×96 |

La barre de titre affiche toutes les demi-secondes les FPS, l'heure virtuelle, le nombre de PNJ, le compteur de ticks, le coût moyen des ticks sur le dernier lot de 60 et le coût du dernier tick. Le coût inclut les systèmes métier mais pas le rendu. Le budget théorique à 60 ticks/s est 16,67 ms par tick ; la moyenne ne suffit pas à caractériser les pics.

Effectuer les mesures en lançant les moteurs séparément sur le même poste, même résolution (960×640 nominale), même nombre de PNJ, sans autre charge significative. Laisser tourner au moins une minute après démarrage, d'abord sans déplacer le joueur, puis en mouvement. Noter les FPS, les coûts des ticks, la fluidité et l'évolution de la mémoire si mesurée. La synchronisation verticale peut limiter les FPS ; ces chiffres ne sont pas un benchmark complet du rendu.

## Limites

Pas de cycle lumineux ni sommeil, pas de combat, génération, sauvegarde, architecture IA définitive ou multijoueur. La carte et les sprites sont temporaires. Pas de stratégie définitive de traitement du retard : tous les ticks dus sont exécutés, ce qui peut dégrader le rendu si la simulation est trop lente. Une cadence identique ne garantit pas des performances identiques. Les tests de charge automatisés vérifient les invariants et non un seuil de performance matériel. La recette graphique et les mesures comparatives sur Ubuntu restent à réaliser.

## Validation automatisée

Les tests ont été ajoutés avant l'implémentation. Le premier [run RED](https://github.com/thomas-schaller/terre-vive/actions/runs/53180721602) échoue sur les API d'occupation et de navigation encore absentes. Le [run GREEN](https://github.com/thomas-schaller/terre-vive/actions/runs/53180992591) confirme 10 tests domaine, 10 tests application et la compilation de TerreVive.slnx. Le [run suivant](https://github.com/thomas-schaller/terre-vive/actions/runs/53181149160) réussit également après harmonisation du fond. Les essais graphiques et mesures restent manuels.
