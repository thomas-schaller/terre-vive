# ADR-0008 — C# et MonoGame

Date : 2 janvier 2027  
Statut : accepté par le propriétaire.

## Contexte

Terre Vive est un Action-RPG 2D dont le monde évolue indépendamment du joueur. Les ADR-0001 et 0007 imposent respectivement un cœur hexagonal indépendant de l'affichage et des ticks fixes distincts du rendu. L'étude a considéré Godot .NET, MonoGame, Raylib-cs, libGDX et Bevy ; les deux premiers ont été expérimentés sur le même cœur C# (P0–P6). Voir [l'étude](../architecture/comparatif-moteurs.md) et [les mesures P6](../architecture/resultats-p6/README.md).

## Décision

Retenir C# (.NET 10) et MonoGame DesktopGL (version expérimentée : 3.8.6.1) comme unique adaptateur graphique actif. Conserver Domain, Application, Infrastructure et le benchmark sans affichage. Maintenir les ports et dépendances vers le cœur, le TDD strict et l'ordonnanceur à 60 ticks/s avec fréquences distinctes par système. Pas de changement de règles métier ni de nouvelle dépendance.

Le prototype Godot complet, les deux moteurs et le protocole de comparaison sont conservés dans [archive/godot-p6](https://github.com/thomas-schaller/terre-vive/tree/archive/godot-p6), au commit `3bba6383d91ba1db9ad6f9c4d0124ada06541088`. Le retirer de la solution active et de la CI ; le benchmark actif mesure MonoGame et le cœur headless.

## Motifs

Sur le poste Ubuntu du propriétaire, trois répétitions en Debug, VSync désactivée, 960×640, 10 s d'échauffement et 30 s de mesure : MonoGame obtient 56 à 92 % de FPS supplémentaires et consomme environ 50 à 54 % de RSS en moins, avec environ 60 TPS pour les deux moteurs jusqu'à 10 000 PNJ. Les empreintes de positions et nombres de cellules concordent à graine et tick identiques. MonoGame correspond aussi à l'approche code-first retenue.

Godot fournit des contrôles, caméra et éditeur plus intégrés ; MonoGame implique davantage de travail sur l'UI et les outils. Les lignes spécifiques (291 contre 202) ne mesurent pas la maintenabilité. Les tests sont synthétiques, Debug, sur une seule machine ; pas de garantie en production, sur Windows ou pour des graphismes complexes. Un essai MonoGame à 100 PNJ rapporte 41 FPS, cause non établie. Les pics p99 à 10 000 PNJ (environ 49–51 ms) dépassent le budget de 16,67 ms des ticks ; à profiler avant optimisation.

## Conséquences et réévaluation

Un seul adaptateur à maintenir, benchmark de régression conservé, pas de dépendance graphique dans le domaine. Développer les interfaces au fil des besoins (KISS/YAGNI) ; aucune bibliothèque UI externe choisie à ce stade. Réévaluer si l'effort UI/outillage, les performances Release avec les assets réels, la compatibilité des plateformes ou la distribution deviennent bloquants. Les mesures de la CI vérifient le fonctionnement, pas un seuil matériel.
