using FluentValidation.Results;
using PokerHands.Bll;

namespace PokerHands.Bll.Tests;

public class PokerHandsRequestValidatorTests
{
    private readonly PokerHandsRequestValidator _validator = new(new PlayerHandValidator());

    private static PlayerHand Hand(string name, string cards) => new(name, cards.Split(' '));

    private ValidationResult Validate(params PlayerHand[] hands) => _validator.Validate(new PokerHandsRequest(hands));

    [Fact]
    public void ValidHands_Pass()
    {
        var result = Validate(Hand("Alice", "2H 3D 5S 9C KD"), Hand("Bob", "2C 3H 4S 8C AH"));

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
        var result = Validate(Hand("Alice", "2H 3D 5S 9C KD"));

        Assert.Contains(result.Errors, e => e.ErrorMessage == "At least 2 hands are needed.");
    }

    [Fact]
    public void DuplicatePlayerNames_Fail_IgnoringCaseAndSpaces()
    {
        var result = Validate(Hand("Alice", "2H 3D 5S 9C KD"), Hand(" alice", "2C 3H 4S 8C AH"));

        Assert.Contains(result.Errors, e => e.ErrorMessage == "Player names must be unique.");
    }

    [Fact]
    public void DuplicateCard_Fails()
    {
        var result = Validate(Hand("Alice", "2H 3D 5S 9C KD"), Hand("Bob", "2H 3H 4S 8C AH"));

        Assert.Contains(result.Errors, e => e.ErrorMessage == "A card cannot appear more than once.");
    }

    [Theory]
    [InlineData("", "2C 3H 4S 8C AH")]      // no name
    [InlineData("Bob", "2C 3H 4S 8C")]      // 4 cards
    [InlineData("Bob", "2C 3H 4S 8C AH 7D")] // 6 cards
    [InlineData("Bob", "2C 3H 4S 8C 1X")]   // not a card
    public void InvalidHand_Fails(string name, string cards)
    {
        var result = Validate(Hand("Alice", "2H 3D 5S 9C KD"), Hand(name, cards));

        Assert.False(result.IsValid);
    }
}
