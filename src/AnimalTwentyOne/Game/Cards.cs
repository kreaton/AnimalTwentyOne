using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AnimalTwentyOne.Game;

/// <summary>Sends an enum to and from JavaScript by name, for example "playerBust".</summary>
public sealed class CamelCaseEnumConverter<T>() : JsonStringEnumConverter<T>(JsonNamingPolicy.CamelCase)
    where T : struct, Enum;

[JsonConverter(typeof(CamelCaseEnumConverter<GameMode>))]
public enum GameMode
{
    /// <summary>Animal cards numbered 1-12. The player's total is shown.</summary>
    Easy,

    /// <summary>Standard 52-card deck with blackjack values. The total stays hidden.</summary>
    Hard
}

/// <param name="Suit">Animal name in easy mode, French suit name in hard mode.</param>
/// <param name="Color">"red" or "black".</param>
/// <param name="Rank">1-12 in easy mode, 1 (ace) - 13 (king) in hard mode.</param>
public sealed record Card(string Suit, string Color, int Rank);

public static class Deck
{
    // To change an animal, edit it here, in ANIMALS in wwwroot/js/cards.js and in suits in wwwroot/js/texts.js.
    private static readonly (string Suit, string Color)[] AnimalSuits =
        [("fox", "red"), ("pig", "red"), ("panda", "black"), ("penguin", "black")];

    private static readonly (string Suit, string Color)[] PlayingSuits =
        [("hearts", "red"), ("diamonds", "red"), ("spades", "black"), ("clubs", "black")];

    public static List<Card> CreateShuffled(GameMode mode)
    {
        var (suits, highestRank) = mode == GameMode.Easy ? (AnimalSuits, 12) : (PlayingSuits, 13);

        var cards = (from suit in suits
                     from rank in Enumerable.Range(1, highestRank)
                     select new Card(suit.Suit, suit.Color, rank)).ToArray();

        RandomNumberGenerator.Shuffle(cards.AsSpan());
        return [.. cards];
    }
}

public static class Scoring
{
    public const int Target = 21;

    /// <summary>
    /// Easy: every card counts as the number printed on it.
    /// Hard: face cards count 10, and an ace counts 11 unless that would go over 21.
    /// </summary>
    public static int Total(GameMode mode, IEnumerable<Card> hand)
    {
        var cards = hand.ToList();
        if (mode == GameMode.Easy)
            return cards.Sum(c => c.Rank);

        var total = cards.Sum(c => Math.Min(c.Rank, 10));
        // At most one ace can count as 11, because two would already be 22.
        return cards.Any(c => c.Rank == 1) && total + 10 <= Target ? total + 10 : total;
    }
}
