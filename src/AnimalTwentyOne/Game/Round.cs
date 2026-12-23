using System.Text.Json.Serialization;

namespace AnimalTwentyOne.Game;

[JsonConverter(typeof(CamelCaseEnumConverter<Outcome>))]
public enum Outcome { None, Player, Dealer, Tie }

[JsonConverter(typeof(CamelCaseEnumConverter<Reason>))]
public enum Reason { None, Higher, PlayerBust, DealerBust, Blackjack, Equal }

/// <summary>What the browser may see. The dealer's face-down card is sent as null.</summary>
public sealed record RoundView(
    GameMode Mode,
    bool Finished,
    IReadOnlyList<Card> Player,
    int? PlayerTotal,
    IReadOnlyList<Card?> Dealer,
    int? DealerTotal,
    Outcome Outcome,
    Reason Reason);

/// <summary>One round of 21 against the computer dealer.</summary>
public sealed class Round
{
    private const int DealerStandsAt = 17;

    private readonly List<Card> _deck;
    private readonly List<Card> _player = [];
    private readonly List<Card> _dealer = [];
    private Outcome _outcome = Outcome.None;
    private Reason _reason = Reason.None;

    public GameMode Mode { get; }

    public Round(GameMode mode) : this(mode, Deck.CreateShuffled(mode)) { }

    /// <param name="deck">Cards in the order they are dealt. Lets tests stack the deck.</param>
    public Round(GameMode mode, List<Card> deck)
    {
        Mode = mode;
        _deck = deck;
        DealOpeningHand(_player);
        DealOpeningHand(_dealer);

        var playerHas21 = Total(_player) == Scoring.Target;
        var dealerHas21 = Total(_dealer) == Scoring.Target;

        if (mode == GameMode.Hard && (playerHas21 || dealerHas21))
        {
            // A two-card 21 is a blackjack and ends the round at once.
            _outcome = playerHas21 && dealerHas21 ? Outcome.Tie
                     : playerHas21 ? Outcome.Player
                     : Outcome.Dealer;
            _reason = _outcome == Outcome.Tie ? Reason.Equal : Reason.Blackjack;
        }
        else if (playerHas21)
        {
            PlayDealer();
        }
    }

    private bool Finished => _outcome != Outcome.None;

    public RoundView Hit()
    {
        if (!Finished)
        {
            _player.Add(Draw());
            var total = Total(_player);
            if (total > Scoring.Target)
                (_outcome, _reason) = (Outcome.Dealer, Reason.PlayerBust);
            else if (total == Scoring.Target)
                PlayDealer(); // Nobody wants another card on 21.
        }
        return GetView();
    }

    public RoundView Stand()
    {
        if (!Finished)
            PlayDealer();
        return GetView();
    }

    private void DealOpeningHand(List<Card> hand)
    {
        hand.Add(Draw());

        // Animal cards go up to 12, so two of them could be 22-24. Losing before
        // making a choice is no fun, so skip any second card that would go over 21.
        var index = _deck.FindIndex(c => Total([.. hand, c]) <= Scoring.Target);
        hand.Add(_deck[index]);
        _deck.RemoveAt(index);
    }

    private void PlayDealer()
    {
        while (Total(_dealer) < DealerStandsAt)
            _dealer.Add(Draw());

        var player = Total(_player);
        var dealer = Total(_dealer);

        (_outcome, _reason) =
            dealer > Scoring.Target ? (Outcome.Player, Reason.DealerBust)
            : player > dealer ? (Outcome.Player, Reason.Higher)
            : dealer > player ? (Outcome.Dealer, Reason.Higher)
            : (Outcome.Tie, Reason.Equal);
    }

    private Card Draw()
    {
        var card = _deck[0];
        _deck.RemoveAt(0);
        return card;
    }

    private int Total(IEnumerable<Card> hand) => Scoring.Total(Mode, hand);

    public RoundView GetView() => new(
        Mode,
        Finished,
        [.. _player],
        // In hard mode the player has to add up the cards, so the total isn't sent until the end.
        Mode == GameMode.Easy || Finished ? Total(_player) : null,
        Finished ? [.. _dealer] : [_dealer[0], null],
        Finished ? Total(_dealer) : null,
        _outcome,
        _reason);
}
