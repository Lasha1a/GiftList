# GiftList

A backend API for creating and sharing gift wishlists, inspired by [giftlist.com](https://giftlist.com). Users create lists, add the gifts they'd like, and share them with friends and family so everyone knows what to buy.

Built as a portfolio project to practice clean, maintainable backend architecture in .NET.

## Tech Stack

- **.NET 9 / C#** – Web API
- **PostgreSQL** – relational database
- **Entity Framework Core** – data access
- **MediatR** – CQRS (commands and queries)
- **AWS** – cloud services (see [Cloud](#cloud))

## Architecture

The solution follows **Clean Architecture**, with dependencies pointing inward:

```
API  →  Application  →  Domain
          ↑
    Infrastructure
```

- **Domain** – entities and core business rules, with no external dependencies
- **Application** – use cases, split into **commands** and **queries** with **MediatR** (CQRS), plus validation and interfaces
- **Infrastructure** – PostgreSQL / EF Core, **repository pattern** implementations, AWS integrations
- **API** – controllers, middleware, and dependency injection setup

### Patterns used

- **Clean Architecture** – separation of concerns, easy to test and change
- **CQRS with MediatR** – reads and writes handled separately, one handler per use case
- **Repository pattern** – data access hidden behind interfaces

## Cloud

The project uses Amazon Web Services for: <!-- list the services you used, e.g. S3 for image storage, RDS for PostgreSQL, etc. -->

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL
- An AWS account, if you want to run the cloud features

### Run locally

```bash
git clone https://github.com/Lasha1a/GiftList.git
cd GiftList
```

1. Copy `appsettings.example.json` to `appsettings.Development.json` (or edit your existing config) and set your PostgreSQL connection string and AWS settings.
2. Apply the database migrations:
   ```bash
   dotnet ef database update --project <Infrastructure project> --startup-project <API project>
   ```
3. Run the API:
   ```bash
   dotnet run --project <API project>
   ```

The API will be available at `https://localhost:<port>`. If Swagger is enabled, open `/swagger` to try the endpoints.

## Branches

- `main` – stable version
- `dev` – active development
- `test` – testing

## Author

**Lasha Tinikashvili** – Backend Engineer (.NET / C#)
[LinkedIn](https://www.linkedin.com/in/lasha-tinikashvili-149472295/)
