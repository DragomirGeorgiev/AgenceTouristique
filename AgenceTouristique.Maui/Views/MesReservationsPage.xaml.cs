using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

public partial class MesReservationsPage : ContentPage
{
    private readonly MesReservationsViewModel _viewModel;

    public MesReservationsPage(MesReservationsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.ChargerCommand.ExecuterAsync();
    }
}
