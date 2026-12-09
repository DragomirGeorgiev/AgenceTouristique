using AgenceTouristique.Maui.Services;
using AgenceTouristique.Maui.Views;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.ViewModeles;
using Microsoft.Extensions.Logging;

namespace AgenceTouristique.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<IUtilisateurService>(_ => new XmlUtilisateurService(FileSystem.AppDataDirectory, () => InitialiseurDonneesXml.AssurerFichiersCopiesAsync()));
        builder.Services.AddSingleton<IVoyageService>(_ => new XmlVoyageService(FileSystem.AppDataDirectory, () => InitialiseurDonneesXml.AssurerFichiersCopiesAsync()));
        builder.Services.AddSingleton<IReservationService>(_ => new XmlReservationService(FileSystem.AppDataDirectory, () => InitialiseurDonneesXml.AssurerFichiersCopiesAsync()));
        builder.Services.AddSingleton<ISessionService, SessionService>();
        builder.Services.AddSingleton<IDialogueService, DialogueService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();

        builder.Services.AddTransient<ConnexionViewModel>();
        builder.Services.AddTransient<InscriptionViewModel>();

        builder.Services.AddTransient<ConnexionPage>();
        builder.Services.AddTransient<InscriptionPage>();
        builder.Services.AddTransient<VoyagesPage>();

        return builder.Build();
    }
}