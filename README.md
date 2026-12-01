# Bookstore API

A RESTful backend API for an online bookstore built with ASP.NET Core and Entity Framework Core.

## Technologies Used

- .NET 10 / C# 13
- ASP.NET Core Web API
- Entity Framework Core with SQL Server
- ASP.NET Core Identity & JWT Authentication
- Mapster
- Swagger UI (OpenAPI 3)

## Project Structure

```
Bookstore/
├── Controllers/          # API Controllers
├── Models/               # Entity Models & Enums
├── DTOs/                 # Data Transfer Objects
├── Data/                 # DbContext, Entity Configurations & Seeder
├── Services/             # Business Logic Layer
│   └── Interfaces/       # Service Contracts
├── Properties/           # Launch & Profile Settings
├── wwwroot/              # Uploaded static files (e.g., covers)
└── appsettings.json      # Configuration settings
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server (LocalDB, Express, or Default Instance)

### Configuration

Ensure the connection string in `appsettings.json` points to your local SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=BookstoreDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### Database & Initial Data

The application automatically checks for and applies pending migrations on startup, and populates initial roles, admin/staff/customer accounts, categories, authors, and books.

Alternatively, you can run migrations manually via CLI:

```bash
dotnet ef database update
```

### Running the Project

From the project root directory:

```bash
dotnet run
```

Or open `Bookstore.slnx` in Visual Studio and press **F5**.

Once running, navigate to Swagger UI to explore and test the endpoints:

- `https://localhost:7023/swagger` (or `http://localhost:5025/swagger`)

## Default Seeded Accounts

| Role | Email | Password |
|---|---|---|
| Admin | admin@bookstore.com | Admin@123456 |
| Staff | staff@bookstore.com | Staff@123456 |
| Customer | customer@bookstore.com | Customer@123456 |
