# Cloud Services Lab

A single .NET 10 ASP.NET Core Web API project for practicing cloud services
through small, focused labs.

## Run locally

```bash
dotnet run
```

The current lab is available at:

- `/` — Azure App Service demo response
- `/health` — health check response

## Skills practiced so far

### .NET project structure

- Created a solution with `CloudServicesLab.sln`.
- Created one shared project with `CloudServicesLab.csproj`.
- Organized exercises under `src/Modules/`.
- Used `dotnet build` and `dotnet publish`.

**Why this decision:** all labs use the same application and dependency
context, so a new lab does not need its own project or duplicated setup.
Modules remain separated by folder while the solution stays simple.

### ASP.NET Core Web API

- Built minimal endpoints with `MapGet`.
- Added a `/health` endpoint returning `200 OK` and a JSON status.
- Returned environment and UTC timestamp information from `/`.

**Why this decision:** a health endpoint is a simple way to verify that the
application is running locally and after deployment.

### Azure App Service

- Created a resource group to keep lab resources together.
- Created an App Service Plan and Web App.
- Deployed a published .NET application as a ZIP package.
- Verified the deployed application through its public HTTPS URL.

**Why this decision:** App Service is a managed platform, so the lab can
focus on deployment, hosting, scaling, and configuration without managing
virtual machines.

### Azure subscription and quota awareness

- Checked subscription status and remaining trial credit.
- Investigated App Service SKU and regional quota errors.
- Learned that quotas can depend on the subscription, region, operating
  system, and App Service tier.

**Why this decision:** checking quota and pricing before creating resources
helps prevent failed deployments and unexpected costs.

### Cloud deployment workflow

- Published the application for a release deployment.
- Configured a GitHub Actions workflow for Azure App Service.
- Kept the App Service publish profile as a GitHub secret reference instead
  of storing credentials in the repository.

**Why this decision:** separating build and deployment from local development
creates a repeatable path that can later be adapted for AWS and GCP.

### Cost and security awareness

- Used a free App Service tier when available.
- Avoided committing credentials, publish profiles, and access keys.
- Reviewed the repository and Git history for sensitive data before making it
  public.
- Learned to delete the resource group after practice to avoid future charges.

## Structure

- `src/Modules/` — Lab-specific code and documentation.
- `docs/` — Architecture and study notes.
- `infrastructure/` — Provider-specific infrastructure files.
- `.github/workflows/` — Repeatable CI/CD workflows.
- `CloudServicesLab.sln` — The single solution.
- `CloudServicesLab.csproj` — The single project used by all labs.

New labs should add code under `src/Modules` without creating another project
file.
