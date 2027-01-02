# Benchmark de régression — MonoGame

Depuis la racine, sur Ubuntu avec .NET SDK 10, Python 3 et GNU timeout ; une session graphique est nécessaire pour MonoGame, pas pour headless. Aucun Godot requis.

```bash
bash scripts/benchmark.sh
# Sans rendu, utile en CI :
RUN_GRAPHICS=0 COUNTS="100 1000" bash scripts/benchmark.sh
# Mesures Release, trois répétitions :
CONFIGURATION=Release REPEATS=3 bash scripts/benchmark.sh
```

Defaults : COUNTS="100 1000 5000 10000", REPEATS=1, WARMUP_SECONDS=10, DURATION_SECONDS=30, VSYNC=0, RUN_HEADLESS=1, RUN_GRAPHICS=1, CONFIGURATION=Debug (comparabilité avec P6), RUN_TIMEOUT_SECONDS=900. Ne pas désactiver les deux modes. Joueur immobile, graine et fréquence identiques à P6. Résolution nominale 960×640. Le mode sans rendu effectue un nombre fixe de ticks non limité en temps réel. Rapport et données JSON dans benchmark-results/<date> ; aucun envoi automatique. Comparer à configuration, résolution, charge et machine identiques. Pas de seuil matériel en CI. Voir [protocole historique P6](prototype-p6.md) pour le sens et les limites des métriques et [rapports P6](resultats-p6/README.md) pour la référence.
