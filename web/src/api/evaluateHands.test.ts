import { afterEach, describe, expect, it, vi } from "vitest";
import { evaluateHands } from "./evaluateHands";

const respondWith = (status: number, body: unknown) =>
  vi.stubGlobal("fetch", vi.fn().mockResolvedValue(new Response(JSON.stringify(body), { status })));

describe("evaluateHands", () => {
  afterEach(() => vi.unstubAllGlobals());

  it("posts the hands and returns the rankings", async () => {
    const rankings = [{ playerName: "Bob", handName: "Flush", position: 1 }];
    respondWith(200, rankings);

    const result = await evaluateHands([{ playerName: "Bob", cards: ["2H"] }]);

    expect(fetch).toHaveBeenCalledWith("/api/evaluate-hands", expect.objectContaining({ method: "POST" }));
    expect(result).toEqual({ ok: true, rankings });
  });

  it("turns validation errors into messages per player", async () => {
    respondWith(400, {
      errors: [
        { property: "Hands[1].PlayerName", message: "'Player Name' must not be empty." },
        { property: "Hands", message: "Player names must be unique." },
      ],
    });

    const result = await evaluateHands([]);

    expect(result).toEqual({
      ok: false,
      errors: ["Player 2: 'Player Name' must not be empty.", "Player names must be unique."],
    });
  });
});
