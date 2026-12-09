namespace AgenceTouristique.Modeles.Modeles;

public static class StatutReservation
{
    public const string Confirmee = "Confirmee";
    public const string Annulee = "Annulee";
    public const string EnAttente = "EnAttente";
}

public class Reservation : ObjetObservable
{
    private string _id = string.Empty;
    private string _utilisateurId = string.Empty;
    private string _voyageId = string.Empty;
    private string _destinationVoyage = string.Empty;
    private DateTime _dateDepart;
    private int _nombrePlaces;
    private decimal _montantTotal;
    private string _statut = StatutReservation.Confirmee;
    private DateTime _dateReservation;

    public string Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public string UtilisateurId
    {
        get => _utilisateurId;
        set => SetProperty(ref _utilisateurId, value);
    }

    public string VoyageId
    {
        get => _voyageId;
        set => SetProperty(ref _voyageId, value);
    }

    public string DestinationVoyage
    {
        get => _destinationVoyage;
        set => SetProperty(ref _destinationVoyage, value);
    }

    public DateTime DateDepart
    {
        get => _dateDepart;
        set
        {
            if (SetProperty(ref _dateDepart, value))
                OnPropertyChanged(nameof(EstAnnulable));
        }
    }

    public int NombrePlaces
    {
        get => _nombrePlaces;
        set => SetProperty(ref _nombrePlaces, value);
    }

    public decimal MontantTotal
    {
        get => _montantTotal;
        set => SetProperty(ref _montantTotal, value);
    }

    public string Statut
    {
        get => _statut;
        set
        {
            if (SetProperty(ref _statut, value))
                OnPropertyChanged(nameof(EstAnnulable));
        }
    }

    public DateTime DateReservation
    {
        get => _dateReservation;
        set => SetProperty(ref _dateReservation, value);
    }

    public bool EstAnnulable =>
        string.Equals(Statut, StatutReservation.Confirmee, StringComparison.OrdinalIgnoreCase)
        && DateDepart.Date > DateTime.Today;
}