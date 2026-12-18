import { defineConfig } from "vitest/config";
import react from "@vitejs/plugin-react";

export default defineConfig({
  plugins: [react()],
  server: {
    // While developing, send /api calls to the Functions host (func start runs on port 7071).
    // Once deployed, Azure Static Web Apps serves /api itself, so nothing else is needed.
    proxy: { "/api": "http://localhost:7071" },
  },
  test: { environment: "jsdom" },
});
