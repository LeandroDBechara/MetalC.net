# MetalC.net

REST API to manage people and record their visits, built with .NET 10 to practice **Clean Architecture**. Person management works end to end. Visit tracking is in progress.

**Stack:** C# · .NET 10 · ASP.NET Core Minimal APIs · Entity Framework Core 10 · SQL Server · OpenAPI

## Architecture

```mermaid
flowchart LR
    A["WebApi<br/>endpoints"] --> B["Aplication<br/>use cases and DTOs"]
    A --> C["Data<br/>EF Core and repositories"]
    B --> D["Domain<br/>entities and interfaces"]
    C --> D
```

| Project | Responsibility |
|---|---|
| `Domain` | Entities with their own validation, and repository interfaces. No external dependencies |
| `Aplication` | One class per use case |
| `Data` | `DbContext`, migrations and repository implementations |
| `WebApi` | HTTP endpoints and dependency injection |

## Design decisions

- **Entities protect their state.** Setters are private, and the constructor and update methods validate and normalize the data.
- **The domain defines the interfaces and `Data` implements them**, so business rules don't depend on EF Core.
- **Small interfaces.** Generic CRUD and lookup by code are separate contracts.
- **Automatic timestamps.** The update date is set in `SaveChangesAsync`, as a shadow property that stays out of the domain.

## Endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/persons` | List people |
| `GET` | `/api/persons/{id}` | Get a person by ID |
| `GET` | `/api/persons/code/{code}` | Get a person by code |
| `POST` | `/api/persons` | Create a person |
| `PUT` | `/api/persons/{id}` | Update a person |
| `DELETE` | `/api/persons/{id}` | Delete a person |

## Getting started

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download), the EF Core tools (`dotnet tool install --global dotnet-ef`) and SQL Server. The default connection string in `WebApi/appsettings.json` uses LocalDB on Windows.

```bash
git clone https://github.com/LeandroDBechara/MetalC.net.git
cd MetalC.net
dotnet ef database update --project Data --startup-project WebApi
dotnet run --project WebApi --launch-profile http
```

The API listens on `http://localhost:5202`, and in development publishes its OpenAPI document at `/openapi/v1.json`. `WebApi/WebApi.http` has sample requests.

## Status

- [x] People: domain, persistence and endpoints
- [ ] Visits: the entity and query use cases exist; persistence and endpoints are pending
- [ ] Automated tests

## Author

**Leandro David Bechara** · Information Systems Engineer
[Portfolio](https://leandro-d-bechara.vercel.app) · [LinkedIn](https://www.linkedin.com/in/leandrodavidbechara) · [GitHub](https://github.com/LeandroDBechara)
