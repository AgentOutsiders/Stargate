# Stargate — gestionnaire de missions

Application de bureau réalisée dans un cadre pédagogique. Le sujet imposait l’univers de Stargate comme contexte narratif ; le projet porte surtout sur la gestion opérationnelle de missions fictives, et non sur la simulation de la série.

## Fonctionnalités

- Connexion à un espace d’administration.
- Création et consultation de missions associées à des planètes, avec dates, feuille de route et budget.
- Consultation des objectifs, de l’équipe, des dépenses et des paiements aux informateurs pour une mission.
- Saisie et suivi d’éléments liés aux missions : contacts, dépenses, captures, événements et journal.
- Écrans consacrés aux planètes et aux espèces, ainsi qu’un tableau de bord et des statistiques.

## Technologies

- C# et Windows Forms
- .NET Framework 4.7.2
- SQLite, avec `System.Data.SQLite`
- Vérification des mots de passe avec BCrypt

## Organisation

Le dépôt est réparti en plusieurs projets Visual Studio : connexion, création de mission, tableau de bord, détail de mission, données partagées et composants de saisie réutilisables.

## Lancement

Le projet cible Windows et .NET Framework 4.7.2. Ouvrir dans Visual Studio la solution ou le fichier `.csproj` du module à exécuter, puis restaurer ses dépendances. L’application utilise une base SQLite nommée `Stargate.db` via un chemin relatif ; elle doit être disponible depuis le répertoire de travail de l’application.
