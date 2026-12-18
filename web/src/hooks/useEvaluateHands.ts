import { useState } from "react";
import { evaluateHands } from "../api/evaluateHands";
import type { PlayerHand, RankedHand } from "../models/types";

export function useEvaluateHands() {
  const [rankings, setRankings] = useState<RankedHand[]>([]);
  const [errors, setErrors] = useState<string[]>([]);
  const [loading, setLoading] = useState(false);

  async function submit(hands: PlayerHand[]) {
    setLoading(true);
    setRankings([]);
    setErrors([]);

    try {
      const result = await evaluateHands(hands);
      if (result.ok) {
        setRankings(result.rankings);
      } else {
        setErrors(result.errors);
      }
    } catch {
      setErrors(["Could not reach the server. Please try again."]);
    } finally {
      setLoading(false);
    }
  }

  const clear = () => {
    setRankings([]);
    setErrors([]);
  };

  return { rankings, errors, loading, submit, clear };
}
