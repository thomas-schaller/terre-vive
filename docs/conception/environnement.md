# Environnement transformable

## Exigences
Couper les arbres peut transformer une forêt en prairie ; abandonner un champ permet le retour de la végétation. Creuser ou former un relief peut donner accès à un autre niveau.

## Propositions
Grille logique (x,y,z), affichage 2D. Cellule : sol, fertilité, humidité, végétation, densité, matière solide, structure et propriétaire éventuel.
Les biomes résultent des états du terrain. Transitions : forêt → terrain déboisé → prairie ; champ abandonné → friche → prairie/forêt selon conditions.
La croissance dépend du temps et du voisinage. La construction et la dégradation modifient les structures.
Les changements de relief nécessitent des connexions de navigation explicites et une validation des passages.
## À valider
Taille des cellules, niveaux verticaux, contraintes physiques, eau, saisons, rythme de régénération et limites de transformation.
