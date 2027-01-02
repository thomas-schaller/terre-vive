# ADR-0009 — Snapshot versionné et état aléatoire explicite
Date : 2 janvier 2027  
Statut : choix technique expérimental P12 (à réévaluer avant stabilisation des sauvegardes).

## Contexte
Restituer l'état métier complet de la tranche jouable, y compris actions en cours, cellules générées et progression des PNJ, sans écoulement du temps hors jeu. Domaine indépendant du format et du stockage.

## Décision de réalisation
DTO domaine/application sans MonoGame ; port ISaveStore, adaptateur local JSON versionné, emplacement rapide, trois manuels et un automatique. Remplacement du fichier via temporaire dans le même dossier ; validation/reconstruction avant remplacement de la session. Pas de stockage externe. RNG SplitMix64 à état explicite pour terrain et décisions (ne pas dépendre de l'état privé de System.Random). Conserver le tick, la phase fractionnaire, les files et échéances ; reconstruire les systèmes avec les mêmes fréquences et ordre.

## Conséquences
Séquence générée pour une graine différente de P6/P11. Sauvegardes P12 compatibles uniquement avec leur version ; migration explicite lors d'un changement de schéma. Écriture synchrone simple mais risque de pause pour un très grand monde ; aucun rattrapage. Préserver l'ancienne sauvegarde si l'écriture échoue. Durabilité contre coupure électrique non garantie. Réévaluer selon taille/temps, migrations, persistance distribuée. Voir [P12–P13](../architecture/prototype-p12-p13.md).
