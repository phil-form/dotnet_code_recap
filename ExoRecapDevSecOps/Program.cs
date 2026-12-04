using BiblioTech.Memoire.Modeles;
using BiblioTech.Memoire.Services;

// Étape 4 : données en base, accès avec EF Core.
// Seule cette instruction change d'une étape à l'autre : le menu ne dépend
// que de l'interface IBibliotheque, pas de la façon de stocker.
//   Étape 2 (en mémoire) : IBibliotheque biblio = new Bibliotheque();
//   Étape 3 (ADO.NET)    : IBibliotheque biblio = new BibliothequeAdo("Server=localhost,1433;Database=Biblio;User Id=sa;Password=Dev_Passw0rd!;TrustServerCertificate=True");
// Chaîne de connexion en dur pour l'exercice : en vrai, jamais de mot de passe dans le code.
IBibliotheque biblio = new BibliothequeEf("Server=localhost,1433;Database=BiblioEf;User Id=sa;Password=Dev_Passw0rd!;TrustServerCertificate=True");

while (true)
{
    AfficherMenu();
    string? choix = Console.ReadLine();
    if (choix == null)
    {
        break;
    }

    choix = choix.Trim();
    if (choix == "0")
    {
        break;
    }

    try
    {
        switch (choix)
        {
            case "1":
                ListerLivres();
                break;
            case "2":
                AjouterLivre();
                break;
            case "3":
                Emprunter();
                break;
            case "4":
                Rendre();
                break;
            case "5":
                ListerPretsEnCours();
                break;
            case "6":
                ListerLivresParCategorie();
                break;
            default:
                Console.WriteLine("Choix inconnu.");
                break;
        }
    }
    catch (Exception ex)
    {
        // Filet de sécurité de l'interface : l'erreur est affichée, le programme continue.
        Console.WriteLine($"Refusé : {ex.Message}");
    }
}

void AfficherMenu()
{
    Console.WriteLine();
    Console.WriteLine("=== BiblioTech ===");
    Console.WriteLine("1. Lister les livres");
    Console.WriteLine("2. Ajouter un livre");
    Console.WriteLine("3. Emprunter un livre");
    Console.WriteLine("4. Rendre un livre");
    Console.WriteLine("5. Prêts en cours");
    Console.WriteLine("6. Livres par catégorie");
    Console.WriteLine("0. Quitter");
    Console.Write("Choix : ");
}

void ListerLivres()
{
    foreach (LivreStatut livreStatut in biblio.ListerLivres())
    {
        Livre livre = livreStatut.Livre;
        string statut = livreStatut.Disponible ? "disponible" : "emprunté";
        Console.WriteLine($"{livre.Id,3}. {livre.Titre} – {livre.Auteur} ({livre.Annee}) : {statut}");
    }
}

void AjouterLivre()
{
    string titre = LireTexte("Titre : ");
    string auteur = LireTexte("Auteur : ");
    int annee = LireEntier("Année : ");

    int id = biblio.AjouterLivre(titre, auteur, annee);
    Console.WriteLine($"Livre ajouté avec l'Id {id}.");
}

void Emprunter()
{
    int livreId = LireEntier("Id du livre : ");
    int membreId = LireEntier("Id du membre : ");

    biblio.Emprunter(livreId, membreId);
    Console.WriteLine("Prêt enregistré.");
}

void Rendre()
{
    int livreId = LireEntier("Id du livre : ");

    biblio.Rendre(livreId);
    Console.WriteLine("Livre rendu.");
}

void ListerPretsEnCours()
{
    List<PretEnCours> prets = biblio.PretsEnCours();
    if (prets.Count == 0)
    {
        Console.WriteLine("Aucun prêt en cours.");
        return;
    }

    foreach (PretEnCours pret in prets)
    {
        Console.WriteLine($"{pret.Membre} – {pret.Titre} depuis le {pret.DateEmprunt:dd/MM/yyyy}");
    }
}

void ListerLivresParCategorie()
{
    // Les catégories n'existent qu'en base EF Core (étape 4B) :
    // la méthode n'est pas dans IBibliotheque, on vérifie donc le type réel.
    if (biblio is not BibliothequeEf biblioEf)
    {
        Console.WriteLine("Les catégories ne sont disponibles qu'avec EF Core.");
        return;
    }

    foreach (Categorie categorie in biblioEf.LivresParCategorie())
    {
        Console.WriteLine($"{categorie.Nom} ({categorie.Livres.Count})");
        foreach (Livre livre in categorie.Livres)
        {
            Console.WriteLine($"   - {livre.Titre} ({livre.Auteur})");
        }
    }
}

static string LireTexte(string question)
{
    Console.Write(question);
    string? saisie = Console.ReadLine();
    if (saisie == null)
    {
        return "";
    }

    return saisie;
}

static int LireEntier(string question)
{
    Console.Write(question);
    int valeur;
    while (!int.TryParse(Console.ReadLine(), out valeur))
    {
        Console.Write("Nombre attendu, recommencez : ");
    }

    return valeur;
}
