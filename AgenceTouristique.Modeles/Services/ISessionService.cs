using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Services;

public interface ISessionService
{
    Utilisateur? UtilisateurCourant { get; set; }
    bool EstConnecte { get; }
    void Deconnecter();
}