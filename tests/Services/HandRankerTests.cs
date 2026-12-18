using PokerHands.Bll.Models;
using PokerHands.Bll.Services;

namespace PokerHands.Bll.Tests.Services;

public class HandRankerTests
{
    private readonly HandRanker _ranker = new(new HandEvaluator());

    [Fact]
    public void Rank_OrdersBestHandFirst()
    {
        var result = _ranker.Rank([
            new("Alice", ["2H", "3D", "5S", "9C", "KD"]),
            new("Bob", ["2C", "2D", "4S", "8C", "AH"])
        ]);

        Assert.Equal(new RankedHand("Bob", "OnePair", 1), result[0]);
        Assert.Equal(new RankedHand("Alice", "HighCard", 2), result[1]);
    }

    [Fact]
    public void Rank_EqualHandsSharePosition()
    {
        var result = _ranker.Rank([
            new("Alice", ["2H", "3D", "5S", "9C", "KD"]),
            new("Bob", ["2C", "3H", "5D", "9S", "KH"]),
            new("Carol", ["2S", "3C", "5H", "8D", "KC"])
        ]);

        Assert.Equal([1, 1, 3], result.Select(r => r.Position));
    }
}
