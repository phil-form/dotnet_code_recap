# ExoRecapDevSecOps – BiblioTech

## Démarrer

```bash
docker compose up -d                        # SQL Server
dotnet tool restore                         # installe dotnet-ef (version fixée dans .config/)
cd ExoRecapDevSecOps
dotnet tool run dotnet-ef database update   # crée la base BiblioEf (migrations Init + AjoutCategorie)
dotnet run
```

Les chaînes de connexion sont écrites en dur dans `Program.cs` et `Data/BiblioContextFactory.cs`
pour simplifier l'exercice. En vrai, jamais de mot de passe dans le code.

## Changer d'étape

Seule la première instruction de `Program.cs` change :

```csharp
IBibliotheque biblio = new Bibliotheque();                // étape 2 : en mémoire
IBibliotheque biblio = new BibliothequeAdo("...Biblio...");   // étape 3 : ADO.NET
IBibliotheque biblio = new BibliothequeEf("...BiblioEf...");  // étape 4 : EF Core
```

L'option 6 (livres par catégorie) n'existe qu'avec EF Core.
