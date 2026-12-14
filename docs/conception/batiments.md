# Bâtiments : structure physique

## Décisions validées
- Un bâtiment peut occuper plusieurs cellules ; les personnages peuvent y entrer physiquement.
- Les murs bloquent les déplacements et la vision.
- Les portes peuvent être ouvertes, fermées et verrouillées. Une porte fermée bloque le déplacement et la vision.
- Les fenêtres permettent de voir à travers un mur, mais pas de le franchir en V1.
- Les bâtiments peuvent avoir des formes irrégulières, plusieurs entrées et plusieurs pièces.
- Un bâtiment peut être agrandi, partiellement détruit ou changer de fonction.
- Plusieurs bâtiments peuvent partager un mur.
- Un toit n'est pas obligatoire.
- Étages et sous-sols sont reportés après la V1, en cohérence avec la grille logique 3D.

## Modèle proposé
Distinguer le bâtiment fonctionnel de ses composants physiques répartis sur la grille (sols intérieurs, murs, portes, fenêtres et éventuellement toit). Une cellule intérieure praticable n'empêche pas l'occupation par un personnage ; les composants bloquants obéissent à leurs propres règles. Le partage d'un mur ne doit pas créer deux composants physiques superposés ; modalités de références, propriété, entretien et destruction d'un mur partagé à définir.

## Questions ouvertes
Propriété et droits d'utilisation, définition de la complétude d'un bâtiment, intégrité des composants et du bâtiment, effets d'une destruction partielle, construction et agrandissement, visibilité exacte, accès par clé ou autre mécanisme, types et fonctions, dimensions, traitement des toits à l'affichage. Aucun choix de stockage, de dimensions ni de modèle de dégâts n'est validé.
