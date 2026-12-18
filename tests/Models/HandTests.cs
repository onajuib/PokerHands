using PokerHands.Bll.Models;

namespace PokerHands.Bll.Tests.Models;

public class HandTests
{
    private static Hand Hand(HandCategory category, params Rank[] tieBreakers) => new("Player", category, tieBreakers);

    [Fact]
    public void HigherCategory_Beats_LowerCategory()
    {
        var pair = Hand(HandCategory.OnePair, Rank.Two, Rank.Five, Rank.Four, Rank.Three);
        var highCard = Hand(HandCategory.HighCard, Rank.Ace, Rank.King, Rank.Queen, Rank.Jack, Rank.Nine);

        Assert.True(pair.Beats(highCard));
        Assert.False(highCard.Beats(pair));
    }

    [Fact]
    public void SameCategory_FirstDifferentTieBreaker_Decides()
    {
        var kingKicker = Hand(HandCategory.OnePair, Rank.Nine, Rank.King, Rank.Four, Rank.Two);
        var queenKicker = Hand(HandCategory.OnePair, Rank.Nine, Rank.Queen, Rank.Four, Rank.Two);

        Assert.True(kingKicker.Beats(queenKicker));
        Assert.False(queenKicker.Beats(kingKicker));
    }

    [Fact]
    public void SameCategoryAndTieBreakers_IsATie()
    {
        var first = Hand(HandCategory.Flush, Rank.King, Rank.Ten, Rank.Eight, Rank.Five, Rank.Two);
        var second = Hand(HandCategory.Flush, Rank.King, Rank.Ten, Rank.Eight, Rank.Five, Rank.Two);

        Assert.Equal(0, first.CompareTo(second));
        Assert.False(first.Beats(second));
    }

    [Fact]
    public void AnyHand_ComparesAboveNull()
    {
        var hand = Hand(HandCategory.HighCard, Rank.Seven, Rank.Five, Rank.Four, Rank.Three, Rank.Two);

        Assert.True(hand.CompareTo(null) > 0);
    }
}
