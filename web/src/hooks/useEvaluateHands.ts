import { useRef, useState } from "react";
import { evaluateHands } from "../api/evaluateHands";
import type { PlayerHand, RankedHand } from "../models/types";

export function useEvaluateHands() {
  const [rankings, setRankings] = useState<RankedHand[]>([]);
  const [errors, setErrors] = useState<string[]>([]);
  const [loading, setLoading] = useState(false);
  const latestRequest = useRef(0);

  async function submit(hands: PlayerHand[]) {
    const request = ++latestRequest.current;
    const isLatest = () => request === latestRequest.current;

    setLoading(true);
    setRankings([]);
    setErrors([]);

    try {
      const result = await evaluateHands(hands);
      if (!isLatest()) return;

      if (result.ok) {
        setRankings(result.rankings);
      } else {
        setErrors(result.errors);
      }
    } catch {
      if (isLatest()) setErrors(["Could not reach the server. Please try again."]);
    } finally {
      if (isLatest()) setLoading(false);
    }
  }

  const clear = () => {
    latestRequest.current++;
    setRankings([]);
    setErrors([]);
    setLoading(false);
  };

  return { rankings, errors, loading, submit, clear };
}
