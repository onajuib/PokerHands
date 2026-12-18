namespace PokerHands.Bll.Models;

public record Hand(string PlayerName, HandCategory Category, IReadOnlyList<Rank> TieBreakers) : IComparable<Hand>
{
    public bool Beats(Hand other) => CompareTo(other) > 0;

    public int CompareTo(Hand? other)
    {
        if (other is null) return 1;

        if (Category != other.Category) return Category.CompareTo(other.Category);

        return CompareTieBreakers(other);
    }

    private int CompareTieBreakers(Hand other)
    {
        const int tie = 0;

        var resultPerCard = TieBreakers.Zip(other.TieBreakers, (mine, theirs) => mine.CompareTo(theirs));
        var firstDifference = resultPerCard.FirstOrDefault(result => result != tie, tie);

        return firstDifference;
    }

    public override string ToString() => $"{PlayerName}: {Category} [{string.Join(", ", TieBreakers)}]";
}
