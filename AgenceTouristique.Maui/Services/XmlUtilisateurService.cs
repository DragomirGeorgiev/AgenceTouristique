using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.Maui.Services;

public class XmlUtilisateurService : IUtilisateurService
{
    private readonly string _cheminFichier;
    private readonly Func<Task>? _initialiserAsync;

    public XmlUtilisateurService(string dossierDonnees, Func<Task>? initialiserAsync = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dossierDonnees);
        _cheminFichier = Path.Combine(dossierDonnees, "utilisateurs.xml");
        _initialiserAsync = initialiserAsync;
    }

    public async Task<List<Utilisateur>> ChargerAsync()
    {
        if (_initialiserAsync is not null)
            await _initialiserAsync();

        if (!File.Exists(_cheminFichier))
            throw new FileNotFoundException("Le fichier utilisateurs.xml est introuvable.", _cheminFichier);

        try
        {
            await using FileStream flux = File.OpenRead(_cheminFichier);
            XDocument doc = await XDocument.LoadAsync(flux, LoadOptions.None, CancellationToken.None);

            XElement racine = doc.Root ?? throw new InvalidOperationException("Le fichier utilisateurs.xml est vide.");

            var utilisateurs = new List<Utilisateur>();
            foreach (XElement elem in racine.Elements("utilisateur"))
            {
                utilisateurs.Add(new Utilisateur
                {
                    Id = (string?)elem.Attribute("id") ?? string.Empty,
                    Nom = (string?)elem.Element("nom") ?? string.Empty,
                    Prenom = (string?)elem.Element("prenom") ?? string.Empty,
                    Courriel = (string?)elem.Element("courriel") ?? string.Empty,
                    Age = int.Parse((string?)elem.Element("age") ?? "0", CultureInfo.InvariantCulture),
                    Telephone = (string?)elem.Element("telephone") ?? string.Empty,
                    Adresse = (string?)elem.Element("adresse") ?? string.Empty,
                    MotDePasse = (string?)elem.Element("motDePasse") ?? string.Empty
                });
            }

            return utilisateurs;
        }
        catch (Exception ex) when (ex is XmlException or FormatException or InvalidOperationException)
        {
            throw new InvalidOperationException(
                "Erreur de lecture du fichier utilisateurs.xml : le format XML est invalide.", ex);
        }
    }

    public async Task EnregistrerAsync(IEnumerable<Utilisateur> utilisateurs)
    {
        string? dossier = Path.GetDirectoryName(_cheminFichier);
        if (!string.IsNullOrEmpty(dossier))
            Directory.CreateDirectory(dossier);

        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("utilisateurs",
                utilisateurs.Select(u =>
                    new XElement("utilisateur",
                        new XAttribute("id", u.Id),
                        new XElement("nom", u.Nom),
                        new XElement("prenom", u.Prenom),
                        new XElement("courriel", u.Courriel),
                        new XElement("age", u.Age.ToString(CultureInfo.InvariantCulture)),
                        new XElement("telephone", u.Telephone),
                        new XElement("adresse", u.Adresse),
                        new XElement("motDePasse", u.MotDePasse)
                    )
                )
            )
        );

        await using FileStream flux = File.Create(_cheminFichier);
        await doc.SaveAsync(flux, SaveOptions.None, CancellationToken.None);
    }

    public async Task<Utilisateur?> AuthentifierAsync(string courriel, string motDePasse)
    {
        List<Utilisateur> utilisateurs = await ChargerAsync();
        string courrielNormalise = courriel.Trim();

        return utilisateurs.FirstOrDefault(u =>
            string.Equals(u.Courriel.Trim(), courrielNormalise, StringComparison.OrdinalIgnoreCase)
            && u.MotDePasse == motDePasse);
    }

    public async Task<bool> CourrielExisteAsync(string courriel)
    {
        List<Utilisateur> utilisateurs = await ChargerAsync();
        string courrielNormalise = courriel.Trim();

        return utilisateurs.Any(u =>
            string.Equals(u.Courriel.Trim(), courrielNormalise, StringComparison.OrdinalIgnoreCase));
    }

    public async Task AjouterUtilisateurAsync(Utilisateur nouvelUtilisateur)
    {
        List<Utilisateur> utilisateurs = await ChargerAsync();

        if (string.IsNullOrWhiteSpace(nouvelUtilisateur.Id))
            nouvelUtilisateur.Id = GenererProchainId(utilisateurs);

        utilisateurs.Add(nouvelUtilisateur);
        await EnregistrerAsync(utilisateurs);
    }

    private static string GenererProchainId(IEnumerable<Utilisateur> existants)
    {
        int max = 0;
        foreach (Utilisateur u in existants)
        {
            string chiffres = new(u.Id.Where(char.IsDigit).ToArray());
            if (int.TryParse(chiffres, NumberStyles.Integer, CultureInfo.InvariantCulture, out int num) && num > max)
                max = num;
        }
        return $"U{(max + 1):D3}";
    }
}