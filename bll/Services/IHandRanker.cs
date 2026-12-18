using PokerHands.Bll.Models;

namespace PokerHands.Bll.Services;

public interface IHandRanker
{
    IReadOnlyList<RankedHand> Rank(IReadOnlyList<PlayerHand> playerHands);
}
