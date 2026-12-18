# Simulation du monde

## Exigences
Autonomie et effets visibles du joueur sans centralité systématique.

## Décision validée
Le monde ne progresse pas lorsque le jeu est fermé. La reprise restaure l'état et le temps sauvegardés sans rattrapage du temps réel.

Rapport temporel : 1 minute réelle = 1 heure virtuelle (facteur 60), soit 24 minutes réelles pour une journée virtuelle de 24 heures. Pas de mécanique d'accélération du temps pour le joueur. Pas de besoin de sommeil obligatoire pour le joueur ; les PNJ ont besoin de dormir.

Cycle jour/nuit en V1, avec des populations présentes et des comportements différents selon l'heure. Calendrier complet, saisons, années et vieillissement reportés à une évolution ultérieure ; un compteur de jours et d'heures suffit comme piste pour la V1.

En solo, consultation de l'inventaire, de la carte et dialogues mettent toute la simulation en pause, sans progression de l'horloge ni rattrapage à la reprise. Sommeil des PNJ : durée moyenne cible de 8 heures virtuelles, horaires variables et chronotype diurne/nocturne. Jauge d'énergie décroissante à l'éveil, consommation accrue pendant la période défavorable au chronotype, récupération pendant le sommeil ; coefficients et seuils à valider.

Cycle quotidien validé : lever du soleil à 7 h, coucher à 19 h ; jour de 7 h à 19 h, nuit de 19 h à 7 h. Les autres besoins des PNJ seront étudiés progressivement.

## Propositions
Horloge de simulation distincte du rendu. Pas de temps explicites par système : décisions locales fréquentes, économie quotidienne, démographie et végétation plus lentes.
Appliquer les mêmes règles aux commandes du joueur et des PNJ, sauf asymétries explicitement validées (notamment le besoin de sommeil).
Événements significatifs : identifiant, date, lieu, acteurs, entités affectées, changements et causes connues.
Exemple : menace supprimée → sécurité accrue → échanges possibles → migration si logement et nourriture disponibles.
Limiter les effets boule de neige par des coûts de croissance, contraintes logistiques, épuisement des ressources et rivalités.
Simulation à plusieurs niveaux de détail : local détaillé, distant agrégé ; réconcilier les états sans créer de ressources ou de personnages en double.
Utiliser une graine aléatoire et un ordre de traitement stable pour les tests reproductibles.

## Validation proposée
Comparer des simulations issues du même état : joueur inactif, intervention du joueur, intervention autonome d'un PNJ. Vérifier les chaînes causales, invariants et transformations visibles.
## Questions ouvertes
Cadence des systèmes, transition lumineuse, paramètres de sommeil, politique de pause multijoueur, règles chiffrées, résolution des combats distants, conservation de l'historique.

## Objectifs, tâches, autonomie et logistique — décisions validées
- Trois niveaux de décision : faction (objectifs stratégiques), communauté (objectifs économiques et organisationnels), personnage (actions concrètes). Un objectif peut générer plusieurs tâches, une tâche plusieurs actions ; ce découpage ne prescrit pas une architecture IA.
- Une communauté peut poursuivre plusieurs objectifs simultanément, les prioriser et les abandonner. Les tâches peuvent avoir des dépendances et une priorité.
- Plusieurs personnages peuvent participer à une même tâche. Un personnage peut avoir plusieurs tâches attribuées mais n'en exécute qu'une à la fois. Une tâche peut être interrompue, reprise par un autre personnage, annulée, échouer ou être réattribuée après échec. Un personnage extérieur peut accepter une tâche.
- États de tâche retenus : PENDING (en attente), BLOCKED (prérequis manquants), ASSIGNED (attribuée), IN_PROGRESS (en cours), SUSPENDED (interrompue), COMPLETED (réussie), FAILED (échouée), CANCELLED (annulée). Modalités exactes des transitions et du suivi des contributions multiples à préciser.
- Le personnage peut interrompre une tâche pour satisfaire un besoin ou fuir un danger, abandonner une tâche acceptée, choisir parmi les tâches proposées, demander de l'aide et refuser une tâche dangereuse. La communauté peut retirer une tâche à un personnage et connaître la progression de ses tâches. La rémunération peut influencer l'acceptation. Les changements de situation peuvent entraîner une réévaluation. L'initiative individuelle reste autorisée.
- Tout personnage peut transporter des ressources sans compétence spécifique. Le poids transporté influence la vitesse de déplacement et la consommation d'endurance. Une livraison peut nécessiter plusieurs allers-retours, plusieurs participants, être interrompue ; le chargement peut être temporairement déposé au sol. La communauté peut créer des tâches exclusivement dédiées au transport. La distance intervient dans le choix d'un fournisseur ou coffre.
- Restent ouverts : calcul des priorités, arbitrage des besoins et engagements, attribution et réattribution, persistance de la progression, gestion des réservations lors des transitions, rémunération partielle, coefficients de charge, sélection des itinéraires et architecture IA. Les règles générales des caravanes sont validées dans la section dédiée ; leurs modalités détaillées restent à préciser. Ne pas introduire de téléportation de ressources.

## Caravanes — décisions validées pour le moment
- Une caravane est un groupe mobile organisé, rattaché à une seule communauté, pouvant se déplacer à pied en V1. Elle possède un chef ; le leadership intervient dans son choix et sa succession. Un seul membre suffit ; une communauté peut avoir plusieurs caravanes ; un personnage appartient au plus à une caravane. Entrées et sorties en cours de déplacement autorisées, recrutement de personnages extérieurs et membres de factions différentes possibles. La faction de la caravane est dérivée de sa communauté.
- Missions possibles : commerce, approvisionnement, livraison, exploration, expédition militaire, assistance, fondation d'une nouvelle communauté. Une caravane peut changer ou annuler sa mission, avoir plusieurs destinations successives, retourner à sa communauté, attaquer une autre caravane ou aider une autre communauté.
- Pas d'inventaire physique propre à la caravane. Capacité calculée à partir des capacités des membres ; marchandises transportées dans leurs inventaires, redistribution, abandon et collecte en route autorisés. La vitesse collective dépend du membre le plus lent. Chariots éventuels après la V1, non exigés.
- Chaque membre occupe sa propre cellule et conserve ses besoins, compétences et inventaire. Les membres cherchent à rester groupés mais peuvent s'éloigner temporairement. Arrêts pour sommeil, campement temporaire (ne constituant pas une communauté), adaptation de l'itinéraire aux dangers, passage en territoire tiers selon les relations diplomatiques, fuite et défense autorisés.
- Mort du chef : désignation d'un successeur avec leadership comme critère. Caravane sans membre ou dont la communauté disparaît : dissolution ; survivants conservent leurs inventaires et retrouvent leur autonomie individuelle. Fin de mission : pas de dissolution automatique ; une caravane persistante peut recevoir de nouvelles missions.
- Restent ouverts : choix exact du chef et départage, création et dissolution volontaires, modalités de fondation d'une communauté par une caravane et rattachement après fondation, décisions collectives, cohésion et regroupement, gestion des absences, répartition de la cargaison, itinéraires et droits de passage, campements et coordination du combat. Aucun algorithme ni paramètre chiffré n'est validé.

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
