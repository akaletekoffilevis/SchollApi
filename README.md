# SchollApi

API ASP.NET Core (.NET 9) pour la gestion scolaire (cours).

## Endpoints

| Méthode | Route | Description |
|---------|-------|-------------|
| `GET`    | `/api/courses`   | Liste tous les cours |
| `GET`    | `/api/courses/{id}` | Détail d'un cours |
| `POST`   | `/api/courses`   | Créer un cours |
| `PUT`    | `/api/courses/{id}` | Modifier un cours |
| `DELETE` | `/api/courses/{id}` | Supprimer un cours |

## Prérequis

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

## Utilisation

```bash
dotnet run
```

## Base de données

SQLite via EF Core (fichier `Scholl.db`, créé automatiquement).

### Appliquer les migrations

```bash
dotnet ef migrations add Init
dotnet ef database update
```

## Structure

```
├── Program.cs
├── Controllers/CoursesController.cs
├── Models/
│   ├── Course.cs
│   └── SchoolApiContext.cs
└── appsettings.json
```
