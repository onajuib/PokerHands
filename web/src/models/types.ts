export type PlayerInput = { id: number; name: string; cards: string[] };

export type PlayerErrors = { name?: string; cards?: string };

export type PlayerHand = { playerName: string; cards: string[] };

export type RankedHand = { playerName: string; handName: string; position: number };

export type ValidationError = { property: string; message: string };
