# Feuille de route

Ordre proposé, à valider avant implémentation.

1. Cadrage : valider boucle de jeu, espace, temps, périmètre et critères d'acceptation.
2. Noyau de simulation : horloge, communauté, ressources, sécurité, événements ; tests sans rendu.
3. Scénario autonome : deux villages, camp de brigands, héros PNJ ; comparer trajectoires avec et sans intervention.
4. Prototype Godot : déplacement, combat simple, projection des états, interactions.
5. Environnement : arbres, repousse, champs abandonnés, niveaux verticaux.
6. Missions et progression ; visibilité des conséquences par dialogue, carte et transformations.
7. Persistance, simulation distante, mesure de performances et équilibrage.

## Périmètre candidat
Carte 128×128, trois niveaux, deux villages, un camp, quelques héros, ressources et bâtiments limités. Valeurs illustratives, non validées.
## Critères candidats
Sur 100 jours virtuels, le monde change de manière cohérente sans joueur ; des PNJ interviennent ; une action du joueur modifie une trajectoire sans garantir son issue ; conséquences perceptibles ; tests reproductibles et sauvegarde fidèle.
