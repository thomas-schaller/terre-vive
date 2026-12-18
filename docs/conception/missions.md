# Missions dynamiques

## Proposition
Les missions résultent de besoins du monde, pas seulement d'un tirage aléatoire.
Exemples : déficit alimentaire → livraison ; danger routier → escorte ; brigands → protection ; découverte → exploration ; manque de logement → matériaux.
Une mission possède commanditaire, motivation, cible, critères, récompense, état et éventuellement échéance.
Cycle proposé : ouverte, acceptée, accomplie, échouée, annulée/obsolète.
Un PNJ peut accomplir la mission ; un changement du monde peut la rendre obsolète. Vérifier les conditions lors de l'acceptation et de la résolution.
Les missions et dialogues doivent refléter les besoins réels.
## À valider
Exclusivité, concurrence, récompenses, information du joueur et génération de textes.

## Échelle de jeu, traits et finalité de la simulation — décisions validées
- Pour le moment, une seule échelle jouable : celle de l'individu, en 2D vue de dessus. Le personnage parcourt physiquement le monde continu ; pas de déplacement abstrait ou automatique sur une carte du monde dans le prototype. La carte sert à localiser le joueur et s'orienter, non à déplacer son personnage. La génération locale à la demande reste déclenchable par joueur et PNJ conformément aux décisions antérieures. Le chargement/rendu local ne signifie pas effacement du monde ni persistance limitée aux constructions du joueur.
- La simulation sert trois finalités : évolution organique du monde où évolue le joueur ; quêtes reliées par un fil rouge ; aventures personnalisées. Prioriser les effets perceptibles et le gameplay d'action plutôt que la simulation exhaustive ou la gestion obligatoire.
- Boucle de gameplay validée : explorer → rencontrer → combattre ou interagir → récupérer → s'équiper → progresser → explorer. Le monde évolue parallèlement ; le joueur peut intervenir sans devoir administrer une communauté.
- Traits de personnalité binaires : présents ou absents, uniquement pour les PNJ ; le joueur n'en possède pas. Pas de jauge de trait. Catalogue exact, effets, attribution et évolution éventuelle restent à préciser.
- La persuasion remplace le leadership et constitue une compétence (0–100, progression par pratique, joueur et PNJ), non une caractéristique ou un trait. Elle conserve le rôle précédemment validé dans les successions. Modalités précises des interactions sociales à définir.
- Restent ouverts : taille du monde, densité des points d'intérêt, vitesse, distance et durée des trajets, zoom, découverte/cartographie, stratégie de simulation hors écran, mécanismes de fil rouge et personnalisation, phasage exact des prototypes. Ne pas imposer de voyage rapide, carte stratégique interactive ou simulation globale détaillée sans validation.

## Priorités de conception — complément validé
Ordre des prochains sujets : combat, équipement et progression, intrigues et quêtes émergentes. Persuasion est le nom retenu de la seizième compétence, anciennement leadership ; conserver son rôle de sélection des chefs. Prioriser le gameplay Action-RPG et les trois finalités de la simulation. Les mécanismes de combat, les paramètres de déplacement, les niveaux de simulation et les algorithmes narratifs ne sont pas encore arrêtés.

## Intrigues et quêtes émergentes — 18 règles validées
Les intrigues peuvent naître des événements de simulation, exister et évoluer sans intervention du joueur, coexister, générer plusieurs quêtes, concerner plusieurs communautés, se rejoindre, se terminer sans joueur et être résolues par des PNJ. Une quête peut devenir obsolète à la suite d'un événement, être refusée ou abandonnée, et avoir plusieurs solutions. Une intrigue peut rester inconnue du joueur ; celui-ci peut y intervenir sans accepter de quête et ses actions peuvent engendrer de nouvelles intrigues. Une intrigue peut être personnelle à un personnage ; un personnage hostile peut proposer une quête ; plusieurs dénouements sont possibles. Distinguer événement (fait), intrigue (situation évolutive) et quête (objectif proposé). Les transitions exactes, conditions de résolution, mécanismes de personnalisation et stratégie technique de génération restent à définir. Prioriser un prototype narratif simple au service de l'Action-RPG.

## Modèles narratifs et connaissance — décisions validées
Les intrigues possèdent un cycle de vie (créée, active, en sommeil, résolue, abandonnée) et un historique des intrigues terminées. Elles sont générées à partir de modèles réutilisables, avec participants et lieux réels du monde, événements, objectifs, quêtes et dénouements. Mort d'un participant ou destruction d'un lieu peuvent modifier l'intrigue ; participants ajoutables et retirables, objectifs évolutifs. Le joueur ne connaît pas automatiquement les intrigues, découvre les informations par interaction et son journal ne contient que les informations connues. Intrigues du monde ou personnelles ; une intrigue terminée peut en engendrer une autre ; une intrigue peut se terminer sans quête proposée. Prototype sans LLM. Catalogue de modèles retenu comme base de conception : disparition, enlèvement, vol, vengeance, conflit territorial, pénurie, menace, rivalité, succession, exploration, protection, reconstruction, fondation, trahison, sauvetage. Ce catalogue ne constitue pas un engagement à tout implémenter dans le prototype. Les transitions exactes, déclencheurs, mécanismes de connaissance et sélection des modèles restent à préciser.

## Communication — orientation validée
Retenir une approche par intention et sujet pour les premières versions, extensible ultérieurement vers un langage naturel contrôlé (CNL). Ne pas imposer de constructeur grammatical au prototype. Séparer la sémantique du message de sa formulation textuelle ; conserver l'absence de LLM dans le prototype. Modèle intention, sujet, paramètres et destinataire proposé ; représentation commune joueur/PNJ, catalogue d'intentions et sujets, règles de résolution, formulation et interface restent à valider dans le détail. Les propositions antérieures sur relations, connaissances et dialogues ne sont pas globalement validées par cette seule décision.
