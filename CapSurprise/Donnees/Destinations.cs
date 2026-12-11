using CapSurprise.Modeles;

namespace CapSurprise.Donnees;

/// <summary>Les villes proposées, découvertes en cartes postales une fois la mission réussie.</summary>
public static class Destinations
{
    public static IEnumerable<Destination> Proposees =>
        Toutes.Where(d => Voyage.DestinationsProposees.Contains(d.Id));

    public static Destination Get(DestinationId id) => Toutes.Single(d => d.Id == id);

    public static readonly Destination[] Toutes =
    [
        new(DestinationId.Londres, "Londres", "Royaume-Uni", "LHR", "💂",
            [
                "Un thé à 17 h, avec scones et clotted cream",
                "Le tour de la ville à l'étage d'un bus rouge",
                "Big Ben, Buckingham et la relève de la garde",
                "Des marchés, des musées gratuits… et sûrement un peu de pluie",
            ],
            "Mind the gap… sauf entre nous deux."),

        new(DestinationId.Porto, "Porto", "Portugal", "OPO", "🍷",
            [
                "Une dégustation dans les caves, au bord du Douro",
                "Le pont de fer à deux étages, signé par l'associé de Gustave Eiffel",
                "Des façades couvertes d'azulejos bleus et blancs",
                "Des pastéis de nata tout chauds au petit-déjeuner",
            ],
            "Obrigado por dizer sim."),

        new(DestinationId.Rome, "Rome", "Italie", "FCO", "🏛️",
            [
                "Une pièce dans la fontaine de Trevi, pour être sûrs de revenir",
                "Le Colisée, le Forum et 2 000 ans d'histoire",
                "Des carbonara dans leur ville natale",
                "Un gelato sur chaque place",
            ],
            "Ti amo, oggi e per sempre."),

        new(DestinationId.Barcelone, "Barcelone", "Espagne", "BCN", "🏖️",
            [
                "La Sagrada Família, en chantier depuis 1882",
                "Le parc Güell et les mosaïques de Gaudí",
                "Des tapas et une sangria en terrasse",
                "Une balade sur la plage de la Barceloneta",
            ],
            "T'estimo. (Je t'aime, en catalan.)"),
    ];
}
