import type { PlayerHand, RankedHand, ValidationError } from "../models/types";

export type EvaluateResult = { ok: true; rankings: RankedHand[] } | { ok: false; errors: string[] };

export async function evaluateHands(hands: PlayerHand[]): Promise<EvaluateResult> {
  const response = await fetch("/api/evaluate-hands", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ hands }),
  });

  if (response.ok) {
    return { ok: true, rankings: await response.json() };
  }

  if (response.status === 400) {
    const body: { errors: ValidationError[] } = await response.json();
    return { ok: false, errors: body.errors.map(toReadableError) };
  }

  return { ok: false, errors: [`The server answered ${response.status}. Please try again.`] };
}

function toReadableError({ property, message }: ValidationError): string {
  const hand = /^Hands\[(\d+)\]/.exec(property);
  return hand ? `Player ${Number(hand[1]) + 1}: ${message}` : message;
}
