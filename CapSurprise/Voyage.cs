using CapSurprise.Modeles;

namespace CapSurprise;

/// <summary>
/// Réglages : textes, codes cachés sur la carte, destinations, billet.
/// Après un changement de code ou de carte : réimprimer la carte (page ?imprimer).
/// Le scénario (textes des scènes, énigmes) est dans Donnees/Scenario.cs et Composants/Scenes.
/// </summary>
public static class Voyage
{
    // --- Qui ? -----------------------------------------------------------
    public const string Prenom = "Bénédicte";
    public const string Signature = "Yoann";

    // --- Mission ---------------------------------------------------------
    public static readonly TimeSpan DureeMission = TimeSpan.FromMinutes(40);
    public static readonly TimeSpan PenaliteIndice = TimeSpan.FromMinutes(2);
    public static readonly TimeSpan PenaliteMauvaisVol = TimeSpan.FromMinutes(1);

    // --- Carte de Noël imprimée : elle contient les indices -----------------

    // Lettres entre crochets = imprimées en doré, elles doivent former MotDore (énigme de Heathrow).
    // La dernière phrase sert à décoder le GPS (énigme 1).
    public const string MessageCarte =
        "Joyeux Noël, mon amour ! Ce s[o]ir, le Père Noël a [b]asculé de son t[r]aîneau avec ton cadeau, " +
        "et les lutins sont complètement pan[i]qués. [G]arde bien cette carte : elle c[a]che tout ce qu'il faut " +
        "pour le recoller. Et [d]és[o]rmais, retiens bien : les lutins écrivent toujours avec une lettre d'avance.";

    public const string MotDore = "OBRIGADO";   // « merci » en portugais

    // Horloge de la carte, à l'heure de Paris (énigme de Londres : une heure de moins → 0925).
    public const int HeureCarte = 10;
    public const int MinuteCarte = 25;

    // Frise de la carte : chaque symbole imprimé N fois, mélangé (énigme de Porto → 4231).
    // Les molettes de la consigne portent leur nom en portugais, dans cet ordre.
    public static readonly (string Symbole, int Nombre, string Portugais)[] FriseCarte =
        [("🔔", 4, "sino"), ("🎄", 2, "árvore"), ("🍬", 3, "doce"), ("🧦", 1, "meia")];

    // Grille du lutin (énigme de Rome). Étoile 7, flocon 3, biscuit 8 → lu à l'envers : 837.
    public static readonly (string Symbole, int Chiffre)[] GrilleDuLutin =
        [("☃️", 4), ("⭐", 7), ("🦌", 6), ("❄️", 3), ("🕯️", 2), ("🍪", 8)];

    // --- Après la mission : le voyage ----------------------------------------
    public static readonly DestinationId[] DestinationsProposees =
        [DestinationId.Londres, DestinationId.Porto, DestinationId.Rome, DestinationId.Barcelone];

    // Mois proposés pour les dates approximatives.
    public static readonly DateOnly PremierMois = new(2027, 1, 1);
    public const int NombreDeMois = 12;

    // --- Billet final ----------------------------------------------------
    public const string Duree = "3 JOURS · 2 NUITS";
    public const string Compagnie = "YOYO AIRLINE";
    public const string Passagers = "MME LOUIS & M. LOUIS";
    public const string VilleDepart = "Paris";
    public const string CodeDepart = "CDG";
    public const string NumeroVol = "YY 2208";        // 22/08, le jour du mariage
    public const string Porte = "♥";
    public const string Siege = "À CÔTÉ DE MOI";
    public const string Classe = "JEUNES MARIÉS";
    public const string Dates = "À FIXER ENSEMBLE*";
    public const string Conditions = "*Offre soumise à condition de disponibilité des avions.";
    public const string MotDeLaFin =
        "Coche ta destination préférée, choisis une période, puis envoie ta carte d'embarquement à Yoyo Airline. Tu peux changer d'avis quand tu veux.";
}
