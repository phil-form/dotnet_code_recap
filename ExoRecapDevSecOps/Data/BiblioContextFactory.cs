using Microsoft.EntityFrameworkCore.Design;

namespace BiblioTech.Memoire.Data;

/// <summary>
/// Utilisée uniquement par l'outil dotnet ef (migrations add, database update)
/// pour savoir comment créer le contexte et sur quelle base travailler.
/// </summary>
public class BiblioContextFactory : IDesignTimeDbContextFactory<BiblioContext>
{
    public BiblioContext CreateDbContext(string[] args)
    {
        // Chaîne de connexion en dur pour l'exercice : en vrai, jamais de mot de passe dans le code.
        return new BiblioContext("Server=localhost,1433;Database=BiblioEf;User Id=sa;Password=Dev_Passw0rd!;TrustServerCertificate=True");
    }
}
