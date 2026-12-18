using FluentValidation.Results;
using PokerHands.Bll;

namespace PokerHands.Bll.Tests;

public class PokerHandsRequestValidatorTests
{
    private static readonly PlayerHand Alice = new("Alice", ["2H", "3D", "5S", "9C", "KD"]);

    private readonly PokerHandsRequestValidator _validator = new(new PlayerHandValidator());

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
