using System.Collections.ObjectModel;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.ViewModeles;

public class VoyagesViewModel : BaseViewModel
{
    public const string TousLesTypes = "Tous";

    private readonly IVoyageService _voyageService;
    private readonly ISessionService _sessionService;
    private readonly INavigationService _navigationService;

    private List<Voyage> _tousLesVoyages = [];
    private string _recherche = string.Empty;
    private string _typeSelectionne = TousLesTypes;

    public VoyagesViewModel(
        IVoyageService voyageService,
        ISessionService sessionService,
        INavigationService navigationService)
    {
        _voyageService = voyageService;
        _sessionService = sessionService;
        _navigationService = navigationService;

        Titre = "Voyages disponibles";
        ChargerCommand = new CommandeAsynchrone(ChargerAsync, () => IsNotBusy);
        VoirVoyageCommand = new CommandeAsynchrone(VoirVoyageAsync, _ => IsNotBusy);
        MesReservationsCommand = new CommandeAsynchrone(MesReservationsAsync, () => IsNotBusy);
        DeconnexionCommand = new CommandeAsynchrone(DeconnexionAsync, () => IsNotBusy);
    }

    public ObservableCollection<Voyage> Voyages { get; } = new();
    public ObservableCollection<string> Types { get; } = new();

    public string NomUtilisateur => _sessionService.UtilisateurCourant?.NomComplet ?? string.Empty;

    public string Recherche
    {
        get => _recherche;
        set
        {
            if (SetProperty(ref _recherche, value))
                Filtrer();
        }
    }

    public string TypeSelectionne
    {
        get => _typeSelectionne;
        set
        {
            if (SetProperty(ref _typeSelectionne, value))
                Filtrer();
        }
    }

    public CommandeAsynchrone ChargerCommand { get; }
    public CommandeAsynchrone VoirVoyageCommand { get; }
    public CommandeAsynchrone MesReservationsCommand { get; }
    public CommandeAsynchrone DeconnexionCommand { get; }

    private async Task ChargerAsync()
    {
        if (IsBusy)
            return;

        EffacerErreur();

        if (!_sessionService.EstConnecte)
        {
            await _navigationService.AllerVersAsync("//ConnexionPage");
            return;
        }

        try
        {
            IsBusy = true;
            ActualiserCommandes();

            _tousLesVoyages = await _voyageService.ChargerAsync();

            Types.Clear();
            Types.Add(TousLesTypes);
            foreach (string type in _tousLesVoyages.Select(v => v.Type).Distinct().OrderBy(t => t))
                Types.Add(type);

            OnPropertyChanged(nameof(NomUtilisateur));
            Filtrer();
        }
        catch (Exception ex)
        {
            MessageErreur = $"Impossible de charger les voyages : {ex.Message}";
        }
        finally
        {
            IsBusy = false;
            ActualiserCommandes();
        }
    }

    private void Filtrer()
    {
        string terme = Recherche.Trim();

        IEnumerable<Voyage> resultat = _tousLesVoyages.Where(v =>
            (TypeSelectionne == TousLesTypes || string.Equals(v.Type, TypeSelectionne, StringComparison.OrdinalIgnoreCase))
            && (terme.Length == 0
                || v.Destination.Contains(terme, StringComparison.OrdinalIgnoreCase)
                || v.Resume.Contains(terme, StringComparison.OrdinalIgnoreCase)));

        Voyages.Clear();
        foreach (Voyage voyage in resultat)
            Voyages.Add(voyage);
    }

    private async Task VoirVoyageAsync(object? parametre)
    {
        if (parametre is not Voyage voyage)
            return;

        await _navigationService.AllerVersAsync("ReservationPage", new Dictionary<string, object>
        {
            ["voyageId"] = voyage.Id
        });
    }

    private Task MesReservationsAsync() => _navigationService.AllerVersAsync("MesReservationsPage");

    private async Task DeconnexionAsync()
    {
        _sessionService.Deconnecter();
        await _navigationService.AllerVersAsync("//ConnexionPage");
    }

    private void ActualiserCommandes()
    {
        ChargerCommand.LeverCanExecuteChanged();
        VoirVoyageCommand.LeverCanExecuteChanged();
        MesReservationsCommand.LeverCanExecuteChanged();
        DeconnexionCommand.LeverCanExecuteChanged();
    }
}
