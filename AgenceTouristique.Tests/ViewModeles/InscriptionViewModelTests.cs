using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Tests.ViewModeles;

[TestFixture]
public class InscriptionViewModelTests
{
    private FauxUtilisateurService _utilisateurService = null!;
    private FauxDialogueService _dialogueService = null!;
    private FauxNavigationService _navigationService = null!;
    private InscriptionViewModel _viewModel = null!;

    [SetUp]
    public void Initialiser()
    {
        _utilisateurService = new FauxUtilisateurService();
        _dialogueService = new FauxDialogueService();
        _navigationService = new FauxNavigationService();

        _viewModel = new InscriptionViewModel(_utilisateurService, _dialogueService, _navigationService)
        {
            Prenom = "Alex",
            Nom = "Benoit",
            Courriel = "alex.benoit@example.com",
            AgeTexte = "25",
            Telephone = "514-555-0199",
            Adresse = "100 rue Principale, Montréal",
            MotDePasse = "Secret123!",
            ConfirmationMotDePasse = "Secret123!"
        };
    }

    [Test]
    public async Task CreerCompte_CourrielDejaUtilise_RefuseInscription()
    {
        _utilisateurService.Utilisateurs.Add(new Utilisateur
        {
            Id = "U001",
            Courriel = "alex.benoit@example.com"
        });

        await _viewModel.CreerCompteCommand.ExecuterAsync();

        Assert.That(_utilisateurService.Utilisateurs, Has.Count.EqualTo(1));
        Assert.That(_viewModel.MessageErreur, Does.Contain("déjà associé"));
    }

    [TestCase("15")]
    [TestCase("17")]
    [TestCase("-5")]
    [TestCase("abc")]
    public async Task CreerCompte_AgeInvalide_RefuseInscription(string ageSaisi)
    {
        _viewModel.AgeTexte = ageSaisi;

        await _viewModel.CreerCompteCommand.ExecuterAsync();

        Assert.That(_utilisateurService.Utilisateurs, Is.Empty);
        Assert.That(_viewModel.MessageErreur, Does.Contain("18 ans"));
    }

    [Test]
    public async Task CreerCompte_DonneesValides_AjouteUtilisateurEtRetourneConnexion()
    {
        await _viewModel.CreerCompteCommand.ExecuterAsync();

        Assert.That(_viewModel.MessageErreur, Is.Empty);
        Assert.That(_utilisateurService.Utilisateurs, Has.Count.EqualTo(1));
        Assert.That(_utilisateurService.Utilisateurs[0].Courriel, Is.EqualTo("alex.benoit@example.com"));
        Assert.That(_navigationService.RetourAppele, Is.True);
    }

    #region Faux services pour les tests unitaires

    private sealed class FauxUtilisateurService : IUtilisateurService
    {
        public List<Utilisateur> Utilisateurs { get; } = [];

        public Task<List<Utilisateur>> ChargerAsync() => Task.FromResult(Utilisateurs);

        public Task EnregistrerAsync(IEnumerable<Utilisateur> utilisateurs) => Task.CompletedTask;

        public Task<Utilisateur?> AuthentifierAsync(string courriel, string motDePasse) =>
            Task.FromResult(Utilisateurs.FirstOrDefault(u => u.Courriel == courriel && u.MotDePasse == motDePasse));

        public Task<bool> CourrielExisteAsync(string courriel) =>
            Task.FromResult(Utilisateurs.Any(u => string.Equals(u.Courriel, courriel, StringComparison.OrdinalIgnoreCase)));

        public Task AjouterUtilisateurAsync(Utilisateur nouvelUtilisateur)
        {
            Utilisateurs.Add(nouvelUtilisateur);
            return Task.CompletedTask;
        }
    }

    private sealed class FauxDialogueService : IDialogueService
    {
        public Task AfficherAlerteAsync(string titre, string message, string bouton = "OK") => Task.CompletedTask;
        public Task<bool> DemanderConfirmationAsync(string titre, string message, string oui = "Oui", string non = "Non") => Task.FromResult(true);
    }

    private sealed class FauxNavigationService : INavigationService
    {
        public bool RetourAppele { get; private set; }
        public Task AllerVersAsync(string route, IDictionary<string, object>? parametres = null) => Task.CompletedTask;
        public Task RetourAsync()
        {
            RetourAppele = true;
            return Task.CompletedTask;
        }
    }

    #endregion
}