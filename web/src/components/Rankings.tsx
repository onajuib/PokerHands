import { Card, CardContent, Chip, Table, TableBody, TableCell, TableHead, TableRow, Typography } from "@mui/material";
import type { RankedHand } from "../models/types";

const formatHandName = (name: string) => name.replace(/([a-z])([A-Z])/g, "$1 $2");

export default function Rankings({ rankings }: { rankings: RankedHand[] }) {
  return (
    <Card>
      <CardContent>
        <Typography variant="h6" gutterBottom>Results</Typography>
        <Table size="small">
          <TableHead>
            <TableRow>
              <TableCell>#</TableCell>
              <TableCell>Player</TableCell>
              <TableCell>Hand</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {rankings.map((r) => (
              <TableRow key={r.playerName}>
                <TableCell>{r.position}</TableCell>
                <TableCell>
                  {r.playerName} {r.position === 1 && <Chip label="Winner" color="primary" size="small" />}
                </TableCell>
                <TableCell>{formatHandName(r.handName)}</TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </CardContent>
    </Card>
  );
}
