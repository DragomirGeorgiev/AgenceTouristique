using System.Collections.ObjectModel;

namespace AgenceTouristique.Modeles.Modeles;

public class Voyage : ObjetObservable
{
    private string _id = string.Empty;
    private string _type = string.Empty;
    private string _destination = string.Empty;
    private string _resume = string.Empty;
    private string _description = string.Empty;
    private string _activites = string.Empty;
    private int _dureeJours;
    private decimal _prixParPersonne;
    private string _image = string.Empty;

    public string Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public string Type
    {
        get => _type;
        set => SetProperty(ref _type, value);
    }

    public string Destination
    {
        get => _destination;
        set => SetProperty(ref _destination, value);
    }

    public string Resume
    {
        get => _resume;
        set => SetProperty(ref _resume, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public string Activites
    {
        get => _activites;
        set => SetProperty(ref _activites, value);
    }

    public int DureeJours
    {
        get => _dureeJours;
        set => SetProperty(ref _dureeJours, value);
    }

    public decimal PrixParPersonne
    {
        get => _prixParPersonne;
        set => SetProperty(ref _prixParPersonne, value);
    }

    public string Image
    {
        get => _image;
        set => SetProperty(ref _image, value);
    }

    public ObservableCollection<DepartVoyage> Departs { get; set; } = new();
}