using FluentValidation;

namespace PokerHands.Bll;

public class PokerHandsRequestValidator : AbstractValidator<PokerHandsRequest>
{
    private const int MinimumHands = 2;

    public PokerHandsRequestValidator(IValidator<PlayerHand> handValidator)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(r => r.Hands)
            .NotNull()
            .Must(hands => hands.Count >= MinimumHands)
            .WithMessage($"At least {MinimumHands} hands are needed.")
            .Must(HaveUniquePlayerNames)
            .WithMessage("Player names must be unique.")
            .Must(HaveUniqueCards)
            .WithMessage("A card cannot appear more than once.");
        RuleForEach(r => r.Hands).NotNull().SetValidator(handValidator);
    }

    private static bool HaveUniquePlayerNames(IReadOnlyList<PlayerHand> hands) =>
        AreUnique(hands.Select(h => h?.PlayerName));

    private static bool HaveUniqueCards(IReadOnlyList<PlayerHand> hands) =>
        AreUnique(hands.SelectMany(h => h?.Cards ?? []));

    // Ignores blanks (the hand validator reports those) and compares trimmed, case-insensitive.
    private static bool AreUnique(IEnumerable<string?> values)
    {
        var present = values.Where(v => !string.IsNullOrWhiteSpace(v)).Select(v => v!.Trim()).ToList();
        return present.Distinct(StringComparer.OrdinalIgnoreCase).Count() == present.Count;
    }
}
