using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

public partial class ReservationPage : ContentPage, IQueryAttributable
{
    private readonly ReservationViewModel _viewModel;

    public ReservationPage(ReservationViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("voyageId", out object? valeur) && valeur is string voyageId)
            await _viewModel.ChargerAsync(voyageId);
    }
}
