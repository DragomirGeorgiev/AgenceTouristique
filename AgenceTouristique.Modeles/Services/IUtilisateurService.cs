using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Services;

public interface IUtilisateurService
{
    Task<List<Utilisateur>> ChargerAsync();
    Task EnregistrerAsync(IEnumerable<Utilisateur> utilisateurs);
    Task<Utilisateur?> AuthentifierAsync(string courriel, string motDePasse);
    Task<bool> CourrielExisteAsync(string courriel);
    Task AjouterUtilisateurAsync(Utilisateur nouvelUtilisateur);
}