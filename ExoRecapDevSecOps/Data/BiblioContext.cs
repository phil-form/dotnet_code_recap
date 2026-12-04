using BiblioTech.Memoire.Modeles;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Memoire.Data;

/// <summary>
/// Étape 4 : EF Core reprend la base de l'étape 1 (Livre, Membre, Pret),
/// puis l'étape 4B ajoute la table Categorie.
/// Code First : ce modèle génère la base via les migrations (dotnet ef).
/// </summary>
public class BiblioContext : DbContext
{
    private readonly string _connectionString;

    public BiblioContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<Livre> Livres { get; set; }
    public DbSet<Membre> Membres { get; set; }
    public DbSet<Pret> Prets { get; set; }
    public DbSet<Categorie> Categories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(_connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigurerSchema(modelBuilder);
        AjouterDonneesDeDepart(modelBuilder);
    }

    /// <summary>Les contraintes écrites à la main à l'étape 1.</summary>
    private static void ConfigurerSchema(ModelBuilder modelBuilder)
    {
        // Les string non nullables (string et pas string?) deviennent déjà NOT NULL.
        modelBuilder.Entity<Livre>().Property(l => l.Titre).IsRequired().HasMaxLength(200);
        modelBuilder.Entity<Livre>().Property(l => l.Auteur).IsRequired().HasMaxLength(100);

        modelBuilder.Entity<Membre>().Property(m => m.Nom).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<Membre>().Property(m => m.Email).IsRequired().HasMaxLength(150);
        modelBuilder.Entity<Membre>().HasIndex(m => m.Email).IsUnique();

        // DATE et pas DATETIME2 : comme à l'étape 1, on ne garde pas l'heure.
        modelBuilder.Entity<Pret>().Property(p => p.DateEmprunt).HasColumnType("date");
        modelBuilder.Entity<Pret>().Property(p => p.DateRetour).HasColumnType("date");

        // Étape 4B
        modelBuilder.Entity<Categorie>().Property(c => c.Nom).IsRequired().HasMaxLength(50);
        modelBuilder.Entity<Categorie>().HasIndex(c => c.Nom).IsUnique();
    }

    /// <summary>Les mêmes données qu'à l'étape 1, insérées par la migration.</summary>
    private static void AjouterDonneesDeDepart(ModelBuilder modelBuilder)
    {
        // Étape 4B
        modelBuilder.Entity<Categorie>().HasData(
            new Categorie { Id = 1, Nom = "Roman" },
            new Categorie { Id = 2, Nom = "Policier" },
            new Categorie { Id = 3, Nom = "Science-fiction" });

        modelBuilder.Entity<Livre>().HasData(
            new Livre { Id = 1, Titre = "Les Misérables", Auteur = "Victor Hugo", Annee = 1862, CategorieId = 1 },
            new Livre { Id = 2, Titre = "Maigret tend un piège", Auteur = "Georges Simenon", Annee = 1955, CategorieId = 2 },
            new Livre { Id = 3, Titre = "Stupeur et tremblements", Auteur = "Amélie Nothomb", Annee = 1999, CategorieId = 1 },
            new Livre { Id = 4, Titre = "Fondation", Auteur = "Isaac Asimov", Annee = 1951, CategorieId = 3 },
            new Livre { Id = 5, Titre = "Le Petit Prince", Auteur = "Antoine de Saint-Exupéry", Annee = 1943, CategorieId = 1 });

        modelBuilder.Entity<Membre>().HasData(
            new Membre { Id = 1, Nom = "Alice", Email = "alice@mail.be" },
            new Membre { Id = 2, Nom = "Bob", Email = "bob@mail.be" },
            new Membre { Id = 3, Nom = "Chloé", Email = "chloe@mail.be" });

        modelBuilder.Entity<Pret>().HasData(
            new Pret { Id = 1, LivreId = 1, MembreId = 1, DateEmprunt = new DateTime(2026, 11, 2), DateRetour = new DateTime(2026, 11, 20) },
            new Pret { Id = 2, LivreId = 2, MembreId = 1, DateEmprunt = new DateTime(2026, 11, 25) },
            new Pret { Id = 3, LivreId = 4, MembreId = 2, DateEmprunt = new DateTime(2026, 11, 10) });
    }
}
