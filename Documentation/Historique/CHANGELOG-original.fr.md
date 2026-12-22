# Changelog

Toutes les modifications notables du dépôt `GSEVS-GalacticShrine-Notifications` doivent être documentées dans ce fichier.

Format inspiré de [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/).
Ce projet utilise une logique de versionnement alignée sur les versions d'assembly du projet `.csproj`.

---

## [1.0.0.7] - 2026-07-04

### Résumé

Cette version initialise le moteur de notifications indépendant de l’interface graphique. Elle définit les modèles, options, résultats, templates et contrats de service.

### Dépôt

- Projet `GalacticShrine.Notifications` : dépôt `GSEVS-GalacticShrine-Notifications`.
- Modèle cible : une DLL = un dépôt GitHub dédié.

### Dépendances projet

- `GalacticShrine`

### Ajouté

- Ajout de `GestionnaireNotification`.
- Ajout des options de notification et options sonores.
- Ajout des résultats et templates de notification.
- Ajout des templates couleurs et images.
- Ajout du contrat `IServiceNotification`.
- Ajout des énumérations de type, style, position, son et mode de template.

### Notes

- Première entrée de changelog créée à partir de l’état réel de l’archive récente.
- Les changements antérieurs éventuels ne sont pas détaillés dans ce dépôt.
