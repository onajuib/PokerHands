using PokerHands.Bll.Models;
using PokerHands.Bll.Services;

namespace PokerHands.Bll.Tests.Services;

public class HandEvaluatorTests
{
    private static Hand Evaluate(params string[] cards) => new HandEvaluator().Evaluate(new PlayerHand("Player", cards));

    [Theory]
    [InlineData(HandCategory.HighCard, new[] { "2H", "3D", "5S", "9C", "KD" })]
    [InlineData(HandCategory.OnePair, new[] { "2H", "2D", "5S", "9C", "KD" })]
    [InlineData(HandCategory.TwoPair, new[] { "2H", "2D", "5S", "5C", "KD" })]
    [InlineData(HandCategory.ThreeOfAKind, new[] { "2H", "2D", "2S", "9C", "KD" })]
    [InlineData(HandCategory.Straight, new[] { "5H", "6D", "7S", "8C", "9D" })]
    [InlineData(HandCategory.Straight, new[] { "AH", "2D", "3S", "4C", "5D" })]
    [InlineData(HandCategory.Flush, new[] { "2H", "4H", "6H", "8H", "TH" })]
    [InlineData(HandCategory.FullHouse, new[] { "2H", "2D", "2S", "9C", "9D" })]
    [InlineData(HandCategory.FourOfAKind, new[] { "2H", "2D", "2S", "2C", "KD" })]
    [InlineData(HandCategory.StraightFlush, new[] { "TH", "JH", "QH", "KH", "AH" })]
    public void Evaluate_FindsCategory(HandCategory expected, string[] cards)
    {
        Assert.Equal(expected, Evaluate(cards).Category);
    }

    [Fact]
    public void LowercaseCards_AreEvaluated()
    {
        Assert.Equal(HandCategory.StraightFlush, Evaluate("th", "jh", "qh", "kh", "ah").Category);
    }

    [Fact]
    public void HigherTrips_Win()
    {
        var kings = Evaluate("KH", "KD", "KS", "2C", "3D");
        var nines = Evaluate("9H", "9D", "9S", "AC", "QD");

        Assert.True(kings.CompareTo(nines) > 0);
    }

    [Fact]
    public void SamePair_HigherKickerWins()
    {
        var kingKicker = Evaluate("9H", "9D", "KS", "4C", "2D");
        var queenKicker = Evaluate("9C", "9S", "QD", "4H", "2C");

        Assert.True(kingKicker.CompareTo(queenKicker) > 0);
    }

    [Fact]
    public void AceLowStraight_LosesToSixHighStraight()
    {
        var aceLow = Evaluate("AH", "2D", "3S", "4C", "5D");
        var sixHigh = Evaluate("2H", "3D", "4S", "5C", "6D");

        Assert.True(aceLow.CompareTo(sixHigh) < 0);
    }
}
