# Environnement transformable

## Exigences
Couper les arbres peut transformer une forêt en prairie ; abandonner un champ permet le retour de la végétation. Creuser ou former un relief peut donner accès à un autre niveau.

## Décisions validées
Grille logique (x,y,z), vue du dessus en 2D ; génération des couches supérieures et inférieures uniquement à la demande.

## Propositions
Stockage creux par chunks horizontaux indexés (x,y,z), génération locale plutôt que couche entière, taille à mesurer. Distinguer non généré, solide, vide, praticable et déchargé ; une absence de chunk ne signifie pas nécessairement du vide. Séparer génération, chargement, rendu et simulation ; sauvegarder les modifications et connexions verticales. Cellule : sol, fertilité, humidité, végétation, densité, matière solide, structure et propriétaire éventuel.
Les biomes résultent des états du terrain. Transitions : forêt → terrain déboisé → prairie ; champ abandonné → friche → prairie/forêt selon conditions.
La croissance dépend du temps et du voisinage. La construction et la dégradation modifient les structures.
Les changements de relief nécessitent des connexions de navigation explicites et une validation des passages.
## À valider
Taille des cellules, déclencheurs de génération, sémantique du terrain non généré, limites verticales, contraintes physiques, eau, saisons, rythme de régénération et limites de transformation.
