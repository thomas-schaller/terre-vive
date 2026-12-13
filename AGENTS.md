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

Respecter le rapport temporel validé : 1 minute réelle = 1 heure virtuelle pendant le jeu actif ; aucune accélération à la demande du joueur, aucun sommeil obligatoire pour son personnage. Cycle jour/nuit et sommeil nécessaire aux PNJ en V1 ; exception volontaire pour le joueur. Saisons, calendrier complet, années et vieillissement reportés. En solo, inventaire, carte et dialogues suspendent la simulation sans rattrapage. PNJ : sommeil moyen cible de 8 heures virtuelles, chronotype diurne/nocturne et jauge d'énergie dont la consommation augmente durant la période défavorable. Ne pas présumer des horaires, paramètres chiffrés de fatigue, pause multijoueur ou mécanisme de transmission entre personnages.

Cycle quotidien validé : lever à 7 h, coucher à 19 h. Ne pas introduire d'autres besoins des PNJ sans validation progressive ; transition lumineuse et paramètres de fatigue restent ouverts.

Jauges V1 limitées à santé, endurance et fatigue/énergie (sommeil des PNJ seulement), bornées 0–100. Le catalogue des autres besoins est une proposition, pas une exigence. Utiliser un modèle commun de communauté pour camp de brigands et village agricole, avec faction distincte ; préférences comportementales à valider ; guerres permanentes symétriques.

Chaque communauté active appartient obligatoirement à exactement une faction ; chaque personnage peut être sans faction ; une faction peut avoir plusieurs communautés et a un chef. Création, changement et destruction possibles ; perte de faction sans rattachement direct n'entraîne plus de création automatique. Ne pas décider sans validation de la succession, des transferts collectifs, du regroupement des survivants ou des conditions de destruction.

Chaque personnage peut être sans communauté et sans faction. Chaque communauté a un chef. Le chef de faction appartient à sa faction et dirige également une communauté. Une faction peut exister avec un seul personnage. Une communauté peut accueillir des personnages d'autres factions. Le joueur peut devenir chef d'une communauté et d'une faction. Les guerres permanentes sont symétriques.
Ne pas fixer les règles de succession, rattachement, accueil et création de communauté individuelle sans validation.

Une communauté active est sédentaire, possède au moins un bâtiment et au moins un personnage. Sa faction est celle de son chef, lequel est rattaché à cette communauté. Un personnage ne dirige qu'une seule communauté à la fois. Les personnages peuvent être rattachés à une communauté d'une autre faction. Une communauté sans habitant est abandonnée. Les caravanes sont les seuls groupes mobiles modélisés pour le moment et sont rattachées à une communauté ; tribus nomades et compagnies itinérantes hors périmètre.
Ne pas introduire de communautés mobiles ; distinguer un lieu abandonné d'une communauté active. Les modalités de succession restent ouvertes.

Un personnage peut être sans faction et sans communauté de rattachement. Chaque rattachement est au plus unique. La destruction d'une communauté par perte de son dernier bâtiment rend ses habitants survivants sans communauté, mais ils conservent leur faction tant qu'elle existe. La perte de faction n'impose plus la création automatique d'une nouvelle faction. Une communauté active conserve obligatoirement une faction, celle de son chef.
Ne pas supposer que la destruction d'une communauté détruit nécessairement toute sa faction ; appliquer les règles de succession et de dissolution ci-dessous.

## Cycle de vie et rattachements — décisions validées le 14 décembre 2026
Destruction d'une communauté : ses habitants survivants perdent uniquement leur rattachement communautaire ; ils conservent leur faction tant qu'elle existe. Une faction sans communauté est dissoute et ses membres deviennent sans faction. Un personnage sans faction ni communauté qui construit son premier bâtiment fonde simultanément une communauté et une faction. À la mort du chef de communauté, désigner un nouveau chef ; à la mort du chef de faction, désigner un successeur parmi les chefs de communauté de cette faction. Quitter une faction rend indépendant, quitter une communauté supprime uniquement le rattachement communautaire. Un personnage sans faction rejoignant une communauté adopte la faction de son chef. Une caravane dont la communauté est détruite est dissoute.
Les critères de sélection des successeurs, la gestion d'une communauté sans candidat admissible et le devenir des membres et biens d'une caravane dissoute restent à définir. La dissolution d'une faction ne supprime pas les personnages ni leurs rattachements communautaires encore valides. Respecter les invariants de direction et traiter les transitions liées dans une même opération métier.
