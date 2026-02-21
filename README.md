
# Azure‑Native CMS / Blog — .NET 8 Minimal APIs + Next.js SSG + Azure Functions + Bicep

This project is a cloud‑first CMS/blog: a **.NET 8 Minimal API** stores content in **Cosmos DB** (SQL API), a **Next.js** frontend renders public pages (SSG/ISR), and an **Azure Functions** worker resizes images on blob upload. Infrastructure is described in **Bicep**.

The repo runs **locally without Azure** (in‑memory store + file uploads), and can be promoted to Azure via the provided IaC + CI stubs.

## Local quick start
```bash
# API
cd api
cp appsettings.Development.json.example appsettings.Development.json
# (optional) set COSMOS__Endpoint & COSMOS__Key to point to Cosmos Emulator if you have it

# run API
dotnet run            # :8085 by default

# Frontend
cd ../web
cp .env.local.example .env.local
npm i
npm run dev           # http://localhost:3020

# Azure Functions (image worker) — optional for local
# requires Azure Functions Core Tools if you want to run locally
cd ../functions/ImageWorker
# func start
```

## Deploy (high level)
1. **Provision** resources with Bicep (Cosmos DB, Storage, Function App, App Service): see `infra/bicep/main.bicep`.
2. **Configure** API settings (Cosmos connection, Storage container names), and **Frontend** env (API base URL).
3. Use the **GitHub Actions** workflow `azure-deploy.yml` (OIDC) or deploy manually with Azure CLI.

## Structure
```
AzureNative_CMS_Blog/
  api/                    # .NET 8 Minimal APIs (posts, media)
  web/                    # Next.js SSG frontend
  functions/ImageWorker/  # Azure Functions (blob trigger - image resize)
  infra/bicep/            # Azure infrastructure as code
  .github/workflows/      # CI deploy stubs
  README.md
```
