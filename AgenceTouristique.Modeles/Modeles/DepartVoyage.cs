using System.Globalization;

namespace AgenceTouristique.Modeles.Modeles;

public class DepartVoyage : ObjetObservable
{
    private DateTime _date;
    private int _placesDisponibles;

    public DateTime Date
    {
        get => _date;
        set
        {
            if (SetProperty(ref _date, value))
                OnPropertyChanged(nameof(AffichagePicker));
        }
    }

    public int PlacesDisponibles
    {
        get => _placesDisponibles;
        set
        {
            if (SetProperty(ref _placesDisponibles, value))
                OnPropertyChanged(nameof(AffichagePicker));
        }
    }

    public string AffichagePicker =>
        $"{Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} — {PlacesDisponibles} place(s) disponible(s)";
}