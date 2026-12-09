using AgenceTouristique.Maui.Views;

namespace AgenceTouristique.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(InscriptionPage), typeof(InscriptionPage));
    }
}