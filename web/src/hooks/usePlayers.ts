import { useState } from "react";
import { CARDS_PER_HAND } from "../utils/cards";
import type { PlayerErrors, PlayerHand, PlayerInput } from "../models/types";

export const MIN_PLAYERS = 2;
export const MAX_PLAYERS = 10;
export const MAX_NAME_LENGTH = 20;

let nextId = 1;
const newPlayer = (): PlayerInput => ({ id: nextId++, name: "", cards: [] });

const normalise = (name: string) => name.trim().toLowerCase();

export const toPlayerHand = (player: PlayerInput): PlayerHand => ({
  playerName: player.name.trim(),
  cards: player.cards,
});

export function usePlayers() {
  const [players, setPlayers] = useState<PlayerInput[]>(() => [newPlayer(), newPlayer()]);

  const reset = () => setPlayers([newPlayer(), newPlayer()]);

  const add = () => setPlayers((current) => [...current, newPlayer()]);

  const remove = (id: number) => setPlayers((current) => current.filter((p) => p.id !== id));

  const update = (id: number, changes: Partial<PlayerInput>) =>
    setPlayers((current) => current.map((p) => (p.id === id ? { ...p, ...changes } : p)));

  const others = (player: PlayerInput) => players.filter((p) => p.id !== player.id);

  const cardsTakenByOthers = (player: PlayerInput) => others(player).flatMap((p) => p.cards);

  const errorsFor = (player: PlayerInput): PlayerErrors => {
    const name = normalise(player.name);
    const nameTaken = others(player).some((p) => normalise(p.name) === name);
    const missingCards = CARDS_PER_HAND - player.cards.length;

    return {
      name: !name ? "Enter a name" : nameTaken ? "This name is already used" : undefined,
      cards: missingCards > 0 ? `Pick ${missingCards} more card${missingCards > 1 ? "s" : ""}` : undefined,
    };
  };

  const isValid = players.every((p) => {
    const errors = errorsFor(p);
    return !errors.name && !errors.cards;
  });

  return { players, add, remove, update, reset, cardsTakenByOthers, errorsFor, isValid };
}
