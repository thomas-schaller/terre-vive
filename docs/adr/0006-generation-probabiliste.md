# ADR-0006 — Génération probabiliste contextuelle

Date : 2026-12-13
Statut : accepté

Décision : définir des probabilités de génération selon les cases adjacentes visibles et la hauteur/profondeur.
Conséquences : règles paramétrables, voisinage vertical et pondérations à préciser ; pas de coefficients validés. Proposition : poids de base par Z, coefficients de voisinage, normalisation et tirage. Sauvegarder les résultats ; tester la reproductibilité et les effets de l'ordre de génération. Le relief reste hors V1.
Complément accepté : visible signifie déjà généré, indépendamment du champ de vision du joueur. Un PNJ explorateur peut également déclencher la génération. L'indépendance vis-à-vis de l'ordre de génération et l'algorithme exact restent à valider.

Complément accepté : génération horizontale selon les huit cellules adjacentes du même niveau Z (voisinage de Moore), diagonales comprises, si déjà générées. Pondérations et voisinage vertical non validés. Les déplacements restent orthogonaux.
