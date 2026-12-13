# Monde et communautés

## Exigences
Un village menacé peut décliner et perdre ses habitants ; les brigands peuvent prospérer ou être repoussés par d'autres héros. Un village prospère peut devenir une ville.

## Décision validée
Un camp de brigands et un village agricole reposent sur le même modèle de communauté. Leur faction les distingue ; population, ressources, bâtiments et état peuvent naturellement différer sans créer de sous-types métier spécifiques.

## Appartenance et gouvernance — décisions validées le 14 décembre 2026
Une faction peut regrouper plusieurs communautés, mais chaque communauté appartient à exactement une faction. Chaque personnage appartient également à exactement une faction. Aucune communauté ni aucun personnage ne peut rester sans faction : en cas de perte d'appartenance sans rattachement direct à une autre faction, une nouvelle faction est créée. Changement, création et destruction de factions possibles. Chaque faction a un chef. Une faction sans communauté (par exemple un personnage indépendant) est compatible avec ces règles.

## Modèle proposé
Communauté : population, stocks, sécurité, moral, richesse, logement, territoire, faction.
Le type de développement (camp, village, ville) peut découler de l'organisation et de l'état.
Transitions possibles : camp, hameau, village, bourg, ville ; déclin, abandon, ruines, recolonisation.
Les seuils ne suffisent pas seuls : capacité, besoins satisfaits et durée de stabilité comptent.
Les factions possèdent objectifs, relations, ressources et coûts de contrôle territorial.

## Factions : propositions à valider
Une faction pourrait définir des préférences comportementales (agriculture, commerce, pillage, défense, exploration, conquête) qui pondèrent les décisions, sans imposer chaque action. Les communautés et personnages gardent leurs contraintes propres. Exemple : une faction de brigands favorise le pillage mais peut produire et commercer ; une faction agricole privilégie production et commerce mais peut se défendre.
Une relation d'hostilité permanente entre certaines factions pourrait imposer un état de guerre non négociable, distinct d'une relation diplomatique évolutive. La guerre n'implique pas une attaque permanente : capacité, distance, risque et objectifs restent déterminants. Symétrie, changement de faction, exceptions, neutralité et traitement des civils à définir.
Modèle candidat : Character(factionId, communityId facultatif...), Community(factionId, population, stocks, territoire...), Faction(leaderId, behaviorPreferences, permanentEnemies...), relation diplomatique séparée. Aucun profil ni ennemi concret validé.

## Gouvernance et cycle de vie : propositions à valider
Le chef pourrait orienter la stratégie et les objectifs collectifs ; les communautés et individus garderaient une autonomie opérationnelle. Une faction individuelle pourrait avoir son unique membre comme chef. Un changement d'appartenance doit être cohérent et atomique ; lors de la destruction d'une faction, créer/réaffecter les appartenances sans laisser de références invalides. La succession du chef, la désignation du chef fondateur, la répartition des survivants entre nouvelles factions, l'appartenance des habitants lors d'un changement de faction communautaire, la coexistence locale de factions différentes, les fusions et les conditions de destruction restent à définir. Aucun automatisme de transfert collectif n'est validé.

## À valider
Carte finie ou procédurale, géographie, factions, démographie, migrations et échelle des communautés.
