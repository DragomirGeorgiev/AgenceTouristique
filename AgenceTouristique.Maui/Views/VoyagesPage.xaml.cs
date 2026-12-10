using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

public partial class VoyagesPage : ContentPage
{
    private readonly VoyagesViewModel _viewModel;

    public VoyagesPage(VoyagesViewModel viewModel)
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
