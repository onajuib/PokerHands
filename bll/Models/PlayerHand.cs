namespace PokerHands.Bll.Models;

public record PlayerHand(string PlayerName, IReadOnlyList<string> Cards);
