# Résultats P6 — 2 janvier 2027

Rapports transmis par le propriétaire, conservés tels quels ; les JSON bruts et machine.txt n'ont pas été fournis.

- [Campagne complète, trois répétitions](rapport-3-essais.md) (rapport.md)
- [Campagne complète, un essai](rapport-1-essai.md) (rapport(1).md)
- [Campagne rapide, un essai](rapport-rapide.md) (rapport(2).md)

## Synthèse (médianes des trois répétitions)

| PNJ | FPS Godot | FPS MonoGame | TPS Godot / MonoGame | RSS Godot / MonoGame (Mio) | Tick p99 Godot / MonoGame (ms) | TPS headless |
|---:|---:|---:|---|---|---|---:|
|100|260,04|500,23|60,02 / 60,02|273,59 / 127,10|0,96 / 1,28|7589,25|
|1000|265,60|413,98|60,02 / 60,02|278,53 / 130,66|4,56 / 5,60|1874,58|
|5000|164,96|258,76|60,02 / 59,99|283,59 / 136,06|24,48 / 26,33|279,56|
|10000|82,64|142,44|60,05 / 59,95|292,46 / 145,14|51,48 / 49,26|127,16|

Le mode headless n'est pas limité à 60 TPS. Les résultats graphiques représentent la boucle de rendu, pas la présentation GPU. Les rapports confirment la reproductibilité des positions à tick identique, pas tout l'état du monde. Le résultat atypique de 41,11 FPS MonoGame à 100 PNJ dans le rapport à un essai ne peut pas être expliqué sans données complémentaires. Voir [ADR-0008](../../adr/0008-csharp-monogame.md).
