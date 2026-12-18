import { cleanup, render, screen } from "@testing-library/react";
import { afterEach, describe, expect, it } from "vitest";
import Rankings from "./Rankings";

describe("Rankings", () => {
  afterEach(cleanup);

  it("shows hand names as readable words", () => {
    render(
      <Rankings
        rankings={[
          { playerName: "Alice", handName: "FourOfAKind", position: 1 },
          { playerName: "Bob", handName: "ThreeOfAKind", position: 2 },
        ]}
      />
    );

    expect(screen.getByText("Four Of A Kind")).toBeTruthy();
    expect(screen.getByText("Three Of A Kind")).toBeTruthy();
  });
});
