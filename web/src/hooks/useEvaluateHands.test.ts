import { act, renderHook } from "@testing-library/react";
import { afterEach, describe, expect, it, vi } from "vitest";
import { useEvaluateHands } from "./useEvaluateHands";

describe("useEvaluateHands", () => {
  afterEach(() => vi.unstubAllGlobals());

  it("ignores a response that arrives after clear", async () => {
    let respond!: (response: Response) => void;
    vi.stubGlobal("fetch", vi.fn(() => new Promise<Response>((resolve) => (respond = resolve))));
    const { result } = renderHook(() => useEvaluateHands());

    let pending!: Promise<void>;
    act(() => {
      pending = result.current.submit([]);
    });
    act(() => result.current.clear());
    await act(async () => {
      respond(new Response(JSON.stringify([{ playerName: "Bob", handName: "Flush", position: 1 }]), { status: 200 }));
      await pending;
    });

    expect(result.current.rankings).toEqual([]);
    expect(result.current.loading).toBe(false);
  });
});
