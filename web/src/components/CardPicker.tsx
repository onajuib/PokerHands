import { Box, Button, ButtonBase, Dialog, DialogActions, DialogContent, DialogTitle, Stack } from "@mui/material";
import { CARDS_PER_HAND, SUITS, cardName, cardsOfSuit } from "../utils/cards";
import PlayingCard from "./PlayingCard";

type Props = {
  open: boolean;
  title: string;
  selected: string[];
  unavailable: string[];
  onChange: (cards: string[]) => void;
  onClose: () => void;
};

export default function CardPicker({ open, title, selected, unavailable, onChange, onClose }: Props) {
  const isFull = selected.length === CARDS_PER_HAND;

  const toggle = (card: string) =>
    onChange(selected.includes(card) ? selected.filter((c) => c !== card) : [...selected, card]);

  return (
    <Dialog open={open} onClose={onClose} fullWidth maxWidth="sm">
      <DialogTitle>
        {title} · {selected.length}/{CARDS_PER_HAND} cards
      </DialogTitle>
      <DialogContent>
        <Stack spacing={1.5}>
          {SUITS.map((suit) => (
            <Box key={suit.code} sx={{ display: "grid", gridTemplateColumns: { xs: "repeat(7, 1fr)", sm: "repeat(13, 1fr)" }, gap: 0.75 }}>
              {cardsOfSuit(suit.code).map((card) => {
                const isSelected = selected.includes(card);
                const isDisabled = unavailable.includes(card) || (isFull && !isSelected);

                return (
                  <ButtonBase
                    key={card}
                    onClick={() => toggle(card)}
                    disabled={isDisabled}
                    aria-pressed={isSelected}
                    aria-label={cardName(card)}
                    sx={{ width: "100%", borderRadius: 1 }}
                  >
                    <PlayingCard card={card} selected={isSelected} disabled={isDisabled} />
                  </ButtonBase>
                );
              })}
            </Box>
          ))}
        </Stack>
      </DialogContent>
      <DialogActions>
        <Button onClick={() => onChange([])}>Clear</Button>
        <Button variant="contained" onClick={onClose}>Done</Button>
      </DialogActions>
    </Dialog>
  );
}
