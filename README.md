# Inventory Management Web API

A personal demo project built with ASP.NET Core Web API to demonstrate clean backend development, REST API design, Entity Framework Core, SQL Server, validation, exception handling, and unit testing.

## Technologies

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server / LocalDB
- Swagger / OpenAPI
- xUnit

## Architecture

The solution separates business logic, persistence, and API responsibilities into different projects.

```text
Client / Swagger
      |
      v
ASP.NET Core API
      |
      v
Application / Service Layer
      |
      v
Repository
      |
      v
Entity Framework Core
      |
      v
SQL Server
```

### Projects

```text
InventoryApiDemo.Api
InventoryApiDemo.Application
InventoryApiDemo.Domain
InventoryApiDemo.Infrastructure
InventoryApiDemo.UnitTests
```

## Features

- Create products
- Retrieve all products
- Retrieve product by ID
- Update products
- Delete products
- Request validation
- Duplicate product validation
- Global exception handling
- Structured HTTP responses
- Entity Framework Core migrations
- SQL Server persistence
- Swagger API documentation
- Unit tests

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product by ID |
| POST | `/api/products` | Create a product |
| PUT | `/api/products/{id}` | Update a product |
| DELETE | `/api/products/{id}` | Delete a product |

## HTTP Status Codes

The API uses appropriate HTTP responses, including:

- `200 OK`
- `201 Created`
- `204 No Content`
- `400 Bad Request`
- `404 Not Found`
- `409 Conflict`
- `500 Internal Server Error`

## Duplicate Product Handling

Product names are protected at two levels:

1. Application-level validation provides a friendly `409 Conflict` response.
2. A unique SQL Server index protects the database from duplicate values.

Example response:

```json
{
  "title": "Duplicate product",
  "status": 409,
  "detail": "A product with the name 'Wireless Keyboard' already exists."
}
```

## Unit Testing

The Application service layer is tested independently using xUnit and an in-memory fake repository.

Current result:

```text
Total tests: 7
Passed: 7
Failed: 0
```

## Running the Project

Update the connection string in:

```text
InventoryApiDemo.Api/appsettings.json
```

Example using SQL Server LocalDB:

```json
"ConnectionStrings": {
  "InventoryDatabase": "Server=(localdb)\\MSSQLLocalDB;Database=InventoryApiDemoDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Apply migrations:

```bash
dotnet ef database update --project ./InventoryApiDemo.Infrastructure/InventoryApiDemo.Infrastructure.csproj --startup-project ./InventoryApiDemo.Api/InventoryApiDemo.Api.csproj
```

Run the API:

```bash
dotnet run --project ./InventoryApiDemo.Api/InventoryApiDemo.Api.csproj
```

Open Swagger using the URL displayed by the application.

## Testing

Run:

```bash
dotnet test InventoryApiDemo.slnx
```

## Purpose

This is a personal portfolio/demo project created to demonstrate practical ASP.NET Core Web API development and backend troubleshooting skills.

It is not presented as paid client work.