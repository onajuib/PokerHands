using FluentValidation.Results;
using PokerHands.Bll.Models;
using PokerHands.Bll.Validation;

namespace PokerHands.Bll.Tests.Validation;

public class PokerHandsRequestValidatorTests
{
    private static readonly PlayerHand Alice = new("Alice", ["2H", "3D", "5S", "9C", "KD"]);

    private readonly PokerHandsRequestValidator _validator = new();

    private ValidationResult Validate(params PlayerHand[] hands) => _validator.Validate(new PokerHandsRequest(hands));

    [Fact]
    public void ValidHands_Pass()
    {
        var result = Validate(Alice, new("Bob", ["2C", "3H", "4S", "8C", "AH"]));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void MissingHands_Fail()
    {
        var result = _validator.Validate(new PokerHandsRequest(null!));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void OneHand_Fails()
    {
        var result = Validate(Alice);

        Assert.Contains(result.Errors, e => e.ErrorMessage == "At least 2 hands are needed.");
    }

    [Fact]
    public void DuplicatePlayerNames_Fail_IgnoringCaseAndSpaces()
    {
        var result = Validate(Alice, new(" alice", ["2C", "3H", "4S", "8C", "AH"]));

        Assert.Contains(result.Errors, e => e.ErrorMessage == "Player names must be unique.");
    }

    [Fact]
    public void DuplicateCard_Fails()
    {
        var result = Validate(Alice, new("Bob", ["2H", "3H", "4S", "8C", "AH"]));

        Assert.Contains(result.Errors, e => e.ErrorMessage == "A card cannot appear more than once.");
    }

    [Fact]
    public void NullHand_Fails()
    {
        var result = Validate(Alice, null!);

        Assert.Contains(result.Errors, e => e.PropertyName == "Hands[1]");
    }

    [Fact]
    public void MissingCards_Fail()
    {
        var result = Validate(Alice, new("Bob", null!));

        Assert.Contains(result.Errors, e => e.PropertyName == "Hands[1].Cards");
    }

    [Fact]
    public void EveryInvalidCard_IsReported()
    {
        var result = Validate(Alice, new("", ["2C", "3H", "4S", "1X", "1Y"]), new("Carol", ["", "6H", "7S", "8D", "9H"]));

        Assert.Equal(["Hands[1].PlayerName", "Hands[1].Cards[3]", "Hands[1].Cards[4]", "Hands[2].Cards[0]"],
            result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void NameLongerThan20Letters_Fails()
    {
        var result = Validate(Alice, new(new string('B', 21), ["2C", "3H", "4S", "8C", "AH"]));

        Assert.Contains(result.Errors, e => e.PropertyName == "Hands[1].PlayerName");
    }

    [Theory]
    [InlineData("", new[] { "2C", "3H", "4S", "8C", "AH" })]
    [InlineData("Bob", new[] { "2C", "3H", "4S", "8C" })]
    [InlineData("Bob", new[] { "2C", "3H", "4S", "8C", "AH", "7D" })]
    [InlineData("Bob", new[] { "2C", "3H", "4S", "8C", "1X" })]
    public void InvalidHand_Fails(string name, string[] cards)
    {
        var result = Validate(Alice, new(name, cards));

        Assert.False(result.IsValid);
    }
}
