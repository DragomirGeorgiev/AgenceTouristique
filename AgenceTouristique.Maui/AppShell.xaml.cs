using AgenceTouristique.Maui.Views;

namespace AgenceTouristique.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(InscriptionPage), typeof(InscriptionPage));
        Routing.RegisterRoute(nameof(ReservationPage), typeof(ReservationPage));
        Routing.RegisterRoute(nameof(MesReservationsPage), typeof(MesReservationsPage));
    }
}