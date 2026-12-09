using System.Collections.ObjectModel;
using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.Maui.Services;

public class XmlVoyageService : IVoyageService
{
    private readonly string _cheminFichier;
    private readonly Func<Task>? _initialiserAsync;

    public XmlVoyageService(string dossierDonnees, Func<Task>? initialiserAsync = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dossierDonnees);
        _cheminFichier = Path.Combine(dossierDonnees, "voyages.xml");
        _initialiserAsync = initialiserAsync;
    }

    public async Task<List<Voyage>> ChargerAsync()
    {
        if (_initialiserAsync is not null)
            await _initialiserAsync();

        if (!File.Exists(_cheminFichier))
            throw new FileNotFoundException("Le fichier voyages.xml est introuvable.", _cheminFichier);

        try
        {
            await using FileStream flux = File.OpenRead(_cheminFichier);
            XDocument doc = await XDocument.LoadAsync(flux, LoadOptions.None, CancellationToken.None);

            XElement racine = doc.Root ?? throw new InvalidOperationException("Le fichier voyages.xml est vide.");

            var voyages = new List<Voyage>();
            foreach (XElement elem in racine.Elements("voyage"))
            {
                var departs = new ObservableCollection<DepartVoyage>();
                XElement? elemDeparts = elem.Element("departs");
                if (elemDeparts is not null)
                {
                    foreach (XElement dep in elemDeparts.Elements("depart"))
                    {
                        departs.Add(new DepartVoyage
                        {
                            Date = DateTime.Parse(
                                (string?)dep.Attribute("date") ?? throw new FormatException("Date de départ manquante."),
                                CultureInfo.InvariantCulture,
                                DateTimeStyles.RoundtripKind),
                            PlacesDisponibles = int.Parse(
                                (string?)dep.Attribute("placesDisponibles") ?? "0",
                                CultureInfo.InvariantCulture)
                        });
                    }
                }

                voyages.Add(new Voyage
                {
                    Id = (string?)elem.Attribute("id") ?? string.Empty,
                    Type = (string?)elem.Attribute("type") ?? string.Empty,
                    Destination = (string?)elem.Element("destination") ?? string.Empty,
                    Resume = (string?)elem.Element("resume") ?? string.Empty,
                    Description = (string?)elem.Element("description") ?? string.Empty,
                    Activites = (string?)elem.Element("activites") ?? "Visites guidées et activités locales incluses.",
                    DureeJours = int.Parse((string?)elem.Element("dureeJours") ?? "1", CultureInfo.InvariantCulture),
                    PrixParPersonne = decimal.Parse(
                        (string?)elem.Element("prixParPersonne") ?? "0",
                        CultureInfo.InvariantCulture),
                    Image = (string?)elem.Element("image") ?? string.Empty,
                    Departs = departs
                });
            }

            return voyages;
        }
        catch (Exception ex) when (ex is XmlException or FormatException or InvalidOperationException)
        {
            throw new InvalidOperationException(
                "Erreur de lecture du fichier voyages.xml : le format XML est invalide.", ex);
        }
    }

    public async Task EnregistrerAsync(IEnumerable<Voyage> voyages)
    {
        string? dossier = Path.GetDirectoryName(_cheminFichier);
        if (!string.IsNullOrEmpty(dossier))
            Directory.CreateDirectory(dossier);

        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("voyages",
                voyages.Select(v =>
                    new XElement("voyage",
                        new XAttribute("id", v.Id),
                        new XAttribute("type", v.Type),
                        new XElement("destination", v.Destination),
                        new XElement("resume", v.Resume),
                        new XElement("description", v.Description),
                        new XElement("activites", v.Activites),
                        new XElement("dureeJours", v.DureeJours.ToString(CultureInfo.InvariantCulture)),
                        new XElement("prixParPersonne", v.PrixParPersonne.ToString("F2", CultureInfo.InvariantCulture)),
                        new XElement("image", v.Image),
                        new XElement("departs",
                            v.Departs.Select(d =>
                                new XElement("depart",
                                    new XAttribute("date", d.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                                    new XAttribute("placesDisponibles", d.PlacesDisponibles.ToString(CultureInfo.InvariantCulture))
                                )
                            )
                        )
                    )
                )
            )
        );

        await using FileStream flux = File.Create(_cheminFichier);
        await doc.SaveAsync(flux, SaveOptions.None, CancellationToken.None);
    }

    public async Task<Voyage?> ObtenirParIdAsync(string id)
    {
        List<Voyage> voyages = await ChargerAsync();
        return voyages.FirstOrDefault(v => string.Equals(v.Id, id, StringComparison.OrdinalIgnoreCase));
    }
}