namespace BiblioTech.Memoire.Modeles;

/// <summary>Étape 4B : la table ajoutée par la migration AjoutCategorie.</summary>
public class Categorie
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";

    // Navigation inverse : les livres de cette catégorie.
    public List<Livre> Livres { get; set; } = new List<Livre>();
}
