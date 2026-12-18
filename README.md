# PokerHands

A bare starter: an **Azure Functions** API (C#, .NET 10) and a **React** page (Vite + Material UI),
hosted together on **Azure Static Web Apps, Free plan, for $0**.

- Code lives in **GitHub**.
- The build and deploy pipeline runs in **Azure DevOps**.
- **Bicep** creates the Azure resource.

## What's in the repo

```
PokerHands/
├── PokerHands.sln              Open this in Rider
├── api/                        Azure Functions API (C#, isolated worker)
│   ├── PokerHands.Api.csproj
│   ├── Program.cs              Starts the Functions host
│   ├── EvaluateHandsFunction.cs  POST /api/evaluate-hands: ranks the players' poker hands
│   ├── host.json
│   └── local.settings.json     Local-only settings (no secrets)
├── web/                        React page
│   ├── index.html
│   ├── package.json
│   ├── vite.config.ts          Sends /api to the local Functions host while developing
│   ├── public/
│   │   └── staticwebapp.config.json   Tells Azure the API is .NET 10 isolated
│   └── src/
│       ├── main.tsx            Material UI theme
│       └── App.tsx             The sample page that calls the API
├── infra/
│   └── main.bicep              The one Azure resource: a Free Static Web App
└── pipelines/
    └── azure-pipelines.yml     Azure DevOps: Bicep, build, deploy
```

## How it fits together

```
Browser ──► Static Web App (Free) ──► React page (web/dist)
                     │
                     └── /api/* ──► Managed Azure Functions (api/)
```

Static Web Apps serves the page and the API from the same address, so the page calls `/api/evaluate-hands` with
no CORS setup and no API URL to configure.

## Run it locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download),
[Node.js 22 or later](https://nodejs.org) and
[Azure Functions Core Tools v4](https://learn.microsoft.com/azure/azure-functions/functions-run-local)
(`func`).

**1. Start the API** (terminal 1). With the Azure Toolkit for Rider plugin you can instead press Run on `PokerHands.Api`.

```bash
cd api
func start
```

The API runs on http://localhost:7071.

**2. Start the page** (terminal 2)

```bash
cd web
npm install
npm run dev
```

Open the address Vite prints (usually http://localhost:5173), name the players, pick their cards and press **Evaluate hands**.

## Deploy (Azure DevOps + GitHub)

One-time setup:

1. **Service connection to Azure.** In your Azure DevOps project, go to **Project settings → Service
   connections → New → Azure Resource Manager**. Use workload identity federation and scope it to your
   subscription. Name it `azure-connection`, or change `azureServiceConnection` at the top of
   `pipelines/azure-pipelines.yml`.
2. **Pipeline from GitHub.** Go to **Pipelines → New pipeline → GitHub**, pick this repository, then
   **Existing Azure Pipelines YAML file → `/pipelines/azure-pipelines.yml`**. Azure DevOps asks you to
   install or authorize its GitHub app the first time.
3. **Run it.** After that, every push to `main` deploys.

Each run of the pipeline does four things:

| Step | What it does |
|---|---|
| Create resources (Bicep) | Creates resource group `rg-pokerhands` and the Free Static Web App `swa-pokerhands`. Running it again changes nothing. |
| Build API | `dotnet publish` into `publish/api` |
| Build web page | `npm ci` and `npm run build` into `web/dist` |
| Deploy | Gets the Static Web App's deployment token with the Azure CLI, then uploads the page and API |

The names and the region are variables at the top of the pipeline file. The Free plan exists only in
`westus2`, `centralus`, `eastus2`, `westeurope` and `eastasia`.

After the first run, the site's address is in the Azure portal under the Static Web App's
**Overview → URL**, or in the output of the Bicep step.

## Cost: $0

| Piece | Plan | Cost |
|---|---|---|
| Static Web App, including managed Functions | Free | $0 |
| Azure DevOps pipeline | 1 free Microsoft-hosted parallel job (1,800 min/month for private projects) | $0 |
| GitHub repo | Free | $0 |

What the Free plan includes: 100 GB of bandwidth a month, 2 custom domains, and managed Functions with
HTTP triggers only. There's no Durable Functions and no managed identity. Above the bandwidth limit the
site stops serving; it isn't billed.

A new Azure DevOps organization may have to request the free hosted parallel job first (a short form
from Microsoft), or use a self-hosted agent.

## Add your own endpoint

Copy `api/EvaluateHandsFunction.cs`, then change the class name, the `[Function("...")]` name and the
`Route`. Call it from React with `fetch("/api/<route>")`.
