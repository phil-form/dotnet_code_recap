using System.Data;
using BiblioTech.Memoire.Modeles;
using Microsoft.Data.SqlClient;

namespace BiblioTech.Memoire.Services;

/// <summary>
/// Étape 3 : mêmes méthodes publiques que la version en mémoire,
/// mais les données sont en base et lues avec ADO.NET.
/// Les requêtes sont celles écrites à l'étape 1.
/// Toutes les valeurs passent par des paramètres : jamais de concaténation.
/// </summary>
public class BibliothequeAdo : IBibliotheque
{
    private readonly string _connectionString;

    public BibliothequeAdo(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<LivreStatut> ListerLivres()
    {
        const string sql = """
            SELECT l.Id, l.Titre, l.Auteur, l.Annee,
                   CASE WHEN EXISTS (SELECT 1
                                     FROM Pret p
                                     WHERE p.LivreId = l.Id
                                       AND p.DateRetour IS NULL)
                        THEN 0
                        ELSE 1
                   END AS Disponible
            FROM Livre l
            ORDER BY l.Id
            """;

        using SqlConnection connexion = Ouvrir();
        using SqlCommand commande = new SqlCommand(sql, connexion);
        using SqlDataReader lecteur = commande.ExecuteReader();

        List<LivreStatut> resultat = new List<LivreStatut>();
        while (lecteur.Read())
        {
            Livre livre = new Livre
            {
                Id = lecteur.GetInt32(0),
                Titre = lecteur.GetString(1),
                Auteur = lecteur.GetString(2),
                Annee = lecteur.GetInt32(3),
            };
            bool disponible = lecteur.GetInt32(4) == 1;

            resultat.Add(new LivreStatut(livre, disponible));
        }

        return resultat;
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

        // OUTPUT INSERTED.Id renvoie l'Id créé par l'IDENTITY.
        const string sql = """
            INSERT INTO Livre (Titre, Auteur, Annee)
            OUTPUT INSERTED.Id
            VALUES (@titre, @auteur, @annee)
            """;

        using SqlConnection connexion = Ouvrir();
        using SqlCommand commande = new SqlCommand(sql, connexion);
        commande.Parameters.Add("@titre", SqlDbType.NVarChar, 200).Value = titre.Trim();
        commande.Parameters.Add("@auteur", SqlDbType.NVarChar, 100).Value = auteur.Trim();
        commande.Parameters.Add("@annee", SqlDbType.Int).Value = annee;

        object? id = commande.ExecuteScalar();
        if (id == null)
        {
            throw new InvalidOperationException("La base n'a pas renvoyé l'Id du livre créé");
        }

        return (int)id;
    }

    public void Emprunter(int livreId, int membreId)
    {
        using SqlConnection connexion = Ouvrir();

        // 1. Le livre ne doit pas avoir de prêt en cours.
        const string sqlVerification = """
            SELECT COUNT(*)
            FROM Pret
            WHERE LivreId = @livreId AND DateRetour IS NULL
            """;

        using SqlCommand verification = new SqlCommand(sqlVerification, connexion);
        verification.Parameters.Add("@livreId", SqlDbType.Int).Value = livreId;

        object? nombre = verification.ExecuteScalar();
        if (nombre != null && (int)nombre > 0)
        {
            throw new InvalidOperationException("Livre déjà emprunté");
        }

        // 2. Livre ou membre inexistant : la clé étrangère refuse (SqlException).
        const string sqlInsertion = """
            INSERT INTO Pret (LivreId, MembreId)
            VALUES (@livreId, @membreId)
            """;

        using SqlCommand insertion = new SqlCommand(sqlInsertion, connexion);
        insertion.Parameters.Add("@livreId", SqlDbType.Int).Value = livreId;
        insertion.Parameters.Add("@membreId", SqlDbType.Int).Value = membreId;
        insertion.ExecuteNonQuery();
    }

    public void Rendre(int livreId)
    {
        const string sql = """
            UPDATE Pret
            SET DateRetour = GETDATE()
            WHERE LivreId = @livreId AND DateRetour IS NULL
            """;

        using SqlConnection connexion = Ouvrir();
        using SqlCommand commande = new SqlCommand(sql, connexion);
        commande.Parameters.Add("@livreId", SqlDbType.Int).Value = livreId;

        // ExecuteNonQuery renvoie le nombre de lignes modifiées.
        int lignesModifiees = commande.ExecuteNonQuery();
        if (lignesModifiees == 0)
        {
            throw new InvalidOperationException("Aucun prêt en cours pour ce livre");
        }
    }

    public List<PretEnCours> PretsEnCours()
    {
        const string sql = """
            SELECT m.Nom, l.Titre, p.DateEmprunt
            FROM Pret p
            JOIN Membre m ON m.Id = p.MembreId
            JOIN Livre  l ON l.Id = p.LivreId
            WHERE p.DateRetour IS NULL
            ORDER BY p.DateEmprunt
            """;

        using SqlConnection connexion = Ouvrir();
        using SqlCommand commande = new SqlCommand(sql, connexion);
        using SqlDataReader lecteur = commande.ExecuteReader();

        List<PretEnCours> resultat = new List<PretEnCours>();
        while (lecteur.Read())
        {
            string membre = lecteur.GetString(0);
            string titre = lecteur.GetString(1);
            DateTime dateEmprunt = lecteur.GetDateTime(2);

            resultat.Add(new PretEnCours(membre, titre, dateEmprunt));
        }

        return resultat;
    }

    /// <summary>Ouvre une connexion ; l'appelant la ferme avec using (retour au pool).</summary>
    private SqlConnection Ouvrir()
    {
        SqlConnection connexion = new SqlConnection(_connectionString);
        connexion.Open();
        return connexion;
    }
}
