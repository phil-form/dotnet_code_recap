using BiblioTech.Memoire.Data;
using BiblioTech.Memoire.Modeles;
using Microsoft.EntityFrameworkCore;

namespace BiblioTech.Memoire.Services;

/// <summary>
/// Étape 4 : mêmes méthodes publiques que les versions en mémoire et ADO.NET,
/// mais les requêtes sont écrites en LINQ et traduites en SQL par EF Core.
/// Un contexte court par opération : ouvert, utilisé, libéré (using).
/// </summary>
public class BibliothequeEf : IBibliotheque
{
    private readonly string _connectionString;

    public BibliothequeEf(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<LivreStatut> ListerLivres()
    {
        using BiblioContext db = new BiblioContext(_connectionString);

        // Le Any() dans le Select devient un CASE WHEN EXISTS en SQL.
        return db.Livres
            .AsNoTracking()
            .OrderBy(l => l.Id)
            .Select(l => new LivreStatut(
                l,
                !db.Prets.Any(p => p.LivreId == l.Id && p.DateRetour == null)))
            .ToList();
    }

    public int AjouterLivre(string titre, string auteur, int annee)
    {
        if (string.IsNullOrWhiteSpace(titre) || string.IsNullOrWhiteSpace(auteur))
        {
            throw new ArgumentException("Titre et auteur obligatoires");
        }

        if (annee > DateTime.Today.Year)
        {
            throw new ArgumentException("Année dans le futur");
        }

        using BiblioContext db = new BiblioContext(_connectionString);

        Livre livre = new Livre { Titre = titre.Trim(), Auteur = auteur.Trim(), Annee = annee };
        db.Livres.Add(livre);
        db.SaveChanges();

        // EF Core remplit l'Id après l'INSERT.
        return livre.Id;
    }

    public void Emprunter(int livreId, int membreId)
    {
        using BiblioContext db = new BiblioContext(_connectionString);

        if (!db.Livres.Any(l => l.Id == livreId))
        {
            throw new ArgumentException($"Livre {livreId} inconnu");
        }

        if (!db.Membres.Any(m => m.Id == membreId))
        {
            throw new ArgumentException($"Membre {membreId} inconnu");
        }

        if (db.Prets.Any(p => p.LivreId == livreId && p.DateRetour == null))
        {
            throw new InvalidOperationException("Livre déjà emprunté");
        }

        db.Prets.Add(new Pret { LivreId = livreId, MembreId = membreId, DateEmprunt = DateTime.Today });
        db.SaveChanges();
    }

    public void Rendre(int livreId)
    {
        using BiblioContext db = new BiblioContext(_connectionString);

        Pret? pret = db.Prets.FirstOrDefault(p => p.LivreId == livreId && p.DateRetour == null);
        if (pret == null)
        {
            throw new InvalidOperationException("Aucun prêt en cours pour ce livre");
        }

        // Pas besoin d'Update() : le contexte suit l'objet chargé et détecte la modification.
        pret.DateRetour = DateTime.Today;
        db.SaveChanges();
    }

    public List<PretEnCours> PretsEnCours()
    {
        using BiblioContext db = new BiblioContext(_connectionString);

        // Dans un Select, les navigations (p.Membre, p.Livre) deviennent des jointures.
        return db.Prets
            .AsNoTracking()
            .Where(p => p.DateRetour == null)
            .OrderBy(p => p.DateEmprunt)
            .Select(p => new PretEnCours(p.Membre.Nom, p.Livre.Titre, p.DateEmprunt))
            .ToList();
    }

    /// <summary>
    /// Étape 4B : les catégories avec leurs livres.
    /// On charge des objets entiers (pas un Select), donc Include est nécessaire
    /// pour que EF Core remplisse la liste Livres de chaque catégorie.
    /// </summary>
    public List<Categorie> LivresParCategorie()
    {
        using BiblioContext db = new BiblioContext(_connectionString);

        return db.Categories
            .AsNoTracking()
            .Include(c => c.Livres.OrderBy(l => l.Titre))
            .OrderBy(c => c.Nom)
            .ToList();
    }
}
