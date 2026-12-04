using BiblioTech.Memoire.Modeles;
using BiblioTech.Memoire.Services;

// Étape 3 : données en base, accès en ADO.NET.
// Seule cette instruction change d'une étape à l'autre : le menu ne dépend
// que de l'interface IBibliotheque, pas de la façon de stocker.
// Étape 2 (en mémoire) : IBibliotheque biblio = new Bibliotheque();
IBibliotheque biblio = new BibliothequeAdo(LireChaineConnexion());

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

// La chaîne de connexion contient un mot de passe : elle ne doit pas être dans le code.
// Elle est lue dans la variable d'environnement BIBLIO_CS.
static string LireChaineConnexion()
{
    string? chaine = Environment.GetEnvironmentVariable("BIBLIO_CS");
    if (string.IsNullOrWhiteSpace(chaine))
    {
        throw new InvalidOperationException("Variable d'environnement BIBLIO_CS absente.");
    }

    return chaine;
}
