using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.ViewModeles;

public abstract class BaseViewModel : ObjetObservable
{
    private bool _isBusy;
    private string _messageErreur = string.Empty;
    private string _titre = string.Empty;

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
                OnPropertyChanged(nameof(IsNotBusy));
        }
    }

    public bool IsNotBusy => !IsBusy;

    public string MessageErreur
    {
        get => _messageErreur;
        set
        {
            if (SetProperty(ref _messageErreur, value))
                OnPropertyChanged(nameof(PossedeErreur));
        }
    }

    public bool PossedeErreur => !string.IsNullOrWhiteSpace(MessageErreur);

    public string Titre
    {
        get => _titre;
        set => SetProperty(ref _titre, value);
    }

    protected void EffacerErreur()
    {
        MessageErreur = string.Empty;
    }
}