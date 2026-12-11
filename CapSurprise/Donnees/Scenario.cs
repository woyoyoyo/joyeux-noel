using CapSurprise.Modeles;

namespace CapSurprise.Donnees;

/// <summary>Un vol du tableau de Heathrow. Refus = message drôle si elle le choisit.</summary>
public sealed record VolDepart(string Heure, string Numero, string Ville, bool Bon, string Refus);

/// <summary>Une étape de la mission et le morceau du cadeau qu'elle rapporte.</summary>
public sealed record Escale(string Nom, string? Tampon, string RecompenseEmoji, string RecompenseTitre, string RecompenseTexte);

/// <summary>Un indice d'un lutin pour la grille logique de Rome.</summary>
public sealed record IndiceLutin(string Emoji, string Nom, string Texte);

/// <summary>
/// « Le Père Noël s'est cassé la figure » : il est tombé du traîneau et le cadeau de Bénédicte
/// s'est déchiré en 5 morceaux. Les codes sont calculés depuis Voyage.cs pour rester cohérents
/// avec la carte imprimée.
/// </summary>
public static class Scenario
{
    // --- 1. Boîte noire : LONDRES écrit « avec une lettre d'avance » -------
    public const string VilleGps = "LONDRES";
    public static string MessageGps => Chiffrer(VilleGps);

    private static string Chiffrer(string texte) =>
        new(texte.Select(c => c == 'Z' ? 'A' : c is >= 'A' and < 'Z' ? (char)(c + 1) : c).ToArray());

    // --- 2. Londres : l'heure de la carte (Paris) moins une heure -------------
    public static string CodeLondres => $"{(Voyage.HeureCarte + 23) % 24:00}{Voyage.MinuteCarte:00}";

    // --- 3. Heathrow : la douane (questions perso), puis OBRIGADO + date du mariage ---
    public static readonly Etape[] Douane =
    [
        new("🍸", $"Où as-tu rencontré {Voyage.Signature} ?",
            ["instant"],
            "Un endroit où l'on boit un verre… et dont le nom dure une seconde.",
            "Rencontre : à l'Instant ✔"),
        new("💍", $"Quel jour as-tu épousé {Voyage.Signature} ? (le jour et le mois)",
            ["22 08", "22 8", "2208", "22 aout"],
            "Fin de l'été 2026. Un 22.",
            "Mariage : le 22/08 ✔"),
        new("🎢", $"À Cracovie, dans quel parc d'attractions as-tu hurlé avec {Voyage.Signature} ?",
            ["energylandia", "energy landia", "energyland", "energy land", "energilandia"],
            "Énergie… en anglais… + « landia ».",
            "Cracovie : Energylandia ✔"),
    ];

    public static readonly VolDepart[] Departs =
    [
        new("06:50", "YY 1358", "Cracovie", false,
            "Cracovie ? Le Père Noël a encore la nausée depuis les montagnes russes d'Energylandia."),
        new("07:15", "YY 1508", "Lisbonne", false,
            "Lisbonne : déjà fait ! Et la chambre était si petite que la hotte a dormi dans le couloir."),
        new("08:05", "YY 0917", "Dublin", false,
            "Dublin ? Il y pleut autant qu'à Londres. Le Père Noël refuse catégoriquement."),
        new("08:30", "YY 4412", "Bruxelles", false,
            "Bruxelles : déjà fait. Le Père Noël a mangé trois cornets de frites chez Antoine, il ne passe plus la porte."),
        new("09:10", "YY 2208", "Porto", true, ""),
        new("09:45", "YY 2222", "Québec", false,
            "Québec ? Justin vous attend encore avec le quad à 6 roues. Pas cette fois !"),
        new("10:50", "YY 2802", "Madrid", false,
            "Madrid ? On ne dit pas « obrigado » en Espagne."),
        new("11:25", "YY 6631", "Édimbourg", false,
            "Embarquement refusé : neuf rennes en cabine, c'est non."),
        new("11:55", "YY 5061", "Prague", false,
            "Prague ? Le Père Noël s'y est perdu en 2019. Il a le sens de l'orientation de Bénédicte."),
    ];

