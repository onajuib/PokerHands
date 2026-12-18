using System.Text.RegularExpressions;
using FluentValidation;
using PokerHands.Bll.Models;

namespace PokerHands.Bll.Validation;

public class PokerHandsRequestValidator : AbstractValidator<PokerHandsRequest>
{
    private const int MinimumHands = 2;
    private const int CardsPerHand = 5;
    private const int MaxNameLength = 20;
    private static readonly Regex CardFormat = new("^[2-9TJQKA][CDHS]$", RegexOptions.IgnoreCase);

    public PokerHandsRequestValidator()
    {
        RuleFor(r => r.Hands)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .Must(hands => hands.Count >= MinimumHands)
            .WithMessage($"At least {MinimumHands} hands are needed.")
            .Must(HaveUniquePlayerNames)
            .WithMessage("Player names must be unique.")
            .Must(HaveUniqueCards)
            .WithMessage("A card cannot appear more than once.");

        RuleForEach(r => r.Hands).NotNull().ChildRules(hand =>
        {
            hand.RuleFor(h => h.PlayerName).NotEmpty().MaximumLength(MaxNameLength);
            hand.RuleFor(h => h.Cards)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .Must(cards => cards.Count == CardsPerHand)
                .WithMessage($"A hand must have exactly {CardsPerHand} cards.");
            hand.RuleForEach(h => h.Cards)
                .Must(card => card is not null && CardFormat.IsMatch(card))
                .WithMessage("'{PropertyValue}' is not a valid card. Use a rank (2-9, T, J, Q, K, A) then a suit (C, D, H, S), e.g. 'AS'.");
        });
    }

    private static bool HaveUniquePlayerNames(IReadOnlyList<PlayerHand> hands) =>
        AreUnique(hands.Select(h => h?.PlayerName));

    private static bool HaveUniqueCards(IReadOnlyList<PlayerHand> hands) =>
        AreUnique(hands.SelectMany(h => h?.Cards ?? []));

    private static bool AreUnique(IEnumerable<string?> values)
    {
        var present = values.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v!.Trim()).ToList();
        return present.Distinct(StringComparer.OrdinalIgnoreCase).Count() == present.Count;
    }
}
