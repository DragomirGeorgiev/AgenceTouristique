using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.ViewModeles;

public class ConnexionViewModel : BaseViewModel
{
    private readonly IUtilisateurService _utilisateurService;
    private readonly ISessionService _sessionService;
    private readonly INavigationService _navigationService;

    private string _courriel = string.Empty;
    private string _motDePasse = string.Empty;

    public ConnexionViewModel(
        IUtilisateurService utilisateurService,
        ISessionService sessionService,
        INavigationService navigationService)
    {
        _utilisateurService = utilisateurService;
        _sessionService = sessionService;
        _navigationService = navigationService;

        Titre = "Connexion";
        SeConnecterCommand = new CommandeAsynchrone(SeConnecterAsync, () => IsNotBusy);
        AllerInscriptionCommand = new CommandeAsynchrone(AllerInscriptionAsync, () => IsNotBusy);
    }

    public string Courriel
    {
        get => _courriel;
        set => SetProperty(ref _courriel, value);
    }

    public string MotDePasse
    {
        get => _motDePasse;
        set => SetProperty(ref _motDePasse, value);
    }

    public CommandeAsynchrone SeConnecterCommand { get; }
    public CommandeAsynchrone AllerInscriptionCommand { get; }

    private async Task SeConnecterAsync()
    {
        if (IsBusy)
            return;

        EffacerErreur();

        if (string.IsNullOrWhiteSpace(Courriel) || string.IsNullOrWhiteSpace(MotDePasse))
        {
            MessageErreur = "Veuillez saisir votre courriel et votre mot de passe.";
            return;
        }

        try
        {
            IsBusy = true;
            ActualiserCommandes();

            Utilisateur? utilisateur = await _utilisateurService.AuthentifierAsync(Courriel.Trim(), MotDePasse);
            if (utilisateur is null)
            {
                MessageErreur = "Courriel ou mot de passe incorrect.";
                return;
            }

            _sessionService.UtilisateurCourant = utilisateur;
            MotDePasse = string.Empty;

            await _navigationService.AllerVersAsync("//VoyagesPage");
        }
        catch (Exception ex)
        {
            MessageErreur = $"Impossible de vérifier les identifiants : {ex.Message}";
        }
        finally
        {
            IsBusy = false;
            ActualiserCommandes();
        }
    }

    private async Task AllerInscriptionAsync()
    {
        if (IsBusy)
            return;

        EffacerErreur();
        await _navigationService.AllerVersAsync("InscriptionPage");
    }

    private void ActualiserCommandes()
    {
        SeConnecterCommand.LeverCanExecuteChanged();
        AllerInscriptionCommand.LeverCanExecuteChanged();
    }
}