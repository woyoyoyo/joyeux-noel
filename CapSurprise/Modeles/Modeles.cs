using System.Text.Json.Serialization;

namespace CapSurprise.Modeles;

public enum DestinationId { Londres, Porto, Rome, Barcelone }

/// <param name="Enigme">Le texte de l'énigme.</param>
/// <param name="Reponses">Réponses acceptées (accents, majuscules, articles et pluriels sont ignorés).</param>
/// <param name="CoupDePouce">Aide affichée à la demande.</param>
/// <param name="Indice">Ce qu'on découvre une fois l'énigme résolue.</param>
public sealed record Etape(string Emoji, string Enigme, string[] Reponses, string CoupDePouce, string Indice = "");

/// <param name="Promesses">Ce qui l'attend là-bas, au dos de la carte postale.</param>
/// <param name="Clin">Petit mot affiché sur le billet.</param>
public sealed record Destination(
    DestinationId Id,
    string Nom,
    string Pays,
    string CodeAeroport,
    string Emoji,
    string[] Promesses,
    string Clin);

/// <param name="Etiquettes">Une par molette (cadenas à chiffres). Vide pour un cadenas à lettres.</param>
/// <param name="Indices">Indices du lutin, du plus vague à la solution. Chacun coûte du temps.</param>
public sealed record CadenasDef(string Emoji, string Nom, string Description, string[] Etiquettes, bool Lettres, string Solution, string[] Indices);

/// <summary>Où elle en est, gardé dans son navigateur.</summary>
public sealed class Progression
{
    // Mission
    public bool Demarre { get; set; }
    public DateTime? Debut { get; set; }
    public int PenalitesSecondes { get; set; }
    public int Salle { get; set; }
    public List<int> EnigmesResolues { get; set; } = [];
    public List<int> IndicesSalles { get; set; } = [];
    public int? TempsFinalSecondes { get; set; }

    // Voyage
    public bool VoyageRevele { get; set; }
    public List<DestinationId> CartesRetournees { get; set; } = [];
    public bool BilletOuvert { get; set; }
    public DestinationId? Destination { get; set; }
    public string? Mois { get; set; }
    public string? Moment { get; set; }
}

[JsonSerializable(typeof(Progression))]
public sealed partial class ProgressionJson : JsonSerializerContext;
