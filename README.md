# MiniInventory

A simple ASP.NET Core Minimal API used for a Jenkins CI/CD learning lab.

The API manages a small in-memory product inventory and includes integration tests that can be run in a CI pipeline.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/products` | Return all products |
| GET | `/api/products/{id}` | Return a product by ID |
| POST | `/api/products` | Create a new product |
| DELETE | `/api/products/{id}` | Delete a product |

### Sample Data

The API starts with a few in-memory products:

- `Keyboard` - `750`
- `Mouse` - `350`
- `Monitor` - `4500`

## Repository Structure

```text
.
├── JenkinsLab.sln
├── README.md
├── MiniInventory/
│   ├── Endpoints/
│   │   └── ProductEndpoints.cs
│   ├── Models/
│   │   ├── CreateProductRequest.cs
│   │   └── Product.cs
│   ├── Services/
│   │   └── ProductService.cs
│   ├── MiniInventory.csproj
│   └── Program.cs
└── MiniInventory.Tests/
    ├── MiniInventory.Tests.csproj
    └── ProductApiTests.cs
```

## Prerequisites

- .NET SDK 10.0 (or a compatible SDK that can build `net10.0`)

## Restore and Build

From the repository root:

```bash
dotnet restore JenkinsLab.sln
dotnet build JenkinsLab.sln --configuration Release --no-restore
```

## Run the API

```bash
dotnet run --project MiniInventory
```

The API listens on the URLs configured by the local ASP.NET Core profile/environment (for local development, see `MiniInventory/Properties/launchSettings.json`).

## Run Tests

```bash
dotnet test JenkinsLab.sln --configuration Release --no-build
```

## Notes

- Storage is in-memory only (no database).
- The project is intentionally small and simple for CI/CD practice.
# jenkins-lab
