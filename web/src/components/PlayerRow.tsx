import { useState } from "react";
import { Box, ButtonBase, FormHelperText, IconButton, Stack, TextField } from "@mui/material";
import { MAX_NAME_LENGTH } from "../hooks/usePlayers";
import { CARDS_PER_HAND } from "../utils/cards";
import type { PlayerErrors, PlayerInput } from "../models/types";
import CardPicker from "./CardPicker";
import PlayingCard from "./PlayingCard";

type Props = {
  player: PlayerInput;
  number: number;
  errors: PlayerErrors;
  unavailable: string[];
  canRemove: boolean;
  onChange: (changes: Partial<PlayerInput>) => void;
  onRemove: () => void;
};

export default function PlayerRow({ player, number, errors, unavailable, canRemove, onChange, onRemove }: Props) {
  const [picking, setPicking] = useState(false);
  const slots = Array.from({ length: CARDS_PER_HAND }, (_, i) => player.cards[i]);

  return (
    <Stack spacing={1}>
      <Stack direction="row" spacing={1} sx={{ alignItems: "flex-start" }}>
        <TextField
          label={`Player ${number}`}
          size="small"
          fullWidth
          value={player.name}
          onChange={(e) => onChange({ name: e.target.value })}
          error={!!errors.name}
          helperText={errors.name}
          slotProps={{ htmlInput: { maxLength: MAX_NAME_LENGTH } }}
        />
        <IconButton aria-label={`Remove player ${number}`} disabled={!canRemove} onClick={onRemove}>
          ✕
        </IconButton>
      </Stack>

      <ButtonBase
        onClick={() => setPicking(true)}
        aria-label={`Choose cards for player ${number}`}
        sx={{ alignSelf: "flex-start", gap: 1, p: 0.5, borderRadius: 1 }}
      >
        {slots.map((card, i) => (
          <Box key={card ?? `empty-${i}`} sx={{ width: 40 }}>
            <PlayingCard card={card} />
          </Box>
        ))}
      </ButtonBase>
      {errors.cards && <FormHelperText error>{errors.cards}</FormHelperText>}

      <CardPicker
        open={picking}
        title={player.name.trim() || `Player ${number}`}
        selected={player.cards}
        unavailable={unavailable}
        onChange={(cards) => onChange({ cards })}
        onClose={() => setPicking(false)}
      />
    </Stack>
  );
}
