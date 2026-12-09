using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.Maui.Services;

public class XmlReservationService : IReservationService
{
    private readonly string _cheminFichier;
    private readonly Func<Task>? _initialiserAsync;

    public XmlReservationService(string dossierDonnees, Func<Task>? initialiserAsync = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dossierDonnees);
        _cheminFichier = Path.Combine(dossierDonnees, "reservations.xml");
        _initialiserAsync = initialiserAsync;
    }

    public async Task<List<Reservation>> ChargerAsync()
    {
        if (_initialiserAsync is not null)
            await _initialiserAsync();

        if (!File.Exists(_cheminFichier))
            throw new FileNotFoundException("Le fichier reservations.xml est introuvable.", _cheminFichier);

        try
        {
            await using FileStream flux = File.OpenRead(_cheminFichier);
            XDocument doc = await XDocument.LoadAsync(flux, LoadOptions.None, CancellationToken.None);

            XElement racine = doc.Root ?? throw new InvalidOperationException("Le fichier reservations.xml est vide.");

            var reservations = new List<Reservation>();
            foreach (XElement elem in racine.Elements("reservation"))
            {
                reservations.Add(new Reservation
                {
                    Id = (string?)elem.Attribute("id") ?? string.Empty,
                    UtilisateurId = (string?)elem.Attribute("utilisateurId") ?? string.Empty,
                    VoyageId = (string?)elem.Attribute("voyageId") ?? string.Empty,
                    DateDepart = DateTime.Parse(
                        (string?)elem.Element("dateDepart") ?? throw new FormatException("Date de départ manquante."),
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind),
                    NombrePlaces = int.Parse(
                        (string?)elem.Element("nombrePlaces") ?? "0",
                        CultureInfo.InvariantCulture),
                    MontantTotal = decimal.Parse(
                        (string?)elem.Element("montantTotal") ?? "0",
                        CultureInfo.InvariantCulture),
                    Statut = (string?)elem.Element("statut") ?? StatutReservation.Confirmee,
                    DateReservation = DateTime.Parse(
                        (string?)elem.Element("dateReservation") ?? DateTime.Now.ToString("s", CultureInfo.InvariantCulture),
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind)
                });
            }

            return reservations;
        }
        catch (Exception ex) when (ex is XmlException or FormatException or InvalidOperationException)
        {
            throw new InvalidOperationException(
                "Erreur de lecture du fichier reservations.xml : le format XML est invalide.", ex);
        }
    }

    public async Task EnregistrerAsync(IEnumerable<Reservation> reservations)
    {
        string? dossier = Path.GetDirectoryName(_cheminFichier);
        if (!string.IsNullOrEmpty(dossier))
            Directory.CreateDirectory(dossier);

        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("reservations",
                reservations.Select(r =>
                    new XElement("reservation",
                        new XAttribute("id", r.Id),
                        new XAttribute("utilisateurId", r.UtilisateurId),
                        new XAttribute("voyageId", r.VoyageId),
                        new XElement("dateDepart", r.DateDepart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                        new XElement("nombrePlaces", r.NombrePlaces.ToString(CultureInfo.InvariantCulture)),
                        new XElement("montantTotal", r.MontantTotal.ToString("F2", CultureInfo.InvariantCulture)),
                        new XElement("statut", r.Statut),
                        new XElement("dateReservation", r.DateReservation.ToString("s", CultureInfo.InvariantCulture))
                    )
                )
            )
        );

        await using FileStream flux = File.Create(_cheminFichier);
        await doc.SaveAsync(flux, SaveOptions.None, CancellationToken.None);
    }

    public async Task<List<Reservation>> ObtenirParUtilisateurAsync(string utilisateurId)
    {
        List<Reservation> toutes = await ChargerAsync();
        return toutes
            .Where(r => string.Equals(r.UtilisateurId, utilisateurId, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(r => r.DateReservation)
            .ToList();
    }

    public async Task AjouterReservationAsync(Reservation reservation)
    {
        List<Reservation> reservations = await ChargerAsync();

        if (string.IsNullOrWhiteSpace(reservation.Id))
            reservation.Id = GenererProchainId(reservations);

        reservations.Add(reservation);
        await EnregistrerAsync(reservations);
    }

    private static string GenererProchainId(IEnumerable<Reservation> existantes)
    {
        int max = 0;
        foreach (Reservation r in existantes)
        {
            string chiffres = new(r.Id.Where(char.IsDigit).ToArray());
            if (int.TryParse(chiffres, NumberStyles.Integer, CultureInfo.InvariantCulture, out int num) && num > max)
                max = num;
        }
        return $"R{(max + 1):D3}";
    }
}