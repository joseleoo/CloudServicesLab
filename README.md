# Cloud Services Lab

A single .NET 10 ASP.NET Core Web API project containing hands-on cloud-service labs.

## Run

```bash
dotnet run
```

The current lab is available at:

- `/` — Azure App Service demo response
- `/health` — health check response

## Structure

- `src/Modules/` — Lab-specific code and documentation.
- `docs/` — Architecture and study notes.
- `infrastructure/` — Provider-specific infrastructure files.
- `CloudServicesLab.sln` — The single solution.
- `CloudServicesLab.csproj` — The single project used by all labs.

New labs should add their code under `src/Modules` without creating another project file.
