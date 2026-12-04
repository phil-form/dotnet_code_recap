using BiblioTech.Memoire.Modeles;

namespace BiblioTech.Memoire.Services;

/// <summary>
/// Ce que le menu attend d'une bibliothèque, quelle que soit la façon de stocker
/// les données (en mémoire, en base avec ADO.NET, ...).
/// </summary>
public interface IBibliotheque
{
    List<LivreStatut> ListerLivres();

    int AjouterLivre(string titre, string auteur, int annee);

    void Emprunter(int livreId, int membreId);

    void Rendre(int livreId);

    List<PretEnCours> PretsEnCours();
}
