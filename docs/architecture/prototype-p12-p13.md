# P12–P13 — Sauvegarde et premières communautés
Date : 2 janvier 2027. Périmètre validé : réaliser P12 et P13 et doubler l'affichage des cases. Les choix chiffrés sont expérimentaux.

## Affichage
Case affichée 64 × 64 px (anciennement 32 × 32), personnage 44 × 44 (anciennement 22 × 22), objets et équipement doublés. Textures natives affichées au plus proche. Grille logique, vitesse en cases/s, rayon de génération et temps inchangés. Carte locale à la même échelle cartographique. Moins de cases visibles à résolution de fenêtre inchangée.

## P12 — Sauvegardes
- F5 : sauvegarder l'emplacement sélectionné (rapide par défaut).
- F9 : charger cet emplacement.
- Ctrl+0 : rapide ; Ctrl+1 / Ctrl+2 / Ctrl+3 : emplacements manuels indépendants.
- F8 : charger l'automatique.
- Auto initiale si aucune n'existe, puis toutes les 3600 ticks actifs (une minute réelle de jeu actif, une heure virtuelle), et en sortie normale. Ne pas écraser l'auto après la mort du joueur.
- Dossier .NET LocalApplicationData/TerreVive/saves, généralement ~/.local/share/TerreVive/saves sous Ubuntu, %LOCALAPPDATA%/TerreVive/saves sous Windows. Aucun serveur.
- Format JSON version 1 : fichier temporaire au même endroit, flush puis remplacement du fichier cible ; pas de garantie contre une coupure électrique au niveau du système de fichiers.
- Charger reconstruit un nouveau cœur et valide celui-ci avant de remplacer la session ; un chargement échoué ne détruit pas la partie en cours. Pas d'horloge réelle ni rattrapage hors session.
- Snapshot : terrain généré/modifié et état RNG, obstacles, bâtiments, positions et occupation, objets au sol et intégrité, personnages vivants/morts, jauges, équipement, sommeil, menaces, attaques/extraction/soin/équipement en cours, boucliers, chemins, délais de déplacement, intentions, états RNG de terrain et de décision, communautés/coffres, compteur et fraction de tick, pause et écran. Les mesures de performance, GPU et ressources de rendu ne sont pas sauvegardées. Il n'existe pas encore de journal narratif ni de carte de découverte indépendante des cellules générées.
- RNG explicite SplitMix64 : même graine P6/P11 ne produit plus nécessairement le même terrain. La reprise P12 à mêmes commandes doit être identique ; pas de migration ancienne car aucun format existait. En mode benchmark aucune sauvegarde.

## P13 — Communautés de démonstration
Le scénario initial répartit les PNJ existants en jusqu'à trois groupes spatiaux (deux villages et un camp), un bâtiment de stockage fonctionnel par groupe, un coffre physique de capacité 200, une faction par groupe. Si aucune case d'herbe disponible dans le voisinage, les PNJ concernés restent indépendants. Modèle commun villages/camps, pas d'hostilité automatique liée au type.

Chaque communauté possède une identité, un chef parmi ses membres et une faction. Plusieurs communautés peuvent partager une faction dans le modèle. Le joueur reste indépendant au démarrage. Succession après mort par identifiant le plus petit (égalité de persuasion, compétence non implémentée). À disparition du dernier membre la communauté devient abandonnée, bâtiment et coffre restent physiques, la faction cesse d'être active si elle n'a plus de communauté. Chef de faction dérivé des chefs de communautés actives (plus petit identifiant à égalité pour cette tranche).

Les PNJ équipés récoltent via P8. À partir de trois unités de bois/pierre transportées ou si déjà à proximité avec un objet, ils se dirigent vers une cellule adjacente au bâtiment et déposent une unité par échéance de décision, si capacité. Un PNJ éloigné/non membre ne peut pas déposer. Stock calculé exclusivement à partir des objets contenus dans ce coffre, pas de stock abstrait. Les besoins et la défense priment. Le terrain hors bâtiment n'est pas encore revendiqué ; le bâtiment préexistant est posé sur une cellule d'herbe libre et bloque le passage. Pas de construction, agriculture, tâches communautaires complètes, diplomatie, commerce, recrutement, changement de faction ou conquête dans P13. Le coffre est accessible depuis une case adjacente au bâtiment (simplification en attendant le modèle intérieur). Coffres abandonnés persistants mais non récupérables par le joueur pour le moment.

- C : panneau des communautés (pause en solo), membres, chef, faction, coordonnées, bois/pierre et charge du coffre.
- M : carte locale, bâtiments en jaune.
- Personnages de factions de couleurs différentes.

## Retour de recette — représentation du sommeil (validé)

La couleur de faction est conservée à l'identique, sans désaturation ni teinte grise liée au sommeil. La lumière ambiante s'applique à tous les personnages de la même façon. Un sprite horizontal spécifique (œil fermé, membres repliés) remplace la pose debout ; la taille et l'occupation logique de la case ne changent pas. Un indicateur blanc Zzz avec contour sombre, indépendant de la lumière, se compose sur trois phases de 30 ticks (0,5 s chacune), décalées selon l'identifiant du PNJ et figées en pause. Le signal de menace devient un petit point d'exclamation rouge séparé afin de préserver la couleur de faction même en cas d'agression. Le réveil rétablit le sprite de marche et masque les Zzz. Aucun changement de fatigue, IA, sauvegarde ou simulation. Vérifier visuellement les trois factions de jour et de nuit, le passage éveillé/endormi et le réveil ; les tests automatisés contrôlent la palette, la silhouette et le cycle des indicateurs.

## Recette
1. Lancer `dotnet run --project src/TerreVive.MonoGame`. Vérifier cases/personnage doublés, déplacement/ciblage, carte M.
2. F5, parcourir quelques cases, extraire, perdre de l'endurance ; F9 : vérifier retour de l'heure, position, terrain, inventaire et actions. Tester Ctrl+1/2/3 et F8 ; fermer et relancer, F8 reprend sans avance hors session. Tester un chargement manquant sans perte de partie.
3. C : observer les communautés, fermer et reprendre. Les stocks augmentent uniquement après collecte et transport. Observer un PNJ en livraison. Pour les communautés éloignées, utiliser coordonnées ou carte.
4. Capturer pendant extraction/attaque, charger et vérifier un seul impact. Tests automatisés : continuation à mêmes commandes, futurs tirages de terrain, slots et transferts/cohérence des communautés.
5. Avec 100/1000 PNJ, lancer un nouveau benchmark de référence ; ne pas comparer sans réserve à P6/P11 (RNG et charge métier modifiés). Recette graphique à réaliser sur Ubuntu.

### Compatibilité des sauvegardes et orientation
L'orientation est sauvegardée pour tous les personnages. Les anciennes sauvegardes v1 sans ce champ restent lisibles : orientation sud par défaut, déduite de la cible d'une attaque/extraction en cours ou de la garde si présente. Aucun changement de version de format requis pour cet ajout optionnel.
