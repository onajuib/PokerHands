import { cleanup, fireEvent, render, screen } from "@testing-library/react";
import { afterEach, describe, expect, it, vi } from "vitest";
import CardPicker from "./CardPicker";

const card = (name: string) => screen.getByRole("button", { name }) as HTMLButtonElement;

function renderPicker(selected: string[], unavailable: string[] = []) {
  const onChange = vi.fn();
  render(
    <CardPicker open title="Alice" selected={selected} unavailable={unavailable} onChange={onChange} onClose={() => {}} />
  );
  return onChange;
}

describe("CardPicker", () => {
  afterEach(cleanup);

  it("adds a card when it is tapped", () => {
    const onChange = renderPicker(["AS"]);

    fireEvent.click(card("K of Spades"));

    expect(onChange).toHaveBeenCalledWith(["AS", "KS"]);
  });

  it("removes a selected card when it is tapped again", () => {
    const onChange = renderPicker(["AS", "KS"]);

    fireEvent.click(card("A of Spades"));

    expect(onChange).toHaveBeenCalledWith(["KS"]);
  });

  it("disables cards held by other players", () => {
    renderPicker([], ["9H"]);

    expect(card("9 of Hearts").disabled).toBe(true);
    expect(card("8 of Hearts").disabled).toBe(false);
  });

  it("disables unselected cards once 5 are picked", () => {
    renderPicker(["AS", "KS", "QS", "JS", "TS"]);

    expect(card("2 of Hearts").disabled).toBe(true);
    expect(card("A of Spades").disabled).toBe(false);
  });
});
