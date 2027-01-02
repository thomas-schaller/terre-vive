# Terre Vive — résultats P6

Médianes des indicateurs par exécution (pas de fusion des distributions).
CPU : 100 % représente un cœur logique. RSS : mémoire résidente échantillonnée.
Le mode headless exécute un nombre fixe de ticks sans limiter le débit ; ses TPS ne sont pas directement comparables aux TPS en jeu.

| PNJ | Moteur | Build / VSync | Taille | Éch. / mesure (s) | Essais | FPS | TPS | Frame p95 / p99 (ms) | Tick moy. / p95 / p99 / max (ms) | CPU % | RSS max (Mio) | Cellules fin |
|---:|---|---|---|---|---:|---:|---:|---|---|---:|---:|---:|
| 100 | godot | Debug / off | 960×640 | 3/10 | 1 | 275.41 | 60.06 | 4.42 / 5.42 | 0.12 / 0.49 / 0.76 / 2.75 | 124.74 | 268.21 | 9322.00 |
| 100 | headless | Debug / — | — | 3/10 | 1 | — | 3486.05 | — / — | 0.27 / 1.34 / 2.41 / 4.47 | 121.12 | 39.93 | 9322.00 |
| 100 | monogame | Debug / off | 960×640 | 3/10 | 1 | 492.94 | 60.07 | 2.65 / 3.51 | 0.14 / 0.62 / 0.90 / 3.17 | 139.46 | 127.16 | 9322.00 |
| 1000 | godot | Debug / off | 960×640 | 3/10 | 1 | 249.83 | 60.06 | 5.45 / 7.84 | 0.88 / 3.68 / 4.32 / 5.23 | 122.68 | 271.54 | 28149.00 |
| 1000 | headless | Debug / — | — | 3/10 | 1 | — | 1394.28 | — / — | 0.71 / 2.57 / 3.69 / 5.01 | 127.57 | 44.05 | 28149.00 |
| 1000 | monogame | Debug / off | 960×640 | 3/10 | 1 | 483.04 | 60.08 | 2.77 / 5.60 | 0.95 / 3.73 / 4.45 / 4.90 | 135.66 | 129.51 | 28149.00 |

## Vérification de reproductibilité

Les empreintes de positions ne sont comparables qu'à graine, nombre de PNJ et compteur de ticks identiques.
Les runs en temps réel peuvent terminer à des ticks différents, notamment en surcharge.
- 100 PNJ, graine 42, tick 780 : identique (positions et nombre de cellules).
- 1000 PNJ, graine 42, tick 780 : identique (positions et nombre de cellules).

## Volume de code spécifique

```
TerreVive.Godot (lignes C# suivies par Git)
291 src/TerreVive.Godot/PrototypeView.cs
TerreVive.MonoGame (lignes C# suivies par Git)
202 src/TerreVive.MonoGame/Program.cs
```
Les lignes C# des seuls adaptateurs sont comptées ; des aides de présentation communes ou spécifiques dans Application ne sont pas incluses. Ce n'est pas une mesure de maintenabilité.

Les fichiers JSON et journaux bruts, ainsi que machine.txt, sont conservés à côté de ce rapport.
Un échec de mesure n'est pas assimilé à zéro FPS. Aucun moteur n'est sélectionné automatiquement.
