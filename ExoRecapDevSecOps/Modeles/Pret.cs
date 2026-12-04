namespace BiblioTech.Memoire.Modeles;

public class Pret
{
    public int Id { get; set; }
    public int LivreId { get; set; }
    public int MembreId { get; set; }
    public DateTime DateEmprunt { get; set; }

    /// <summary>Null tant que le livre n'est pas rendu (comme la colonne NULL en base).</summary>
    public DateTime? DateRetour { get; set; }
}
