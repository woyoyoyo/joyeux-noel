namespace CapSurprise.Donnees;

/// <summary>Dates approximatives : un mois, et éventuellement début / milieu / fin.</summary>
public static class Calendrier
{
    private static readonly string[] NomsMois =
        ["janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août", "septembre", "octobre", "novembre", "décembre"];

    public static IEnumerable<(string Cle, string Libelle)> Mois =>
        Enumerable.Range(0, Voyage.NombreDeMois).Select(i =>
        {
            var d = Voyage.PremierMois.AddMonths(i);
            var nom = NomsMois[d.Month - 1];
            return ($"{d.Year}-{d.Month:00}", $"{char.ToUpper(nom[0])}{nom[1..]} {d.Year}");
        });

    public static readonly (string Cle, string Libelle)[] Moments =
        [("", "Tout le mois"), ("debut", "Début"), ("mi", "Milieu"), ("fin", "Fin")];

    /// <summary>Ex. « ≈ MI-MAI 2027* », ou « À FIXER ENSEMBLE* » si rien n'est choisi.</summary>
    public static string Texte(string? mois, string? moment)
    {
        if (string.IsNullOrEmpty(mois) || mois.Length != 7) return Voyage.Dates;

        var nom = NomsMois[int.Parse(mois[5..]) - 1];
        var prefixe = moment switch { "debut" => "début ", "mi" => "mi-", "fin" => "fin ", _ => "" };
        return $"≈ {prefixe}{nom} {mois[..4]}*".ToUpperInvariant();
    }
}
