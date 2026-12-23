using System.Text.Json;
using AnimalTwentyOne.Game;

int failures = 0;
void Check(bool cond, string what) { if (!cond) { failures++; Console.WriteLine("FAIL: " + what); } }

// Cards in the order they are dealt: two to the player, two to the dealer, then the rest.
static Round Deal(GameMode mode, params int[] ranks) => new(mode, [.. ranks.Select(r => new Card("fox", "red", r))]);

// ---------- 1. decks ----------
foreach (var (mode, size) in new[] { (GameMode.Easy, 48), (GameMode.Hard, 52) })
{
    var deck = Deck.CreateShuffled(mode);
    Check(deck.Count == size && deck.Distinct().Count() == size, $"{mode}: {size} different cards");
}

// ---------- 2. card values ----------
int Hard(params int[] ranks) => Scoring.Total(GameMode.Hard, ranks.Select(r => new Card("hearts", "red", r)));
Check(Hard(1, 13) == 21, "ace and king are 21");
Check(Hard(1, 1) == 12, "two aces are 12");
Check(Hard(1, 9, 5) == 15, "an ace counts 1 when 11 is too much");
Check(Hard(11, 12, 13) == 30, "face cards count 10");

// ---------- 3. easy mode ----------
var view = Deal(GameMode.Easy, 12, 10, 9, 5, 6, 2, 10).GetView();
Check(view.Player.Select(c => c.Rank).SequenceEqual([12, 9]), "a second card that would go over 21 is skipped");
Check(view.Finished, "21 stops automatically");

for (var i = 0; i < 2000; i++)
{
    var open = new Round(GameMode.Easy).GetView();
    Check(open.Player.Take(2).Sum(c => c.Rank) <= 21, "the opening hand is never over 21");
    if (!open.Finished) Check(open.Dealer[1] is null && open.DealerTotal is null, "the dealer's second card is hidden");
}

view = Deal(GameMode.Easy, 10, 8, 10, 7, 9).Hit();
Check(view is { Outcome: Outcome.Dealer, Reason: Reason.PlayerBust, PlayerTotal: 27 }, "going over 21 loses");
view = Deal(GameMode.Easy, 10, 8, 10, 7).Stand();
Check(view is { Outcome: Outcome.Player, Reason: Reason.Higher, DealerTotal: 17 }, "18 beats 17, and the dealer stops at 17");
view = Deal(GameMode.Easy, 10, 8, 10, 6, 12).Stand();
Check(view is { Outcome: Outcome.Player, Reason: Reason.DealerBust, DealerTotal: 28 }, "the dealer takes a card on 16 and can go over");
view = Deal(GameMode.Easy, 10, 8, 9, 9).Stand();
Check(view is { Outcome: Outcome.Tie, Reason: Reason.Equal }, "the same total is a tie");

// ---------- 4. hard mode ----------
view = Deal(GameMode.Hard, 1, 13, 10, 9).GetView();
Check(view is { Outcome: Outcome.Player, Reason: Reason.Blackjack }, "blackjack wins at once");
view = Deal(GameMode.Hard, 10, 9, 1, 12).GetView();
Check(view is { Outcome: Outcome.Dealer, Reason: Reason.Blackjack }, "the dealer's blackjack wins at once");
view = Deal(GameMode.Hard, 1, 13, 1, 12).GetView();
Check(view is { Outcome: Outcome.Tie }, "two blackjacks are a tie");
var hard = Deal(GameMode.Hard, 10, 8, 10, 7);
Check(hard.GetView().PlayerTotal is null, "the total is hidden while playing");
Check(hard.Stand().PlayerTotal == 18, "the total is shown at the end");

// ---------- 5. what JavaScript gets ----------
var json = JsonSerializer.Serialize(Deal(GameMode.Easy, 10, 8, 10, 7, 9).Hit(), JsonSerializerOptions.Web);
Check(json.Contains("\"mode\":\"easy\"") && json.Contains("\"reason\":\"playerBust\""), "enums are sent as camelCase names");

Console.WriteLine(failures == 0 ? "All checks passed." : $"{failures} check(s) failed.");
return failures;
