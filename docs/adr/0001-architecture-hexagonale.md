# ADR-0001 — Architecture hexagonale

Date : 2026-12-13
Statut : accepté

Contexte : simulation autonome testable indépendamment de Godot.
Décision : architecture hexagonale, cœur métier et cas d'utilisation séparés des adaptateurs techniques par des ports.
Conséquences : tests sans rendu, adaptateurs remplaçables ; coût de séparation à maîtriser. Structure et langage à définir. Réexaminer les frontières si elles entravent la simplicité sans apporter de testabilité.
