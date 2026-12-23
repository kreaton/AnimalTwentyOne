using AnimalTwentyOne.Game;
using Microsoft.JSInterop;

namespace AnimalTwentyOne;

/// <summary>What wwwroot/js/app.js calls. There is one player, so one round at a time.</summary>
public static class GameApi
{
    private static Round? _round;

    [JSInvokable]
    public static RoundView NewRound(GameMode mode) => (_round = new Round(mode)).GetView();

    [JSInvokable]
    public static RoundView Hit() => Current.Hit();

    [JSInvokable]
    public static RoundView Stand() => Current.Stand();

    private static Round Current => _round ?? throw new InvalidOperationException("No round has been started.");
}
