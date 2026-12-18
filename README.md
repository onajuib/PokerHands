# PokerHands

Enter 2 to 10 players with five cards each, and the app ranks their poker hands.

## Decisions

- **Separate BLL project:** keeps the game logic and its tests independent of the API and the UI.
- **FluentValidation:** makes the validation rules easy to read.
- **No database:** as requested in the challenge.
- **No Docker:** one less tool for the reviewer to install.
- **Only necessary packages:** keeps the solution small and easy to review.
- **Bicep instead of defining resources in the pipeline YAML:** makes it easier to add more resources later.
- **`CLAUDE.md`:** sets the rules for AI-assisted changes, so the solution stays under control during development.

## Run

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download), [Node.js 24](https://nodejs.org) and [Azure Functions Core Tools v4](https://learn.microsoft.com/azure/azure-functions/functions-run-local).

```bash
cd api && func start
```

In a second terminal:

```bash
cd web && npm install && npm run dev
```

Open http://localhost:5173.

## Test

```bash
dotnet test
cd web && npm test
```

Sample API requests are in `api/EvaluateHands.http`.

## Deploy

Every push to `main` runs `pipelines/azure-pipelines.yml` in Azure DevOps. It needs an Azure service connection named `azure-connection`.
