import { cleanup, render, screen } from "@testing-library/react";
import { afterEach, describe, expect, it } from "vitest";
import PlayerRow from "./PlayerRow";

describe("PlayerRow", () => {
  afterEach(cleanup);

  it("limits the name to 20 letters", () => {
    render(
      <PlayerRow
        player={{ id: 1, name: "", cards: [] }}
        number={1}
        errors={{}}
        unavailable={[]}
        canRemove={false}
        onChange={() => {}}
        onRemove={() => {}}
      />
    );

    expect((screen.getByLabelText("Player 1") as HTMLInputElement).maxLength).toBe(20);
  });
});
