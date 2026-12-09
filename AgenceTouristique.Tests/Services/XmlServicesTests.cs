using AgenceTouristique.Maui.Services;
using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Tests.Services;

[TestFixture]
public class XmlServicesTests
{
    private string _dossierTemp = string.Empty;

    [SetUp]
    public void Initialiser()
    {
        _dossierTemp = Path.Combine(Path.GetTempPath(), $"AgenceTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_dossierTemp);
    }

    [TearDown]
    public void Nettoyer()
    {
        if (Directory.Exists(_dossierTemp))
            Directory.Delete(_dossierTemp, recursive: true);
    }

    [Test]
    public async Task ChargerAsync_DocumentVoyagesValide_RetourneListeVoyages()
    {
        string xmlValide = """
            <?xml version="1.0" encoding="utf-8"?>
            <voyages>
              <voyage id="V001" type="Culturel">
                <destination>Montréal, Québec</destination>
                <resume>Exploration</resume>
                <description>Visite guidée</description>
                <dureeJours>3</dureeJours>
                <prixParPersonne>150.00</prixParPersonne>
                <image>montreal.jpg</image>
                <departs>
                  <depart date="2027-03-15" placesDisponibles="18" />
                </departs>
              </voyage>
            </voyages>
            """;
        await File.WriteAllTextAsync(Path.Combine(_dossierTemp, "voyages.xml"), xmlValide);
        var service = new XmlVoyageService(_dossierTemp);

        List<Voyage> voyages = await service.ChargerAsync();

        Assert.That(voyages, Has.Count.EqualTo(1));
        Assert.That(voyages[0].Destination, Is.EqualTo("Montréal, Québec"));
        Assert.That(voyages[0].PrixParPersonne, Is.EqualTo(150.00m));
        Assert.That(voyages[0].Departs[0].PlacesDisponibles, Is.EqualTo(18));
    }

    [Test]
    public async Task ChargerAsync_DocumentUtilisateursMalForme_LeveExceptionExplicite()
    {
        string xmlCorrompu = """
            <?xml version="1.0" encoding="utf-8"?>
            <utilisateurs>
              <utilisateur id="U001">
                <nom>Lavoie</nom>
            </utilisateurs>
            """;
        await File.WriteAllTextAsync(Path.Combine(_dossierTemp, "utilisateurs.xml"), xmlCorrompu);
        var service = new XmlUtilisateurService(_dossierTemp);

        Assert.ThrowsAsync<InvalidOperationException>(async () => await service.ChargerAsync());
    }
}