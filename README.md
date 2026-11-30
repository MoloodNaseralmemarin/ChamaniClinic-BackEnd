# ChamaniClinic Backend

ASP.NET Core 10 Web API using a layered Domain / Application / Infrastructure structure.

## Configuration

Connection strings are intentionally not stored in tracked JSON files.

For local development, configure the API project's User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-local-sql-server-connection-string>" --project .\ChamaniClinic.Api\ChamaniClinic.Api.csproj
```

For production, set the environment variable:

```text
ConnectionStrings__DefaultConnection
```

Set `Cors:AllowedOrigins` to the exact trusted frontend origins. Do not use wildcard origins for credentialed requests.

## Run

```powershell
dotnet restore .\ChamaniClinic.sln
dotnet build .\ChamaniClinic.sln --configuration Release
dotnet test .\ChamaniClinic.sln --configuration Release
dotnet run --project .\ChamaniClinic.Api\ChamaniClinic.Api.csproj
```

Swagger is enabled only in the Development environment.

## Public API

- `GET /api/Blogs` — legacy complete list, retained for frontend compatibility.
- `GET /api/Blogs/paged?page=1&pageSize=10` — paginated article list.
- `GET /api/Blogs/{id}` — article details.
- `GET /api/Services`
- `GET /api/Certificates`

All current public API endpoints are read-only. If administrative write endpoints are introduced, protect them with authentication, authorization policies, and server-side validation before exposing them.
