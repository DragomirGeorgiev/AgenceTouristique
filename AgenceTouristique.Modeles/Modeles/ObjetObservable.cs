using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AgenceTouristique.Modeles.Modeles;

public abstract class ObjetObservable : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(ref T champ, T valeur, [CallerMemberName] string? nomPropriete = null)
    {
        if (EqualityComparer<T>.Default.Equals(champ, valeur))
            return false;

        champ = valeur;
        OnPropertyChanged(nomPropriete);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? nomPropriete = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomPropriete));
    }
}