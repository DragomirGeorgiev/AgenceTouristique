using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.Maui.Services;

public class NavigationService : INavigationService
{
    public Task AllerVersAsync(string route, IDictionary<string, object>? parametres = null)
    {
        if (parametres is null)
            return Shell.Current.GoToAsync(route);

        return Shell.Current.GoToAsync(route, parametres);
    }

    public Task RetourAsync() => Shell.Current.GoToAsync("..");
}