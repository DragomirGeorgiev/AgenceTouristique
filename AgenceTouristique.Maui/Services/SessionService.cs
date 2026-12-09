using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.Maui.Services;

public class SessionService : ISessionService
{
    public Utilisateur? UtilisateurCourant { get; set; }
    public bool EstConnecte => UtilisateurCourant is not null;
    public void Deconnecter() => UtilisateurCourant = null;
}