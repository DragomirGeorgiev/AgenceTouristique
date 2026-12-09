namespace AgenceTouristique.Modeles.Services;

public interface IDialogueService
{
    Task AfficherAlerteAsync(string titre, string message, string bouton = "OK");
    Task<bool> DemanderConfirmationAsync(string titre, string message, string oui = "Oui", string non = "Non");
}