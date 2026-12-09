namespace AgenceTouristique.Maui.Services;

public static class InitialiseurDonneesXml
{
    public static readonly string[] FichiersXml =
    [
        "utilisateurs.xml",
        "voyages.xml",
        "reservations.xml"
    ];

    public static async Task AssurerFichiersCopiesAsync(string? dossierDestination = null)
    {
        string cible = dossierDestination ?? FileSystem.AppDataDirectory;
        Directory.CreateDirectory(cible);

        foreach (string nomFichier in FichiersXml)
        {
            string cheminDestination = Path.Combine(cible, nomFichier);
            if (File.Exists(cheminDestination))
                continue;

            await using Stream fluxPackage = await OuvrirDepuisPackageAsync(nomFichier);
            await using FileStream fluxSortie = File.Create(cheminDestination);
            await fluxPackage.CopyToAsync(fluxSortie);
        }
    }

    private static async Task<Stream> OuvrirDepuisPackageAsync(string nomFichier)
    {
        try
        {
            return await FileSystem.OpenAppPackageFileAsync($"Data/{nomFichier}");
        }
        catch
        {
            return await FileSystem.OpenAppPackageFileAsync(nomFichier);
        }
    }
}