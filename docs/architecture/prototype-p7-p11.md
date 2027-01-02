# P7–P11 — Tranche jouable MonoGame

Périmètre validé : poursuivre P7 à P11 avec un seul adaptateur graphique. Les règles définitives restent dans la conception et les ADR existants. Les constantes ci-dessous sont **provisoires pour la recette**, pas de nouvelles décisions d'équilibrage. Aucun nouveau paquet. La branche main n'est pas modifiée.

## Lancer

```bash
git checkout implementation
git pull
dotnet run --project src/TerreVive.MonoGame
# Plus de PNJ :
TERRE_VIVE_NPCS=100 dotnet run --project src/TerreVive.MonoGame
```

| Commande | Effet |
|---|---|
| Flèches | Marcher et s'orienter (4 directions, occupation exclusive) |
| Maj + flèches | Courir, consommer l'endurance ; marche possible à zéro |
| R + flèches | Pivoter sans déplacement ; deux flèches donnent une diagonale |
| Souris | Survoler un PNJ pour lire son état ; clics sur les menus uniquement |
| E | Extraire la cellule cardinale devant soi avec l'outil adapté |
| F | Attaquer la cellule devant soi (8 directions) |
| B maintenu | Lever le bouclier devant soi ; pas de déplacement ni d'attaque, rotation possible |
| G | Ramasser un objet sur sa propre cellule |
| H | Utiliser un bandage si blessé |
| I | Inventaire (pause), choisir par 1–7 ou clic ; Entrée équipe (bouclier : bascule), U retire l'objet principal, D dépose une unité non équipée. Fermer pour que l'action d'équipement temporisée se termine. |
| M / Espace / F3 / Échap | Carte, pause, diagnostics, fermeture/sortie |

## P7 — Jauges

Santé / endurance 0–100, énergie réservée aux PNJ (le HUD du joueur n'affiche pas de fatigue). Santé sans régénération spontanée. Endurance récupérée tous les 6 ticks (hors attaque/bouclier/course active) ; marche gratuite ; course toutes les 6 ticks au lieu de 12, coût 3 + poids/10. Charge >=80 % : durée de déplacement +50 %. Sommeil : chronotypes alternés par identifiant, énergie évaluée toutes les dix minutes virtuelles avec phases décalées, perte 1 en période favorable et 2 sinon, sommeil à 10, récupération 2 jusqu'à 100 (environ 7 h 30). Recevoir un coup réveille. Les valeurs sont à équilibrer.

## P8 — Ressources

Forêt -> 1 bois avec hache ; roche -> 1 pierre avec pioche. Voisin cardinal, 60 ticks d'extraction, coût 6 endurance, outil en état, place dans l'inventaire au moment de l'impact. Cellule transformée en herbe uniquement en cas de réussite, intégrité outil -1. Aucun bâtiment requis. Ressources et outils physiques, pas de stock abstrait. Les objets déposés apparaissent en jaune au sol et ne bloquent pas les déplacements.

## P9 — Inventaire

Capacité de démonstration 20 unités de poids, objets équipés compris ; bois et bandage poids 1, pierre et outils/épée poids 2, bouclier poids 3. Départ : hache équipée, pioche, épée, bouclier équipé, bandage. Équipement main principale et bouclier secondaire ; changer prend 30 ticks. Intégrité individuelle, conservée lors d'un dépôt/ramassage ou d'une mort. Déposer les objets non équipés ; collecte sur la cellule. Les quatre emplacements d'armure restent vides dans cette tranche ; pas de coffre ni de fabrication.

## P10 — Combat

Cible cellulaire adjacente dans huit directions ; préparation 6 ticks, récupération 6, coût 8, dégâts 10 mains nues, 15 outil, 20 épée. Si cible partie avant l'impact, aucun dégât. Bouclier directionnel sur la cellule devant le personnage (rotation possible pendant la garde), blocage annule les dégâts, coût 4 et usure. Deux attaques armées opposées à impact simultané se parent ; les autres géométries restent à étudier. Les coups interrompent les actions de la victime. Soins : bandage en 120 ticks, +20 santé si complet. À zéro santé, PNJ retiré, case libérée, contenu déposé. Mort joueur : simulation arrêtée, relancer (sauvegarde P12). Aucun hasard de touche ni régénération passive. Pas encore d'armure fonctionnelle, de projectiles, de collisions d'armes continues, de dégâts aux bâtiments, de combat multi-cibles ou de réparation.

## P11 — PNJ

Règles de décision simples, distribuées par phase de 30 ticks. Exploration A* bornée, sommeil, repos, collecte opportuniste de bois pour 1 PNJ sur 4 doté d'une hache, riposte uniquement après agression, fuite sous 25 santé en présence d'une menace. Même inventaire, extraction, combat et jauges que le joueur. Pas de choix définitif FSM/Utility/BT/HTN ; communautés, tâches collectives et dialogues non implémentés. À P11, sommeil gris et menace rouge ; ces teintes ont été remplacées après P13 par une posture allongée avec Zzz et un indicateur de menace distinct, sans altérer la couleur de faction (voir [retour de recette](prototype-p12-p13.md#retour-de-recette--représentation-du-sommeil-validé)). Dégâts et équipement visibles sommairement ; survol pour santé, endurance, énergie et intention. HUD mis à jour à 2 Hz. En l'absence d'agression, le benchmark conserve la simulation autonome et ajoute les coûts des nouveaux systèmes : les résultats P6 ne sont plus strictement comparables.

## Recette manuelle

1. Marcher puis courir ; constater consommation/récupération d'endurance et pause M/I sans avance du temps.
2. Viser une forêt cardinalement et appuyer sur E ; constater transformation du terrain, bois dans I et usure hache. Changer de main vers pioche puis extraire une roche. Répéter jusqu'à capacité ; vérifier refus sans création de ressources.
3. Déposer bois depuis I et ramasser G sur la même case ; vérifier poids. Tester dépôt d'objet équipé refusé ; retirer puis déposer et ramasser, vérifier intégrité.
4. S'orienter vers un PNJ adjacent puis F ; observer délai d'impact, riposte, déplacement hors cible, bouclier B, bandage H, mort et contenu récupérable. S'orienter et attaquer avec l'épée après changement d'équipement.
5. Observer plusieurs PNJ, collecte et sommeil selon l'heure ; observer santé faible et fuite. Relancer avec 100 puis 1000 PNJ ; conserver les résultats du benchmark pour une nouvelle référence.

Les tests automatiques couvrent les invariants de domaine et quelques intégrations de simulation ; compilation et benchmark headless en CI ne remplacent pas la recette graphique Ubuntu. Les règles non réalisées ci-dessus restent des sujets d'implémentation, pas des décisions abandonnées.


### Correction de recette : orientation et équipement
L'orientation appartient au domaine (huit directions), persiste dans les sauvegardes et pilote la cible de l'attaque/extraction et la garde. Le mouvement reste cardinal. L'extraction reste cardinale ; le ramassage sous les pieds et le soin personnel ne nécessitent pas de cible. Aucun cadre jaune de ciblage ni souris nécessaire. Les rectangles d'équipement sont remplacés par des silhouettes de hache, pioche, épée et bouclier ; le bouclier passe devant le personnage lorsqu'il est levé. Le sommeil et les couleurs de faction restent inchangés. Le blocage reste limité à la cellule frontale du prototype ; une zone plus large resterait à définir.