    // --- 4. Porto : traduire les molettes, compter la frise --------------------
    public static string CodePorto => string.Concat(Voyage.FriseCarte.Select(f => f.Nombre));

    // --- 5. Rome : grille logique des 3 lutins plongeurs, grille de la carte, à l'envers ---
    /// <summary>Les pièces possibles, et le bon ordre de gauche à droite.</summary>
    public static readonly string[] SymbolesPieces = ["⭐", "❄️", "🍪"];
    public static readonly string[] OrdrePieces = ["⭐", "❄️", "🍪"];

    public static readonly IndiceLutin[] IndicesRome =
    [
        new("🧝", "Pépin", "L'étoile était tout à gauche. Facile, elle brillait."),
        new("🧝‍♀️", "Lulu", "Le biscuit n'était pas au milieu. Ça, j'en suis sûre."),
        new("🧝‍♂️", "Gaston", "Moi, je ne me souviens de rien : j'avais de l'eau dans les oreilles."),
    ];

    /// <summary>Identifiant de la grille de Rome dans Progression.EnigmesResolues.</summary>
    public const int GrilleRome = 20;

    /// <summary>Identifiants des questions de la douane dans Progression.EnigmesResolues.</summary>
    public const int PremiereQuestionDouane = 10;

    public static string CodeRome =>
        new(OrdrePieces.Select(s => (char)('0' + Voyage.GrilleDuLutin.First(g => g.Symbole == s).Chiffre)).ToArray());

    // --- 6. Barcelone : le carré magique de la Sagrada Família (total 33) ----------
    public static readonly int[][] CarreMagique =
    [
        [1, 14, 14, 4],
        [11, 7, 6, 9],
        [8, 10, 10, 5],
        [13, 2, 3, 15],
    ];

    public static readonly (int Ligne, int Colonne)[] CasesCachees = [(0, 1), (3, 0)];

    public static string SolutionCarre => string.Join(" · ", CasesCachees.Select(c => CarreMagique[c.Ligne][c.Colonne]));

    // --- Le cadeau : 5 morceaux, dans l'ordre où ils se recollent ------------------
    public static readonly string[] CadeauAssemble = ["CITY", "TRIP", "3 JOURS", "2 PASSAGERS", "YOYO AIRLINE"];

    // --- Les étapes --------------------------------------------------------------
    // Les morceaux restent mystérieux pendant le jeu : les mots n'apparaissent qu'une fois tout recollé.
    public static readonly Escale[] Escales =
    [
        new("Boîte noire", null, "📍", "Point de chute : Londres !",
            "Le Père Noël visait ta cheminée. Il a atterri à Londres. Coincé dans la boîte noire : "
            + "un premier morceau de ton cadeau, roulé en boule. Impossible de deviner ce que c'est."),
        new("Londres", "LHR", "🎒", "Sac ouvert !",
            "Dedans : une écharpe trempée, un mince pie écrasé… et un 2e morceau de ton cadeau, collé au mince pie. "
            + "Le Père Noël file à l'aéroport avec un parapluie retourné."),
        new("Heathrow", null, "✈️", "Embarquement immédiat !",
            "Le douanier rend la hotte, avec le 3e morceau. Le Père Noël est assis au rang 12, "
            + "entre un rugbyman et un bébé qui pleure. Direction Porto."),
        new("Porto", "OPO", "🧳", "Consigne ouverte !",
            "Dans la consigne : le 4e morceau, et un post-it du Père Noël : "
            + "« Faire un vœu à Trevi. NE PAS lancer le cadeau avec la pièce. »"),
        new("Rome", "FCO", "🪙", "Coffret ouvert !",
            "Au fond du coffret, le 5e et dernier morceau, un peu mouillé. Le pigeon a l'air déçu. "
            + "Mais le Père Noël est reparti avec le scotch… direction Barcelone."),
        new("Barcelone", "BCN", "🎁", "", ""),
    ];

    public static int NbMorceaux => CadeauAssemble.Length;
}
