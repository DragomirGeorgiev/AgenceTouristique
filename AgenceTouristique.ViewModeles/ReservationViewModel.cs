using System.Collections.ObjectModel;
using System.Globalization;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.ViewModeles;

public class ReservationViewModel : BaseViewModel
{
    private readonly IVoyageService _voyageService;
    private readonly IReservationService _reservationService;
    private readonly ISessionService _sessionService;
    private readonly IDialogueService _dialogueService;
    private readonly INavigationService _navigationService;

    private Voyage? _voyage;
    private DepartVoyage? _departSelectionne;
    private string _nombrePlacesTexte = "1";

    public ReservationViewModel(
        IVoyageService voyageService,
        IReservationService reservationService,
        ISessionService sessionService,
        IDialogueService dialogueService,
        INavigationService navigationService)
    {
        _voyageService = voyageService;
        _reservationService = reservationService;
        _sessionService = sessionService;
        _dialogueService = dialogueService;
        _navigationService = navigationService;

        Titre = "Réserver un voyage";
        ReserverCommand = new CommandeAsynchrone(ReserverAsync, () => IsNotBusy);
        AnnulerCommand = new CommandeAsynchrone(AnnulerAsync, () => IsNotBusy);
    }

    public ObservableCollection<DepartVoyage> DepartsDisponibles { get; } = new();

    public Voyage? Voyage
    {
        get => _voyage;
        private set => SetProperty(ref _voyage, value);
    }

    public DepartVoyage? DepartSelectionne
    {
        get => _departSelectionne;
        set => SetProperty(ref _departSelectionne, value);
    }

    public string NombrePlacesTexte
    {
        get => _nombrePlacesTexte;
        set
        {
            if (SetProperty(ref _nombrePlacesTexte, value))
                OnPropertyChanged(nameof(MontantTotal));
        }
    }

    public decimal MontantTotal =>
        Voyage is not null && TenterLireNombrePlaces(out int places) ? Voyage.PrixParPersonne * places : 0m;

    public CommandeAsynchrone ReserverCommand { get; }
    public CommandeAsynchrone AnnulerCommand { get; }

    public async Task ChargerAsync(string voyageId)
    {
        EffacerErreur();

        try
        {
            IsBusy = true;
            ActualiserCommandes();

            Voyage = await _voyageService.ObtenirParIdAsync(voyageId);
            if (Voyage is null)
            {
                MessageErreur = "Ce voyage est introuvable.";
                return;
            }

            DepartsDisponibles.Clear();
            foreach (DepartVoyage depart in Voyage.Departs.Where(d => d.PlacesDisponibles > 0 && d.Date.Date > DateTime.Today))
                DepartsDisponibles.Add(depart);

            DepartSelectionne = DepartsDisponibles.FirstOrDefault();
            OnPropertyChanged(nameof(MontantTotal));
        }
        catch (Exception ex)
        {
            MessageErreur = $"Impossible de charger le voyage : {ex.Message}";
        }
        finally
        {
            IsBusy = false;
            ActualiserCommandes();
        }
    }

    private async Task ReserverAsync()
    {
        if (IsBusy)
            return;

        EffacerErreur();

        if (Voyage is null || _sessionService.UtilisateurCourant is null)
        {
            MessageErreur = "Session expirée ou voyage introuvable.";
            return;
        }

        if (DepartSelectionne is null)
        {
            MessageErreur = "Veuillez choisir une date de départ.";
            return;
        }

        if (!TenterLireNombrePlaces(out int places) || places < 1)
        {
            MessageErreur = "Le nombre de places doit être un entier d'au moins 1.";
            return;
        }

        if (places > DepartSelectionne.PlacesDisponibles)
        {
            MessageErreur = $"Il ne reste que {DepartSelectionne.PlacesDisponibles} place(s) pour ce départ.";
            return;
        }

        bool confirme = await _dialogueService.DemanderConfirmationAsync(
            "Confirmer la réservation",
            $"{places} place(s) pour {Voyage.Destination}, total de {MontantTotal.ToString("C", CultureInfo.GetCultureInfo("fr-CA"))}.");
        if (!confirme)
            return;

        try
        {
            IsBusy = true;
            ActualiserCommandes();

            await _reservationService.ReserverAsync(
                _sessionService.UtilisateurCourant.Id,
                Voyage.Id,
                DepartSelectionne.Date,
                places);

            await _dialogueService.AfficherAlerteAsync("Réservation confirmée", "Votre réservation a été enregistrée.");
            await _navigationService.RetourAsync();
        }
        catch (ReservationException ex)
        {
            MessageErreur = ex.Message;
        }
        catch (Exception ex)
        {
            MessageErreur = $"Erreur lors de la réservation : {ex.Message}";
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

        await _navigationService.RetourAsync();
    }

    private bool TenterLireNombrePlaces(out int places) =>
        int.TryParse(NombrePlacesTexte.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out places);

    private void ActualiserCommandes()
    {
        ReserverCommand.LeverCanExecuteChanged();
        AnnulerCommand.LeverCanExecuteChanged();
    }
}
