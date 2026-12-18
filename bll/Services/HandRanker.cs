using PokerHands.Bll.Models;

namespace PokerHands.Bll.Services;

public class HandRanker(IHandEvaluator evaluator) : IHandRanker
{
    public IReadOnlyList<RankedHand> Rank(IReadOnlyList<PlayerHand> playerHands)
    {
        var hands = playerHands.Select(evaluator.Evaluate).ToList();
        var bestFirst = hands.OrderByDescending(h => h);

        return bestFirst.Select(hand => ToRankedHand(hand, hands)).ToList();
    }

    private static RankedHand ToRankedHand(Hand hand, List<Hand> allHands) =>
        new(hand.PlayerName, hand.Category.ToString(), PositionOf(hand, allHands));

    private static int PositionOf(Hand hand, List<Hand> allHands)
    {
        var handsThatBeatIt = allHands.Count(other => other.Beats(hand));
        var position = handsThatBeatIt + 1;
        return position;
    }
}
