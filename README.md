# CloudSec: QA Branch

This is the **QA branch** of the CloudSec App Service Slots Demo. It holds changes that already work in development and are now being checked before release.

Every push to `qa` builds the app and deploys it automatically to the **qa** deployment slot of the Azure App Service.

## Objective of this branch

- Provide a stable environment, separate from dev, where a change can be tested before it goes live.
- Run exactly the same pipeline and the same app as production, so what passes here behaves the same in production.
- Act as the source for promotion: a build that passes in QA is the one that moves to production.

## Where it fits in the release flow

```mermaid
flowchart LR
    A[dev branch] -->|merge| B[Push to qa]
    B --> C[GitHub Actions: build and deploy]
    C --> D[QA slot]
    D -->|approved| E[Swap or merge to main]
    E --> F[Production]
```

| Branch | Deploys to | Purpose |
|--------|------------|---------|
| `dev`  | dev slot | Try new changes first |
| **`qa`** | **qa slot** | **Test before release (this branch)** |
| `main` | Production | Live version |

## What you will see on the QA site

- A coloured **QA SLOT** badge. It is worked out from the host name of the slot, so it is always correct, even after a swap.
- The host name, plus the build version and the short commit hash.
- A `/health` endpoint that returns the status, slot, host and version as JSON.

The page design on QA may differ from dev and production. That is deliberate, because it makes it easy to see which version is running in which slot.

## How a change is deployed

1. A tested change from `dev` is merged into `qa` and pushed.
2. GitHub Actions restores, builds and publishes the .NET 10 app.
3. The workflow signs in to Azure with OIDC, using a user-assigned managed identity, so no secrets are stored in the repo.
4. The package is deployed to the `qa` slot, and the run appears in the **Actions** tab.

The workflow file for this branch is `.github/workflows/qa_webapp-devops-dev-001(qa).yml`.

## Working on this branch

Bring a change in from dev:

```bash
git checkout qa
git pull --no-rebase --no-edit
git merge dev
git push
```

Then open the QA URL and check the change. A few quick checks:

- The badge reads **QA**.
- The pages load: Home, About, Contact.
- `/health` returns `healthy`.
- The build version matches the commit you expect.

## Promoting to production

When QA passes, there are two ways to release:

- **Swap:** in the Azure portal, open **Deployment slots → Swap**, with `qa` as the source and production as the target. The exact build that was tested goes live with no rebuild and no downtime. Note that QA then holds what production had, so push to `qa` again to restore it.
- **Merge:** merge `qa` into `main`. That builds and deploys to production through its own workflow.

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