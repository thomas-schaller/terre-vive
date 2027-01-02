# Terre Vive — résultats P6

Médianes des indicateurs par exécution (pas de fusion des distributions).
CPU : 100 % représente un cœur logique. RSS : mémoire résidente échantillonnée.
Le mode headless exécute un nombre fixe de ticks sans limiter le débit ; ses TPS ne sont pas directement comparables aux TPS en jeu.

| PNJ | Moteur | Build / VSync | Taille | Éch. / mesure (s) | Essais | FPS | TPS | Frame p95 / p99 (ms) | Tick moy. / p95 / p99 / max (ms) | CPU % | RSS max (Mio) | Cellules fin |
|---:|---|---|---|---|---:|---:|---:|---|---|---:|---:|---:|
| 100 | godot | Debug / off | 960×640 | 10/30 | 1 | 235.46 | 60.02 | 5.30 / 6.06 | 0.13 / 0.71 / 0.99 / 3.50 | 116.02 | 274.47 | 18162.00 |
| 100 | headless | Debug / — | — | 10/30 | 1 | — | 4957.99 | — / — | 0.20 / 1.09 / 1.54 / 4.02 | 149.34 | 41.38 | 18162.00 |
| 100 | monogame | Debug / off | 960×640 | 10/30 | 1 | 41.11 | 60.03 | 26.27 / 28.33 | 0.20 / 1.09 / 1.43 / 5.42 | 26.04 | 127.00 | 18162.00 |
| 1000 | godot | Debug / off | 960×640 | 10/30 | 1 | 270.66 | 59.99 | 4.84 / 7.47 | 0.86 / 3.81 / 4.55 / 6.92 | 118.42 | 277.52 | 44388.00 |
| 1000 | headless | Debug / — | — | 10/30 | 1 | — | 1879.60 | — / — | 0.53 / 2.46 / 2.83 / 3.86 | 102.69 | 45.22 | 44388.00 |
| 1000 | monogame | Debug / off | 960×640 | 10/30 | 1 | 491.71 | 60.03 | 2.71 / 5.28 | 0.92 / 3.88 / 4.37 / 6.14 | 129.76 | 130.72 | 44388.00 |
| 5000 | godot | Debug / off | 960×640 | 10/30 | 1 | 167.80 | 60.02 | 8.87 / 26.52 | 4.50 / 21.48 / 23.56 / 34.76 | 113.05 | 283.11 | 120231.00 |
| 5000 | headless | Debug / — | — | 10/30 | 1 | — | 276.85 | — / — | 3.61 / 16.95 / 20.37 / 32.96 | 107.99 | 58.84 | 120231.00 |
| 5000 | monogame | Debug / off | 960×640 | 10/30 | 1 | 274.95 | 60.00 | 6.80 / 24.28 | 4.76 / 21.92 / 23.65 / 34.30 | 119.15 | 136.29 | 120231.00 |
| 10000 | godot | Debug / off | 960×640 | 10/30 | 1 | 86.98 | 60.02 | 51.79 / 55.58 | 9.39 / 47.87 / 50.98 / 72.65 | 109.35 | 292.16 | 194256.00 |
| 10000 | headless | Debug / — | — | 10/30 | 1 | — | 130.92 | — / — | 7.63 / 40.03 / 42.37 / 56.39 | 104.04 | 68.41 | 194513.00 |
| 10000 | monogame | Debug / off | 960×640 | 10/30 | 1 | 152.07 | 59.94 | 19.08 / 49.96 | 9.20 / 45.76 / 49.03 / 86.87 | 110.61 | 145.33 | 194513.00 |

## Vérification de reproductibilité

Les empreintes de positions ne sont comparables qu'à graine, nombre de PNJ et compteur de ticks identiques.
Les runs en temps réel peuvent terminer à des ticks différents, notamment en surcharge.
- 1000 PNJ, graine 42, tick 2400 : identique (positions et nombre de cellules).
- 5000 PNJ, graine 42, tick 2400 : identique (positions et nombre de cellules).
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
