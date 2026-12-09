namespace AgenceTouristique.Modeles.Services;

public interface INavigationService
{
    Task AllerVersAsync(string route, IDictionary<string, object>? parametres = null);
    Task RetourAsync();
}