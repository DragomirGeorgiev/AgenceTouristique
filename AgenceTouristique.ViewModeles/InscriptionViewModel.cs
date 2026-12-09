using System.Globalization;
using System.Net.Mail;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.ViewModeles;

public class InscriptionViewModel : BaseViewModel
{
    private readonly IUtilisateurService _utilisateurService;
    private readonly IDialogueService _dialogueService;
    private readonly INavigationService _navigationService;

    private string _nom = string.Empty;
    private string _prenom = string.Empty;
    private string _courriel = string.Empty;
    private string _ageTexte = string.Empty;
    private string _telephone = string.Empty;
    private string _adresse = string.Empty;
    private string _motDePasse = string.Empty;
    private string _confirmationMotDePasse = string.Empty;

    public InscriptionViewModel(
        IUtilisateurService utilisateurService,
        IDialogueService dialogueService,
        INavigationService navigationService)
    {
        _utilisateurService = utilisateurService;
        _dialogueService = dialogueService;
        _navigationService = navigationService;

        Titre = "Créer un compte";
        CreerCompteCommand = new CommandeAsynchrone(CreerCompteAsync, () => IsNotBusy);
        AnnulerCommand = new CommandeAsynchrone(AnnulerAsync, () => IsNotBusy);
    }

    public string Nom
    {
        get => _nom;
        set => SetProperty(ref _nom, value);
    }

    public string Prenom
    {
        get => _prenom;
        set => SetProperty(ref _prenom, value);
    }

    public string Courriel
    {
        get => _courriel;
        set => SetProperty(ref _courriel, value);
    }

    public string AgeTexte
    {
        get => _ageTexte;
        set => SetProperty(ref _ageTexte, value);
    }

    public string Telephone
    {
        get => _telephone;
        set => SetProperty(ref _telephone, value);
    }

    public string Adresse
    {
        get => _adresse;
        set => SetProperty(ref _adresse, value);
    }

    public string MotDePasse
    {
        get => _motDePasse;
        set => SetProperty(ref _motDePasse, value);
    }

    public string ConfirmationMotDePasse
    {
        get => _confirmationMotDePasse;
        set => SetProperty(ref _confirmationMotDePasse, value);
    }

    public CommandeAsynchrone CreerCompteCommand { get; }
    public CommandeAsynchrone AnnulerCommand { get; }

    private async Task CreerCompteAsync()
    {
        if (IsBusy)
            return;

        EffacerErreur();

        if (string.IsNullOrWhiteSpace(Nom) ||
            string.IsNullOrWhiteSpace(Prenom) ||
            string.IsNullOrWhiteSpace(Courriel) ||
            string.IsNullOrWhiteSpace(AgeTexte) ||
            string.IsNullOrWhiteSpace(Telephone) ||
            string.IsNullOrWhiteSpace(Adresse) ||
            string.IsNullOrWhiteSpace(MotDePasse))
        {
            MessageErreur = "Tous les champs sont obligatoires.";
            return;
        }

        if (!CourrielEstValide(Courriel.Trim()))
        {
            MessageErreur = "Le format du courriel est invalide.";
            return;
        }

        if (!int.TryParse(AgeTexte.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int age) || age < 18)
        {
            MessageErreur = "Vous devez avoir au moins 18 ans pour créer un compte.";
            return;
        }

        if (MotDePasse != ConfirmationMotDePasse)
        {
            MessageErreur = "Le mot de passe et sa confirmation ne correspondent pas.";
            return;
        }

        try
        {
            IsBusy = true;
            ActualiserCommandes();

            bool existe = await _utilisateurService.CourrielExisteAsync(Courriel.Trim());
            if (existe)
            {
                MessageErreur = "Ce courriel est déjà associé à un compte existant.";
                return;
            }

            var nouvelUtilisateur = new Utilisateur
            {
                Nom = Nom.Trim(),
                Prenom = Prenom.Trim(),
                Courriel = Courriel.Trim(),
                Age = age,
                Telephone = Telephone.Trim(),
                Adresse = Adresse.Trim(),
                MotDePasse = MotDePasse
            };

            await _utilisateurService.AjouterUtilisateurAsync(nouvelUtilisateur);
            await _dialogueService.AfficherAlerteAsync(
                "Compte créé",
                "Votre compte a été enregistré avec succès. Vous pouvez maintenant vous connecter.");

            await _navigationService.RetourAsync();
        }
        catch (Exception ex)
        {
            MessageErreur = $"Erreur lors de la création du compte : {ex.Message}";
        }
        finally
        {
            IsBusy = false;
            ActualiserCommandes();
        }
    }

    private async Task AnnulerAsync()
    {
        if (IsBusy)
            return;

        EffacerErreur();
        await _navigationService.RetourAsync();
    }

    private static bool CourrielEstValide(string courriel)
    {
        try
        {
            var adresse = new MailAddress(courriel);
            return adresse.Address == courriel && courriel.Contains('.');
        }
        catch
        {
            return false;
        }
    }

    private void ActualiserCommandes()
    {
        CreerCompteCommand.LeverCanExecuteChanged();
        AnnulerCommand.LeverCanExecuteChanged();
    }
}