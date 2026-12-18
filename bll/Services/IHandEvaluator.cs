using PokerHands.Bll.Models;

namespace PokerHands.Bll.Services;

public interface IHandEvaluator
{
    Hand Evaluate(PlayerHand playerHand);
}
