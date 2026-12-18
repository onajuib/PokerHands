using System.Text.RegularExpressions;
using FluentValidation;

namespace PokerHands.Bll;

public class PlayerHandValidator : AbstractValidator<PlayerHand>
{
    private const int CardsPerHand = 5;

    // Rank 2-9, T, J, Q, K or A, then suit C, D, H or S. For example "AS" or "TD".
    private static readonly Regex CardFormat = new("^[2-9TJQKA][CDHS]$", RegexOptions.IgnoreCase);

    public PlayerHandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(h => h.PlayerName).NotEmpty();
        RuleFor(h => h.Cards)
            .NotNull()
            .Must(cards => cards.Count == CardsPerHand)
            .WithMessage($"A hand must have exactly {CardsPerHand} cards.");
        RuleForEach(h => h.Cards)
            .NotEmpty()
            .Matches(CardFormat)
            .WithMessage("'{PropertyValue}' is not a valid card. Use a rank (2-9, T, J, Q, K, A) then a suit (C, D, H, S), e.g. 'AS'.");
    }
}
