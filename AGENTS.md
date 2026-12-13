# Consignes pour les agents

Lire README.md, docs/conception/vision.md et les documents concernés avant toute modification.
Documentation en français ; identifiants de code en anglais (convention proposée).
Ne pas transformer une proposition en décision validée sans accord du propriétaire.
Préserver l'autonomie du monde : mêmes règles métier pour joueur et PNJ, effets observables mais non garantis.
Respecter l'architecture hexagonale validée : ports et adaptateurs, dépendances vers le cœur, pas de dépendance aux scènes Godot dans le domaine. Vue du dessus, grille 3D avec génération verticale à la demande. Solo initial, prévoir l'extension multijoueur sans l'implémenter prématurément. Aucune progression hors session. Aucun choix d'IA (FSM, Utility AI, BT, HTN, GOAP) n'est encore validé.
Privilégier des modifications petites, testables et documentées. Ne pas ajouter de dépendance sans justification.
Documenter les décisions structurantes dans docs/adr/. Indiquer les tests exécutés et les limites.
Ne pas créer de prototype ni choisir de langage sans validation du périmètre.

Respecter les contraintes spatiales validées : cellule de taille d'un personnage, déplacement discret, une seule entité par case, aucun relief en V1 ; génération probabiliste selon voisins visibles et altitude/profondeur. Déplacement temps réel dans quatre directions cardinales (sans diagonale) avec animation fluide ; objets au sol non bloquants ; voisins visibles = déjà générés, indépendamment du joueur. Les PNJ peuvent déclencher la génération. Génération horizontale selon les huit cellules adjacentes du même niveau Z (voisinage de Moore), si déjà générées. Ne pas décider sans validation des coefficients, du voisinage vertical ou de la classification des autres éléments.

Respecter le rapport temporel validé : 1 minute réelle = 1 heure virtuelle pendant le jeu actif ; aucune accélération à la demande du joueur, aucun sommeil obligatoire pour son personnage. Cycle jour/nuit et sommeil nécessaire aux PNJ en V1 ; exception volontaire pour le joueur. Saisons, calendrier complet, années et vieillissement reportés. Ne pas présumer des horaires, règles de fatigue, pause ou mécanisme de transmission entre personnages.
