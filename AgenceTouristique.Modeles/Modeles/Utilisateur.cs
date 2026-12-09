namespace AgenceTouristique.Modeles.Modeles;

public class Utilisateur : ObjetObservable
{
    private string _id = string.Empty;
    private string _nom = string.Empty;
    private string _prenom = string.Empty;
    private string _courriel = string.Empty;
    private int _age;
    private string _telephone = string.Empty;
    private string _adresse = string.Empty;
    private string _motDePasse = string.Empty;

    public string Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public string Nom
    {
        get => _nom;
        set
        {
            if (SetProperty(ref _nom, value))
                OnPropertyChanged(nameof(NomComplet));
        }
    }

    public string Prenom
    {
        get => _prenom;
        set
        {
            if (SetProperty(ref _prenom, value))
                OnPropertyChanged(nameof(NomComplet));
        }
    }

    public string Courriel
    {
        get => _courriel;
        set => SetProperty(ref _courriel, value);
    }

    public int Age
    {
        get => _age;
        set => SetProperty(ref _age, value);
    }

    public string Telephone
    {
        get => _telephone;
        set => SetProperty(ref _telephone, value);
    }

    public string Adresse
    {
        get => _adresse;
        set => SetProperty(ref _adresse, value);
    }

    public string MotDePasse
    {
        get => _motDePasse;
        set => SetProperty(ref _motDePasse, value);
    }

    public string NomComplet => $"{Prenom} {Nom}".Trim();
}