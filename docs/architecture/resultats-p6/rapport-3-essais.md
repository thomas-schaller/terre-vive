# Terre Vive — résultats P6

Médianes des indicateurs par exécution (pas de fusion des distributions).
CPU : 100 % représente un cœur logique. RSS : mémoire résidente échantillonnée.
Le mode headless exécute un nombre fixe de ticks sans limiter le débit ; ses TPS ne sont pas directement comparables aux TPS en jeu.

| PNJ | Moteur | Build / VSync | Taille | Éch. / mesure (s) | Essais | FPS | TPS | Frame p95 / p99 (ms) | Tick moy. / p95 / p99 / max (ms) | CPU % | RSS max (Mio) | Cellules fin |
|---:|---|---|---|---|---:|---:|---:|---|---|---:|---:|---:|
| 100 | godot | Debug / off | 960×640 | 10/30 | 3 | 260.04 | 60.02 | 4.82 / 5.93 | 0.13 / 0.74 / 0.96 / 2.82 | 116.59 | 273.59 | 18162.00 |
| 100 | headless | Debug / — | — | 10/30 | 3 | — | 7589.25 | — / — | 0.13 / 0.70 / 0.92 / 2.65 | 118.92 | 40.94 | 18162.00 |
| 100 | monogame | Debug / off | 960×640 | 10/30 | 3 | 500.23 | 60.02 | 2.59 / 3.49 | 0.17 / 1.03 / 1.28 / 3.74 | 135.24 | 127.10 | 18162.00 |
| 1000 | godot | Debug / off | 960×640 | 10/30 | 3 | 265.60 | 60.02 | 5.10 / 7.79 | 0.86 / 3.85 / 4.56 / 6.23 | 117.45 | 278.53 | 44388.00 |
| 1000 | headless | Debug / — | — | 10/30 | 3 | — | 1874.58 | — / — | 0.53 / 2.46 / 2.82 / 3.67 | 102.61 | 45.14 | 44388.00 |
| 1000 | monogame | Debug / off | 960×640 | 10/30 | 3 | 413.98 | 60.02 | 3.36 / 6.55 | 1.14 / 4.82 / 5.60 / 7.96 | 133.62 | 130.66 | 44388.00 |
| 5000 | godot | Debug / off | 960×640 | 10/30 | 3 | 164.96 | 60.02 | 9.54 / 27.57 | 4.61 / 21.93 / 24.48 / 30.61 | 112.47 | 283.59 | 120231.00 |
| 5000 | headless | Debug / — | — | 10/30 | 3 | — | 279.56 | — / — | 3.57 / 17.16 / 19.77 / 30.80 | 107.51 | 58.81 | 120231.00 |
| 5000 | monogame | Debug / off | 960×640 | 10/30 | 3 | 258.76 | 59.99 | 7.28 / 26.94 | 5.11 / 24.18 / 26.33 / 32.12 | 116.46 | 136.06 | 120231.00 |
| 10000 | godot | Debug / off | 960×640 | 10/30 | 3 | 82.64 | 60.05 | 53.23 / 56.84 | 9.47 / 48.32 / 51.48 / 73.31 | 108.69 | 292.46 | 194256.00 |
| 10000 | headless | Debug / — | — | 10/30 | 3 | — | 127.16 | — / — | 7.86 / 41.54 / 43.77 / 55.23 | 104.02 | 68.25 | 194513.00 |
| 10000 | monogame | Debug / off | 960×640 | 10/30 | 3 | 142.44 | 59.95 | 20.06 / 51.03 | 9.23 / 45.96 / 49.26 / 72.69 | 109.08 | 145.14 | 194513.00 |

## Vérification de reproductibilité

Les empreintes de positions ne sont comparables qu'à graine, nombre de PNJ et compteur de ticks identiques.
Les runs en temps réel peuvent terminer à des ticks différents, notamment en surcharge.
- 100 PNJ, graine 42, tick 2400 : identique (positions et nombre de cellules).
- 100 PNJ, graine 42, tick 2409 : identique (positions et nombre de cellules).
- 1000 PNJ, graine 42, tick 2400 : identique (positions et nombre de cellules).
- 1000 PNJ, graine 42, tick 2408 : identique (positions et nombre de cellules).
- 5000 PNJ, graine 42, tick 2400 : identique (positions et nombre de cellules).
- 5000 PNJ, graine 42, tick 2408 : identique (positions et nombre de cellules).
- 10000 PNJ, graine 42, tick 2392 : identique (positions et nombre de cellules).
- 10000 PNJ, graine 42, tick 2400 : identique (positions et nombre de cellules).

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
