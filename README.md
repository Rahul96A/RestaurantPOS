# RestaurantPOS

A cloud-based Restaurant POS system inspired by Petpooja POS, built with modern technologies.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| **Backend** | .NET 8 Minimal APIs, Entity Framework Core 8, C# |
| **Frontend** | React 18+, Vite, TypeScript, Mantine UI, TanStack Query |
| **Database** | SQLite (dev), SQL Server (prod) |
| **Real-time** | SignalR (WebSocket) for kitchen display |
| **Auth** | JWT Bearer with role-based access (Admin, Manager, Cashier, Kitchen) |

## Architecture

```
RestaurantPOS/
├── src/
│   ├── RestaurantPOS.Domain/          # Entities, Value Objects, Interfaces
│   ├── RestaurantPOS.Application/     # Services, DTOs, Business Logic
│   ├── RestaurantPOS.Infrastructure/  # EF Core, Repositories, Data Access
│   └── RestaurantPOS.Api/             # Minimal API Endpoints, Auth, Middleware
├── frontend/                          # React SPA
│   └── src/
│       ├── api/                       # Axios client, endpoint wrappers
│       ├── entities/                  # TypeScript type definitions
│       ├── features/                  # Feature modules (pos, menu, kitchen, etc.)
│       ├── hooks/                     # Auth store, SignalR hooks
│       └── shared/                    # Constants, shared components
├── docker-compose.yml
├── nginx.conf
└── .github/workflows/ci.yml
```

## Modules

| Module | Description |
|--------|------------|
| **POS/Billing** | Multi-terminal orders, item discounts, GST tax split, multi-payment |
| **Inventory** | Stock tracking, purchase orders, supplier management, low-stock alerts |
| **Menu** | Categories, items, modifiers, online visibility toggle, stock-aware availability |
| **CRM & Loyalty** | Customer profiles, tiered rewards (Bronze-Platinum), points ledger |
| **KOT & Kitchen** | Real-time kitchen board via SignalR, status flow, station filtering |
| **Online Orders** | Webhook ingestion (Zomato/Swiggy simulated), status mapping |
| **Staff & Access** | Role-based permissions, audit logs, session management |

## Quick Start

### Prerequisites

- .NET 8 SDK
- Node.js 20+
- (Optional) Docker & Docker Compose

### Backend

```bash
cd RestaurantPOS
dotnet restore
dotnet run --project src/RestaurantPOS.Api
```

API runs at `http://localhost:5000` with Swagger UI at `/swagger`.

### Frontend

```bash
cd frontend
npm install
npm run dev
```

App runs at `http://localhost:5173`.

### Docker

```bash
docker compose up --build
```

Access via `http://localhost` (nginx reverse proxy).

## Environment Variables

### Backend (`appsettings.json` or env vars)

| Variable | Description | Default |
|----------|------------|---------|
| `DatabaseProvider` | `Sqlite` or `SqlServer` | `Sqlite` |
| `ConnectionStrings__Sqlite` | SQLite connection string | `Data Source=restaurantpos.db` |
| `ConnectionStrings__SqlServer` | SQL Server connection string | - |
| `Jwt__Secret` | JWT signing secret (min 32 chars) | Set in appsettings |
| `Jwt__Issuer` | JWT issuer | `RestaurantPOS` |
| `Jwt__Audience` | JWT audience | `RestaurantPOS.Client` |
| `Cors__Origins__0` | Allowed CORS origin | `http://localhost:5173` |

### Frontend (`.env`)

| Variable | Description | Default |
|----------|------------|---------|
| `VITE_API_URL` | Backend API base URL | `http://localhost:5000` |

## Seed Data

On first run in Development mode, the database is auto-seeded with:

- **Users**: admin/Admin@123, manager/Manager@123, cashier/Cashier@123, kitchen/Kitchen@123
- **Menu**: 15 items across 5 categories (Starters, Main Course, Breads, Beverages, Desserts)
- **Inventory**: 10 stock items with 2 suppliers
- **Customers**: 3 sample customers with loyalty tiers
- **Modifiers**: Spice Level and Add-Ons groups

## API Endpoints

All endpoints are documented in Swagger UI (`/swagger`). Key groups:

- `POST /api/auth/login` - Authenticate and get JWT
- `GET/POST /api/orders` - Order management
- `GET/POST /api/menu/*` - Menu CRUD
- `GET/POST /api/inventory/*` - Stock and purchase orders
- `GET/POST /api/customers/*` - CRM and loyalty
- `GET/PUT /api/kitchen/*` - KOT management (SignalR-connected)
- `GET/PUT /api/online-orders/*` - Online order ingestion
- `GET/POST /api/staff/*` - User management (Admin only)
- `WS /hubs/kitchen` - SignalR hub for real-time KOT updates
