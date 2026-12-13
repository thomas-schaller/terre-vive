# Monde et communautés

## Exigences
Un village menacé peut décliner et perdre ses habitants ; les brigands peuvent prospérer ou être repoussés par d'autres héros. Un village prospère peut devenir une ville.

## Décision validée
Un camp de brigands et un village agricole reposent sur le même modèle de communauté. Leur faction les distingue ; population, ressources, bâtiments et état peuvent naturellement différer sans créer de sous-types métier spécifiques.

## Modèle proposé
Communauté : population, stocks, sécurité, moral, richesse, logement, territoire, faction.
Le type de développement (camp, village, ville) peut découler de l'organisation et de l'état.
Transitions possibles : camp, hameau, village, bourg, ville ; déclin, abandon, ruines, recolonisation.
Les seuils ne suffisent pas seuls : capacité, besoins satisfaits et durée de stabilité comptent.
Les factions possèdent objectifs, relations, ressources et coûts de contrôle territorial.

## Factions : propositions à valider
Une faction pourrait définir des préférences comportementales (agriculture, commerce, pillage, défense, exploration, conquête) qui pondèrent les décisions, sans imposer chaque action. Les communautés et personnages gardent leurs contraintes propres. Exemple : une faction de brigands favorise le pillage mais peut produire et commercer ; une faction agricole privilégie production et commerce mais peut se défendre.
Une relation d'hostilité permanente entre certaines factions pourrait imposer un état de guerre non négociable, distinct d'une relation diplomatique évolutive. La guerre n'implique pas une attaque permanente : capacité, distance, risque et objectifs restent déterminants. Symétrie, changement de faction, exceptions, neutralité et traitement des civils à définir.
Modèle candidat : Community(factionId, population, stocks, territoire...), Faction(behaviorPreferences, permanentEnemies...), relation diplomatique séparée. Aucun profil ni ennemi concret validé.

## À valider
Carte finie ou procédurale, géographie, factions, démographie, migrations et échelle des communautés.
