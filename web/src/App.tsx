import { useState, type FormEvent } from "react";
import { Alert, AppBar, Button, Card, CardContent, Container, Divider, Stack, Toolbar, Typography } from "@mui/material";
import PlayerRow from "./components/PlayerRow";
import Rankings from "./components/Rankings";
import { MAX_PLAYERS, MIN_PLAYERS, toPlayerHand, usePlayers } from "./hooks/usePlayers";
import { useEvaluateHands } from "./hooks/useEvaluateHands";

export default function App() {
  const { players, add, remove, update, reset, cardsTakenByOthers, errorsFor, isValid } = usePlayers();
  const { rankings, errors, loading, submit, clear } = useEvaluateHands();
  const [showErrors, setShowErrors] = useState(false);

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault();
    if (!isValid) {
      setShowErrors(true);
      return;
    }
    submit(players.map(toPlayerHand));
  };

  const edit = (change: () => void) => {
    change();
    clear();
  };

  const handleReset = () => {
    reset();
    clear();
    setShowErrors(false);
  };

  return (
    <>
      <AppBar position="static" elevation={0}>
        <Toolbar>
          <Typography variant="h6">♠ Don't Poker the Bear</Typography>
        </Toolbar>
      </AppBar>

      <Container maxWidth="sm" sx={{ py: 3 }}>
        <Stack spacing={3}>
          <Card component="form" onSubmit={handleSubmit} noValidate>
            <CardContent>
              <Stack spacing={2}>
                <Typography variant="h6">Players</Typography>
                <Typography variant="body2" color="text.secondary">
                  Name each player, then tap their cards to pick 5.
                </Typography>

                <Stack spacing={2} divider={<Divider />}>
                  {players.map((player, index) => (
                    <PlayerRow
                      key={player.id}
                      player={player}
                      number={index + 1}
                      errors={showErrors ? errorsFor(player) : {}}
                      unavailable={cardsTakenByOthers(player)}
                      canRemove={players.length > MIN_PLAYERS}
                      onChange={(changes) => edit(() => update(player.id, changes))}
                      onRemove={() => edit(() => remove(player.id))}
                    />
                  ))}
                </Stack>

                <Stack direction="row" spacing={1} useFlexGap sx={{ flexWrap: "wrap", "& button": { whiteSpace: "nowrap" } }}>
                  <Button onClick={() => edit(add)} disabled={players.length >= MAX_PLAYERS}>Add player</Button>
                  <Button onClick={handleReset} color="inherit">Reset</Button>
                  <Button type="submit" variant="contained" loading={loading} sx={{ ml: "auto", flexGrow: { xs: 1, sm: 0 } }}>Evaluate hands</Button>
                </Stack>
              </Stack>
            </CardContent>
          </Card>

          {errors.length > 0 && (
            <Alert severity="error">
              {errors.map((error) => <div key={error}>{error}</div>)}
            </Alert>
          )}

          {rankings.length > 0 && <Rankings rankings={rankings} />}
        </Stack>
      </Container>
    </>
  );
}
