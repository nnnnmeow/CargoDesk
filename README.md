# CargoDesk

Pet-project: internal shipment desk for a freight forwarding company.
Built as a portfolio project.
## Features

- Status workflow with validation (`Created` → `Booked` → `InTransit` → `Delivered` / `Delayed`)
- Status change history with notes
- Query filters: status, client, search
- Reports: active, delayed, summary
- Seed data for demo
- Swagger UI for manual testing

## Tech stack

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger

## Project structure

```text
CargoDesk/
├── CargoDesk.Api
├── CargoDesk.Core
└── CargoDesk.Infrastructure
```

## Getting started

### Requirements

- .NET SDK 10.x
- `dotnet-ef`

### Run

```bash
git clone https://github.com/nnnnmeow/CargoDesk.git
cd CargoDesk
dotnet run --project CargoDesk.Api
```

On startup the app will:

1. apply EF migrations
2. seed demo data (if database is empty)

### URLs

- Swagger UI: http://localhost:5268/swagger
- OpenAPI JSON: http://localhost:5268/openapi/v1.json

## API endpoints

### Shipments

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/shipments` | List shipments (optional: `?status=`, `?clientId=`, `?search=`) |
| GET | `/api/shipments/{id}` | Shipment details + status history |
| POST | `/api/shipments` | Create shipment |
| PATCH | `/api/shipments/{id}/status` | Change status |

### Reports

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/reports/active` | Booked + InTransit shipments |
| GET | `/api/reports/delayed` | Delayed shipments |
| GET | `/api/reports/summary` | Count by status |

## Example requests

### Create shipment

```json
POST /api/shipments
{
  "clientId": 1,
  "origin": "Gdańsk",
  "destination": "Berlin",
  "cargoDescription": "Spare parts"
}
```

### Update status

```json
PATCH /api/shipments/5/status
{
  "status": "Booked",
  "note": "Carrier assigned"
}
```

Status values: `Created`, `Booked`, `InTransit`, `Delivered`, `Delayed`.

## Demo data

After a fresh database, shipments are seeded with different statuses for testing filters and reports.

To reset seed:

```bash
rm -f CargoDesk.Api/cargodesk.db CargoDesk.Api/cargodesk.db-shm CargoDesk.Api/cargodesk.db-wal
dotnet run --project CargoDesk.Api
```

## Manual testing

- Swagger UI: interactive testing in browser
- `CargoDesk.Api/CargoDesk.Api.http`: ready-made requests for Rider / VS Code

## Screenshots

### Swagger UI

![Swagger UI](docs/screenshots/swagger.jpg)

### Shipments list

![GET /api/shipments](docs/screenshots/shipments-list.jpg)

### Filtered shipments

![GET /api/shipments?status=...](docs/screenshots/shipments-filtered.jpg)

### Reports summary

![GET /api/reports/summary](docs/screenshots/reports-summary.jpg)

## Next steps

- [ ] WPF desktop UI for dispatchers
- [ ] Microsoft 365 / email notifications on `Delayed`
- [ ] External tracking API integration
- [ ] Unit tests for `ShipmentStatusRules`