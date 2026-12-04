namespace BiblioTech.Memoire.Modeles;

public class Livre
{
    public int Id { get; set; }
    public string Titre { get; set; } = "";
    public string Auteur { get; set; } = "";
    public int Annee { get; set; }

    // Étape 4B : facultatif (int?), car des livres existent déjà quand la colonne est ajoutée.
    public int? CategorieId { get; set; }
    public Categorie? Categorie { get; set; }
}
