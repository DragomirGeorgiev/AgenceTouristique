using AgenceTouristique.Maui.Services;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.Tests.Services;

[TestFixture]
public class XmlReservationServiceTests
{
    private string _dossierTemp = string.Empty;
    private XmlVoyageService _voyageService = null!;
    private XmlReservationService _reservationService = null!;

    [SetUp]
    public async Task Initialiser()
    {
        _dossierTemp = Path.Combine(Path.GetTempPath(), $"AgenceTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_dossierTemp);

        await File.WriteAllTextAsync(Path.Combine(_dossierTemp, "voyages.xml"), """
            <?xml version="1.0" encoding="utf-8"?>
            <voyages>
              <voyage id="V001" type="Culturel">
                <destination>Montréal, Québec</destination>
                <dureeJours>3</dureeJours>
                <prixParPersonne>150.00</prixParPersonne>
                <departs>
                  <depart date="2099-03-15" placesDisponibles="5" />
                  <depart date="2000-01-01" placesDisponibles="5" />
                </departs>
              </voyage>
            </voyages>
            """);
        await File.WriteAllTextAsync(Path.Combine(_dossierTemp, "reservations.xml"), """
            <?xml version="1.0" encoding="utf-8"?>
            <reservations />
            """);

        _voyageService = new XmlVoyageService(_dossierTemp);
        _reservationService = new XmlReservationService(_dossierTemp, _voyageService);
    }

    [TearDown]
    public void Nettoyer()
    {
        if (Directory.Exists(_dossierTemp))
            Directory.Delete(_dossierTemp, recursive: true);
    }

    [Test]
    public async Task ReserverAsync_PlacesSuffisantes_CreeReservationEtDecrementePlaces()
    {
        Reservation reservation = await _reservationService.ReserverAsync("U001", "V001", new DateTime(2099, 3, 15), 2);

        Voyage? voyage = await _voyageService.ObtenirParIdAsync("V001");
        Assert.That(reservation.MontantTotal, Is.EqualTo(300.00m));
        Assert.That(reservation.Statut, Is.EqualTo(StatutReservation.Confirmee));
        Assert.That(voyage!.Departs[0].PlacesDisponibles, Is.EqualTo(3));
        Assert.That(await _reservationService.ChargerAsync(), Has.Count.EqualTo(1));
    }

    [Test]
    public void ReserverAsync_PlusDePlacesQueDisponible_LeveReservationException()
    {
        Assert.ThrowsAsync<ReservationException>(async () =>
            await _reservationService.ReserverAsync("U001", "V001", new DateTime(2099, 3, 15), 6));
    }

    [Test]
    public void ReserverAsync_DepartPasse_LeveReservationException()
    {
        Assert.ThrowsAsync<ReservationException>(async () =>
            await _reservationService.ReserverAsync("U001", "V001", new DateTime(2000, 1, 1), 1));
    }

    [Test]
    public async Task ReserverAsync_AppelsConcurrents_NeDepassentJamaisLesPlaces()
    {
        IEnumerable<Task> taches = Enumerable.Range(0, 10).Select(async _ =>
        {
            try
            {
                await _reservationService.ReserverAsync("U001", "V001", new DateTime(2099, 3, 15), 1);
            }
            catch (ReservationException)
            {
            }
        });

        await Task.WhenAll(taches);

        Voyage? voyage = await _voyageService.ObtenirParIdAsync("V001");
        Assert.That(voyage!.Departs[0].PlacesDisponibles, Is.EqualTo(0));
        Assert.That(await _reservationService.ChargerAsync(), Has.Count.EqualTo(5));
    }

    [Test]
    public async Task AnnulerAsync_ReservationConfirmee_RestitueLesPlaces()
    {
        Reservation reservation = await _reservationService.ReserverAsync("U001", "V001", new DateTime(2099, 3, 15), 2);

        await _reservationService.AnnulerAsync(reservation.Id);

        Voyage? voyage = await _voyageService.ObtenirParIdAsync("V001");
        List<Reservation> reservations = await _reservationService.ChargerAsync();
        Assert.That(reservations[0].Statut, Is.EqualTo(StatutReservation.Annulee));
        Assert.That(voyage!.Departs[0].PlacesDisponibles, Is.EqualTo(5));
    }

    [Test]
    public async Task AnnulerAsync_DejaAnnulee_LeveReservationException()
    {
        Reservation reservation = await _reservationService.ReserverAsync("U001", "V001", new DateTime(2099, 3, 15), 1);
        await _reservationService.AnnulerAsync(reservation.Id);

        Assert.ThrowsAsync<ReservationException>(async () => await _reservationService.AnnulerAsync(reservation.Id));
    }
}
