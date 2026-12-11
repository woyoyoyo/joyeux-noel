using System.Globalization;
using System.Text;

namespace CapSurprise.Donnees;

/// <summary>Comparaison tolérante d'une réponse saisie au téléphone.</summary>
public static class Reponse
{
    private static readonly HashSet<string> MotsIgnores =
        ["le", "la", "les", "l", "un", "une", "des", "du", "de", "d", "a", "au", "aux", "en", "c", "est"];

    public static bool EstCorrecte(string? saisie, IEnumerable<string> attendues)
    {
        var mots = Mots(saisie);
        if (mots.Length == 0) return false;
        var texte = " " + string.Join(' ', mots) + " ";

        // La réponse peut être noyée dans une phrase : « c'est la Tamise ! »
        return attendues
            .Select(a => string.Join(' ', Mots(a)))
            .Where(a => a.Length > 0)
            .Any(a => texte.Contains(" " + a + " "));
    }

    /// <summary>Mots sans accents, en minuscules, sans articles, au singulier.</summary>
    private static string[] Mots(string? texte)
    {
        if (string.IsNullOrWhiteSpace(texte)) return [];

        var sb = new StringBuilder();
        foreach (var c in texte.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            sb.Append(char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : ' ');
        }

        return sb.ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(m => !MotsIgnores.Contains(m))
            .Select(Singulier)
            .ToArray();
    }

    private static string Singulier(string mot) =>
        mot.Length > 3 && (mot.EndsWith('s') || mot.EndsWith('x')) ? mot[..^1] : mot;
}
