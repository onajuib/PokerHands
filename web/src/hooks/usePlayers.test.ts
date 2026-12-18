import { act, renderHook } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import { usePlayers } from "./usePlayers";

const FULL_HAND = ["AS", "KS", "QS", "JS", "TS"];

function setup() {
  const { result } = renderHook(() => usePlayers());
  const fill = (index: number, name: string, cards: string[]) =>
    act(() => result.current.update(result.current.players[index].id, { name, cards }));
  return { result, fill };
}

describe("usePlayers", () => {
  it("starts with two empty players that need a name and 5 cards", () => {
    const { result } = setup();
    const [first] = result.current.players;

    expect(result.current.players).toHaveLength(2);
    expect(result.current.errorsFor(first)).toEqual({ name: "Enter a name", cards: "Pick 5 more cards" });
    expect(result.current.isValid).toBe(false);
  });

  it("rejects duplicate names ignoring case and spaces", () => {
    const { result, fill } = setup();
    fill(0, "Alice", FULL_HAND);
    fill(1, " alice ", ["2H", "3H", "4H", "5H", "7D"]);

    expect(result.current.errorsFor(result.current.players[1]).name).toBe("This name is already used");
  });

  it("is valid when every player has a unique name and 5 cards", () => {
    const { result, fill } = setup();
    fill(0, "Alice", FULL_HAND);
    fill(1, "Bob", ["2H", "3H", "4H", "5H", "7D"]);

    expect(result.current.isValid).toBe(true);
  });

  it("lists only the cards held by other players", () => {
    const { result, fill } = setup();
    fill(0, "Alice", FULL_HAND);

    expect(result.current.cardsTakenByOthers(result.current.players[1])).toEqual(FULL_HAND);
    expect(result.current.cardsTakenByOthers(result.current.players[0])).toEqual([]);
  });

  it("reset goes back to two empty players", () => {
    const { result, fill } = setup();
    fill(0, "Alice", FULL_HAND);
    act(() => result.current.add());
    act(() => result.current.reset());

    expect(result.current.players).toHaveLength(2);
    expect(result.current.players.every((p) => p.name === "" && p.cards.length === 0)).toBe(true);
  });
});
