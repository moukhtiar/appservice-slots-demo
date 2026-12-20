# CloudSec: Dev Branch

This is the **development branch** of the CloudSec App Service Slots Demo. It is where new changes are written and tried first, before they move on to QA and production.

Every push to `dev` builds the app and deploys it automatically to the **dev** deployment slot of the Azure App Service.

## Objective of this branch

- Give changes a safe place to land and be seen running on Azure within minutes.
- Prove that the build and deploy pipeline works for every commit.
- Keep unfinished work away from the QA and production slots.

## Where it fits in the release flow

```mermaid
flowchart LR
    A[Push to dev] --> B[GitHub Actions: build and deploy]
    B --> C[Dev slot]
    C -->|tested| D[Merge into qa]
    D --> E[QA slot]
    E -->|approved| F[Production]
```

| Branch | Deploys to | Purpose |
|--------|------------|---------|
| **`dev`** | **dev slot** | **Try new changes first (this branch)** |
| `qa`   | qa slot | Test before release |
| `main` | Production | Live version |

## What you will see on the dev site

- A dark, timeline-style CloudSec site with a feed, a Contributor card and a Deployment card.
- A blue **DEV SLOT** badge. It is worked out from the host name of the slot, so it is always correct.
- The host name, plus a build version in the form `1.0.<run number> (<commit>)`.
- A `/health` endpoint that returns the status, slot, host and version as JSON.

## How a change is deployed

1. Commit and push to `dev`.
2. GitHub Actions restores, builds and publishes the .NET 10 app.
3. The workflow signs in to Azure with OIDC, using a user-assigned managed identity, so no secrets are stored in the repo.
4. The package is deployed to the `dev` slot, and the run appears in the **Actions** tab.

The workflow file for this branch is `.github/workflows/dev_webapp-devops-dev-001(dev).yml`.

## Working on this branch

```bash
git checkout dev
git pull
# make your change in app/Program.cs
git add .
git commit -m "Describe your change"
git push
```

If the push is rejected because the branch moved on, run `git pull --no-rebase --no-edit` and push again.

To try it on your own machine first, you need the [.NET 10 SDK](https://dotnet.microsoft.com/download):

```bash
cd app
dotnet run
```

Locally the badge reads **LOCAL**, because there is no App Service host name.

## Moving a change forward

When the change works on the dev slot, merge `dev` into `qa`. That deploys it to the QA slot for testing. See the `qa` branch README for the next step.

## Repository structure

```
.
├── app/
│   ├── HelloApp.csproj      # .NET 10 web project
│   └── Program.cs           # The web app (pages and /health)
├── .github/workflows/       # Build and deploy workflow
└── README.md
```

## Contributor

- [Muktar Mohamed](https://www.linkedin.com/in/muktar-mo/)