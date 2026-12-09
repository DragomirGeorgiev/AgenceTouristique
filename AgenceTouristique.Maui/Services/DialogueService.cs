using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.Maui.Services;

public class DialogueService : IDialogueService
{
    private static Page? PageCourante =>
        Shell.Current ?? Application.Current?.Windows.FirstOrDefault()?.Page;

    public async Task AfficherAlerteAsync(string titre, string message, string bouton = "OK")
    {
        if (PageCourante is not null)
            await PageCourante.DisplayAlertAsync(titre, message, bouton);
    }

    public async Task<bool> DemanderConfirmationAsync(string titre, string message, string oui = "Oui", string non = "Non")
    {
        if (PageCourante is null)
            return false;

        return await PageCourante.DisplayAlertAsync(titre, message, oui, non);
    }
}