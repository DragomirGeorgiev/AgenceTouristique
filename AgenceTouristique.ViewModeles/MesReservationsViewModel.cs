using System.Collections.ObjectModel;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.ViewModeles;

public class MesReservationsViewModel : BaseViewModel
{
    private readonly IReservationService _reservationService;
    private readonly ISessionService _sessionService;
    private readonly IDialogueService _dialogueService;
    private readonly INavigationService _navigationService;

    public MesReservationsViewModel(
        IReservationService reservationService,
        ISessionService sessionService,
        IDialogueService dialogueService,
        INavigationService navigationService)
    {
        _reservationService = reservationService;
        _sessionService = sessionService;
        _dialogueService = dialogueService;
        _navigationService = navigationService;

        Titre = "Mes réservations";
        ChargerCommand = new CommandeAsynchrone(ChargerAsync, () => IsNotBusy);
        AnnulerReservationCommand = new CommandeAsynchrone(AnnulerReservationAsync, _ => IsNotBusy);
        RetourCommand = new CommandeAsynchrone(() => _navigationService.RetourAsync(), () => IsNotBusy);
    }

    public ObservableCollection<Reservation> Reservations { get; } = new();

    public CommandeAsynchrone ChargerCommand { get; }
    public CommandeAsynchrone AnnulerReservationCommand { get; }
    public CommandeAsynchrone RetourCommand { get; }

    private async Task ChargerAsync()
    {
        if (IsBusy)
            return;

        EffacerErreur();

        Utilisateur? utilisateur = _sessionService.UtilisateurCourant;
        if (utilisateur is null)
        {
            await _navigationService.AllerVersAsync("//ConnexionPage");
            return;
        }

        try
        {
            IsBusy = true;
            ActualiserCommandes();

            List<Reservation> reservations = await _reservationService.ObtenirParUtilisateurAsync(utilisateur.Id);
            Reservations.Clear();
            foreach (Reservation reservation in reservations)
                Reservations.Add(reservation);
        }
        catch (Exception ex)
        {
            MessageErreur = $"Impossible de charger vos réservations : {ex.Message}";
        }
        finally
        {
            IsBusy = false;
            ActualiserCommandes();
        }
    }

    private async Task AnnulerReservationAsync(object? parametre)
    {
        if (IsBusy || parametre is not Reservation reservation)
            return;

        EffacerErreur();

        bool confirme = await _dialogueService.DemanderConfirmationAsync(
            "Annuler la réservation",
            $"Annuler votre réservation pour {reservation.DestinationVoyage} ?");
        if (!confirme)
            return;

        try
        {
            IsBusy = true;
            ActualiserCommandes();

            await _reservationService.AnnulerAsync(reservation.Id);
        }
        catch (ReservationException ex)
        {
            MessageErreur = ex.Message;
        }
        catch (Exception ex)
        {
            MessageErreur = $"Erreur lors de l'annulation : {ex.Message}";
        }
        finally
        {
            IsBusy = false;
            ActualiserCommandes();
        }

        await ChargerAsync();
    }

    private void ActualiserCommandes()
    {
        ChargerCommand.LeverCanExecuteChanged();
        AnnulerReservationCommand.LeverCanExecuteChanged();
        RetourCommand.LeverCanExecuteChanged();
    }
}
