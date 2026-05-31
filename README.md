# SchollApi

API pour la gestion scolaire.

## Description

Ce projet est une API ASP.NET Core conçue pour gérer les opérations liées à la scolarité, incluant la gestion des étudiants, des cours, des notes, etc.

## Structure du projet

- `Controllers/` - Les contrôleurs API
- `Models/` - Les modèles de données
- `Program.cs` - Point d'entrée de l'application
- `appsettings.json` - Configuration de l'application

## Prérequis

- .NET 6.0 SDK ou supérieur
- Une base de données (à configurer dans appsettings.json)

## Installation

1. Clonez le dépôt :
   ```bash
   git clone https://github.com/<votre-utilisateur>/<votre-repo>.git
   ```
2. Restaurez les dépendances :
   ```bash
   dotnet restore
   ```
3. Configurez la chaîne de connexion dans `appsettings.json`
4. Appliquez les migrations (si utilisant Entity Framework) :
   ```bash
   dotnet ef database update
   ```
5. Lancez l'application :
   ```bash
   dotnet run
   ```

## Utilisation

L'API sera accessible à l'adresse `https://localhost:5001` (ou `http://localhost:5000` selon la configuration).

## Contribuer

Les contributions sont les bienvenues ! Veuillez ouvrir une issue ou soumettre une pull request.

## Licence

Ce projet est sous licence MIT.