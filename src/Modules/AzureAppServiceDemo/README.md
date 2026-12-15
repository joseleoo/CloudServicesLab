# Azure App Service demo

A minimal ASP.NET Core .NET 9 Web API for practicing deployment to Azure App Service.

## Run locally

From the repository root:

```bash
dotnet run --project src/Modules/AzureAppServiceDemo/AzureAppServiceDemo.csproj
```

Open the URLs printed by `dotnet run`:

- `/` — basic application response
- `/health` — health check response

## Create the Azure resources

You need the [Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli) and an Azure subscription.

```bash
az login
az account set --subscription "<subscription-id>"

az group create \
  --name rg-cloud-services-lab \
  --location eastus

az appservice plan create \
  --name asp-cloud-services-lab \
  --resource-group rg-cloud-services-lab \
  --is-linux \
  --sku B1

az webapp create \
  --name <globally-unique-app-name> \
  --resource-group rg-cloud-services-lab \
  --plan asp-cloud-services-lab \
  --runtime "DOTNETCORE:9.0"
```

The app URL will be:

```text
https://<globally-unique-app-name>.azurewebsites.net
```

## GitHub Actions setup

The workflow at `.github/workflows/azure-app-service.yml` expects:

1. A repository variable named `AZURE_WEBAPP_NAME` containing the App Service name.
2. A repository secret named `AZURE_WEBAPP_PUBLISH_PROFILE` containing the publish profile downloaded from the App Service deployment center.

After adding both values, push to `main` or run the workflow manually from GitHub Actions.

> Do not commit publish profiles, passwords, or other Azure credentials.

