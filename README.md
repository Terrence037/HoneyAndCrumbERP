# Honey & Crumb ERP

A multi-tenant ERP for bakeries. Each client (company) buys a subscription plan, and their data lives in its own tenant database. Client records, users and subscriptions live in the shared **Master database**.

## Solution structure

| Project | Purpose |
|---|---|
| `ERP.api` | ASP.NET Core Web API (.NET 10). Controllers, DTOs, startup. |
| `ERP.domain` | Entities (Order, Product, Employee, Branch, Payroll...). |
| `ERP.infrastructure` | EF Core contexts (Master and Tenant), migrations, tenant database resolver. |
| `HoneyAndCrumb.Client` | WinForms desktop app (.NET Framework 4.7.2). Talks to the API through `ApiClient`. |

## Roles (from the Use Case Diagram)

| Role | Who | Default access |
|---|---|---|
| Super Admin | The system maker | Manage Clients & Link DBs, Manage Subscriptions, Platform Dashboard & BI |
| Owner | The client who bought the system | Every module included in their plan |
| Manager | Assigned by the Owner | Dashboard, Business Intelligence, Supply Chain, Payroll, Financial Statements, Human Resource, Branching, Staff & Permissions |
| Staff | Assigned by the Owner | Sales - Take Order, Record Payment, Track Order Status, Operational Reports & Print |

The Owner can grant any module in the plan to any Manager or Staff in Staff & Permissions. The defaults above only pre-fill that screen.

## Subscription plans

- **Micro**: Sales, Record Payment, Track Order Status, Operational Reports, Customers, Menu, Ingredients, Staff & Permissions.
- **Small** (Micro +): Dashboard, Business Intelligence, Supply Chain, Payroll, Financial Statements.
- **Medium** (Small +): Human Resource, Branching.

A client can add individual modules on top of a plan as add-ons (`CompanyAddOn`).

## Naming convention

Anything that appears in the Use Case Diagram (roles, plans, use cases) must use exactly the diagram's name in the UI and in code. System functions that are not in the diagram can be named freely.

## Configuration

Real connection strings and passwords must never be committed.

- Development uses LocalDB (`appsettings.Development.json`).
- For hosting (MonsterASP.net), copy `ERP.api/appsettings.Production.example.json` to `appsettings.Production.json` on the server, or set the same keys as environment variables or in the host's configuration panel. `appsettings.Production.json` is git-ignored.
- Tenant databases are found through the Master database (`CompanyDatabase`) and their credentials through `TenantCredentials:<CredentialKey>`.

## Running locally

1. Start `ERP.api` (it listens on `https://localhost:7247`).
2. Run `HoneyAndCrumb.Client`. It uses the cloud API when reachable and falls back to the local API when offline, queuing changes in `%LocalAppData%\HoneyAndCrumb\sync_queue.json` until they can sync.

## Known gaps / roadmap

- API authentication (JWT) and tenant isolation checks.
- HTTPS for the cloud base URL in `ApiClient`.
- Move business logic out of large controllers into services, and add tests.
