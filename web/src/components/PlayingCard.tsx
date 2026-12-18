import { Box } from "@mui/material";
import { rankLabel, suitOf } from "../utils/cards";

type Props = { card?: string; selected?: boolean; disabled?: boolean };

export default function PlayingCard({ card, selected = false, disabled = false }: Props) {
  const suit = card ? suitOf(card) : undefined;

  return (
    <Box
      sx={{
        width: "100%",
        maxWidth: 40,
        aspectRatio: "5 / 7",
        display: "flex",
        flexDirection: "column",
        alignItems: "center",
        justifyContent: "center",
        borderRadius: 1,
        borderWidth: 2,
        borderStyle: card ? "solid" : "dashed",
        borderColor: selected ? "primary.main" : "grey.300",
        bgcolor: selected ? "#e8f5e9" : card ? "background.paper" : "transparent",
        color: suit?.red ? "error.main" : "text.primary",
        opacity: disabled ? 0.3 : 1,
        fontWeight: 700,
        lineHeight: 1.1,
      }}
    >
      {card && (
        <>
          <span>{rankLabel(card)}</span>
          <span>{suit!.symbol}</span>
        </>
      )}
    </Box>
  );
}
