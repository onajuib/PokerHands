export const CARDS_PER_HAND = 5;

const RANKS = ["2", "3", "4", "5", "6", "7", "8", "9", "T", "J", "Q", "K", "A"];

export const SUITS = [
  { code: "S", symbol: "♠", name: "Spades", red: false },
  { code: "H", symbol: "♥", name: "Hearts", red: true },
  { code: "D", symbol: "♦", name: "Diamonds", red: true },
  { code: "C", symbol: "♣", name: "Clubs", red: false },
];

export const cardsOfSuit = (suit: string) => RANKS.map((rank) => rank + suit);

export const rankLabel = (card: string) => (card[0] === "T" ? "10" : card[0]);

export const suitOf = (card: string) => SUITS.find((suit) => suit.code === card[1])!;

export const cardName = (card: string) => `${rankLabel(card)} of ${suitOf(card).name}`;
