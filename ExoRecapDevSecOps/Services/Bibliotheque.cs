using BiblioTech.Memoire.Modeles;

namespace BiblioTech.Memoire.Services;

/// <summary>
/// Étape 2 : la bibliothèque garde ses données en mémoire.
/// Les listes sont privées : tout passe par les méthodes publiques,
/// qui appliquent les règles que la base appliquait à l'étape 1.
/// </summary>
public class Bibliotheque : IBibliotheque
{
    private readonly List<Livre> _livres =
    [
        new Livre { Id = 1, Titre = "Les Misérables", Auteur = "Victor Hugo", Annee = 1862 },
        new Livre { Id = 2, Titre = "Maigret tend un piège", Auteur = "Georges Simenon", Annee = 1955 },
        new Livre { Id = 3, Titre = "Stupeur et tremblements", Auteur = "Amélie Nothomb", Annee = 1999 },
        new Livre { Id = 4, Titre = "Fondation", Auteur = "Isaac Asimov", Annee = 1951 },
        new Livre { Id = 5, Titre = "Le Petit Prince", Auteur = "Antoine de Saint-Exupéry", Annee = 1943 },
    ];

    private readonly List<Membre> _membres =
    [
        new Membre { Id = 1, Nom = "Alice", Email = "alice@mail.be" },
        new Membre { Id = 2, Nom = "Bob", Email = "bob@mail.be" },
        new Membre { Id = 3, Nom = "Chloé", Email = "chloe@mail.be" },
    ];

    private readonly List<Pret> _prets =
    [
        new Pret { Id = 1, LivreId = 1, MembreId = 1, DateEmprunt = new DateTime(2026, 11, 2), DateRetour = new DateTime(2026, 11, 20) },
        new Pret { Id = 2, LivreId = 2, MembreId = 1, DateEmprunt = new DateTime(2026, 11, 25) },
        new Pret { Id = 3, LivreId = 4, MembreId = 2, DateEmprunt = new DateTime(2026, 11, 10) },
    ];

    public List<LivreStatut> ListerLivres()
    {
        return _livres
            .Select(livre => new LivreStatut(livre, EstDisponible(livre.Id)))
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

        int id = ProchainId(_livres.Select(l => l.Id));
        _livres.Add(new Livre { Id = id, Titre = titre.Trim(), Auteur = auteur.Trim(), Annee = annee });
        return id;
    }

    public void Emprunter(int livreId, int membreId)
    {
        // Ce que faisaient les clés étrangères en base
        if (!_livres.Any(l => l.Id == livreId))
        {
            throw new ArgumentException($"Livre {livreId} inconnu");
        }

        if (!_membres.Any(m => m.Id == membreId))
        {
            throw new ArgumentException($"Membre {membreId} inconnu");
        }

        if (!EstDisponible(livreId))
        {
            throw new InvalidOperationException("Livre déjà emprunté");
        }

        _prets.Add(new Pret
        {
            Id = ProchainId(_prets.Select(p => p.Id)),
            LivreId = livreId,
            MembreId = membreId,
            DateEmprunt = DateTime.Today,
        });
    }

    public void Rendre(int livreId)
    {
        Pret? pret = _prets.FirstOrDefault(p => p.LivreId == livreId && p.DateRetour == null);
        if (pret == null)
        {
            throw new InvalidOperationException("Aucun prêt en cours pour ce livre");
        }

        // Pret est un type référence : on modifie l'objet qui est dans la liste.
        pret.DateRetour = DateTime.Today;
    }

    public List<PretEnCours> PretsEnCours()
    {
        return _prets
            .Where(p => p.DateRetour == null)
            .Select(p => new PretEnCours(
                _membres.First(m => m.Id == p.MembreId).Nom,
                _livres.First(l => l.Id == p.LivreId).Titre,
                p.DateEmprunt))
            .ToList();
    }

    private bool EstDisponible(int livreId)
    {
        return !_prets.Any(p => p.LivreId == livreId && p.DateRetour == null);
    }

    /// <summary>Simule l'IDENTITY de SQL Server.</summary>
    private static int ProchainId(IEnumerable<int> ids)
    {
        return ids.DefaultIfEmpty(0).Max() + 1;
    }
}
