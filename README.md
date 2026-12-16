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
- Worked with the `.NET 10 (LTS)` runtime on Linux.

**Why this decision:** App Service is a managed platform, so the lab can
focus on deployment, hosting, scaling, and configuration without managing
virtual machines.

### AWS container hosting

- Built a multi-stage Docker image for the .NET 10 API.
- Used Amazon ECR as a private container registry.
- Deployed the container with Amazon ECS Express Mode.
- Configured `x86_64`, port `8080`, and `/health` as the health check.
- Practiced ECS task execution and infrastructure IAM roles.

**Why this decision:** App Runner was unavailable for new AWS customers, so
ECS Express Mode provided a managed container deployment while AWS created
the supporting ECS infrastructure. The Docker image also keeps the
application independent from an AWS-specific .NET runtime.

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
- Created an AWS zero-spend budget alert before deploying containers.
- Reviewed the cost implications of ECS/Fargate, ECR, and CloudWatch logs.
- Practiced deleting cloud resources immediately after a lab.
- Avoided committing credentials, publish profiles, and access keys.
- Reviewed the repository and Git history for sensitive data before making it
  public.
- Learned to delete the resource group after practice to avoid future charges.

**Billing decisions:** use the smallest available compute configuration,
keep the minimum and maximum task count at `1`, avoid automatic deployments,
and delete ECS services, load balancers, logs, and ECR images when finished.
Budgets notify about spending but do not stop resources automatically.

## Structure

- `src/Modules/` — Lab-specific code and documentation.
- `docs/` — Architecture and study notes.
- `infrastructure/` — Provider-specific infrastructure files.
- `.github/workflows/` — Repeatable CI/CD workflows.
- `CloudServicesLab.sln` — The single solution.
- `CloudServicesLab.csproj` — The single project used by all labs.

New labs should add code under `src/Modules` without creating another project
file.
