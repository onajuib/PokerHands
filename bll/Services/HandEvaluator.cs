using PokerHands.Bll.Models;

namespace PokerHands.Bll.Services;

public class HandEvaluator : IHandEvaluator
{
    private static readonly Rank[] AceLowStraight = [Rank.Ace, Rank.Five, Rank.Four, Rank.Three, Rank.Two];

    public Hand Evaluate(PlayerHand playerHand)
    {
        var cards = playerHand.Cards.Select(c => c.ToUpperInvariant()).ToList();
        var groups = GroupByRank(cards);
        var straightHigh = StraightHigh(groups);

        var category = Categorize(groups, IsFlush(cards), straightHigh is not null);
        var tieBreakers = TieBreakers(groups, straightHigh);

        return new Hand(playerHand.PlayerName.Trim(), category, tieBreakers);
    }

    private static List<RankGroup> GroupByRank(List<string> cards) =>
        cards
            .GroupBy(c => ParseRank(c[0]))
            .Select(g => new RankGroup(g.Key, g.Count()))
            .OrderByDescending(g => g.Count)
            .ThenByDescending(g => g.Rank)
            .ToList();

    private static Rank ParseRank(char rank) => rank switch
    {
        'T' => Rank.Ten,
        'J' => Rank.Jack,
        'Q' => Rank.Queen,
        'K' => Rank.King,
        'A' => Rank.Ace,
        _ => (Rank)(rank - '0')
    };

    private static bool IsFlush(List<string> cards) => cards.Select(c => c[1]).Distinct().Count() == 1;

    private static Rank? StraightHigh(List<RankGroup> groups)
    {
        if (groups.Count != 5) return null;

        var ranks = groups.Select(g => g.Rank).ToList();
        if (ranks[0] - ranks[4] == 4) return ranks[0];

        return ranks.SequenceEqual(AceLowStraight) ? Rank.Five : null;
    }

    private static HandCategory Categorize(List<RankGroup> groups, bool isFlush, bool isStraight)
    {
        var largest = groups[0].Count;
        var second = groups[1].Count;

        if (isStraight && isFlush) return HandCategory.StraightFlush;
        if (largest == 4) return HandCategory.FourOfAKind;
        if (largest == 3 && second == 2) return HandCategory.FullHouse;
        if (isFlush) return HandCategory.Flush;
        if (isStraight) return HandCategory.Straight;
        if (largest == 3) return HandCategory.ThreeOfAKind;
        if (largest == 2 && second == 2) return HandCategory.TwoPair;
        if (largest == 2) return HandCategory.OnePair;
        return HandCategory.HighCard;
    }

    private static IReadOnlyList<Rank> TieBreakers(List<RankGroup> groups, Rank? straightHigh) =>
        straightHigh is { } high ? [high] : groups.Select(g => g.Rank).ToList();

    private record RankGroup(Rank Rank, int Count);
}
