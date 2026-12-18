import { useState } from "react";
import {
  Alert, AppBar, Button, Card, CardContent, Container, Stack, TextField, Toolbar, Typography,
} from "@mui/material";

// The shape of what GET /api/hello returns.
type Hello = { message: string; time: string };

export default function App() {
  const [name, setName] = useState("");
  const [result, setResult] = useState<Hello | null>(null);
  const [error, setError] = useState("");

  async function sayHello() {
    setError("");
    try {
      const response = await fetch(`/api/hello?name=${encodeURIComponent(name)}`);
      if (!response.ok) throw new Error(`The API answered ${response.status}`);
      setResult(await response.json());
    } catch (e) {
      setResult(null);
      setError(e instanceof Error ? e.message : "Something went wrong");
    }
  }

  return (
    <>
      <AppBar position="static">
        <Toolbar>
          <Typography variant="h6">PokerHands</Typography>
        </Toolbar>
      </AppBar>

      <Container maxWidth="sm" sx={{ mt: 4 }}>
        <Card>
          <CardContent>
            <Stack spacing={2}>
              <Typography variant="h5">Call the sample API</Typography>
              <TextField label="Your name" value={name} onChange={(e) => setName(e.target.value)} />
              <Button variant="contained" onClick={sayHello}>Say hello</Button>
              {result && (
                <Alert severity="success">
                  {result.message} (server time {new Date(result.time).toLocaleTimeString()})
                </Alert>
              )}
              {error && <Alert severity="error">{error}</Alert>}
            </Stack>
          </CardContent>
        </Card>
      </Container>
    </>
  );
}
