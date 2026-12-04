namespace BiblioTech.Memoire.Modeles;

public class Pret
{
    public int Id { get; set; }
    public int LivreId { get; set; }
    public int MembreId { get; set; }
    public DateTime DateEmprunt { get; set; }

    /// <summary>Null tant que le livre n'est pas rendu (comme la colonne NULL en base).</summary>
    public DateTime? DateRetour { get; set; }

    // Étape 4 - Propriétés de navigation : EF Core en fait des jointures.
    // "= null!" : EF Core les remplit lui-même quand on les demande dans une requête.
    public Livre Livre { get; set; } = null!;
    public Membre Membre { get; set; } = null!;
}
