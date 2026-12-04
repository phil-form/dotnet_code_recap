namespace BiblioTech.Memoire.Modeles;

/// <summary>Un livre et son statut, tel que le menu l'affiche.</summary>
public record LivreStatut(Livre Livre, bool Disponible);

/// <summary>Un prêt en cours, tel que le menu l'affiche.</summary>
public record PretEnCours(string Membre, string Titre, DateTime DateEmprunt);
