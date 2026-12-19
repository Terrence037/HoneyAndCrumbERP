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

## Business processes

- **Order to cash.** A Staff member takes an order (Pending), stock is deducted at once, and the order moves Pending → Baking → Ready → Completed, or Cancelled. Cancelling puts the stock back. Payments can be partial; the order shows Unpaid, Partial or Paid. A cancelled order cannot be reopened and a completed one cannot be cancelled.
- **Prices on an order.** Each line keeps the price the customer was quoted. Editing an order only uses today's menu price for products newly added to it.
- **Stock ledger.** Every change to stock (order, edit, cancel, purchase, production, manual adjustment) writes a stock transaction, so the ledger always explains the quantity on hand.
- **Procurement.** A purchase order is Pending until received; receiving adds stock once. Archived purchase orders cannot be received.
- **Production.** A batch consumes the product's recipe ingredients and adds finished stock. It is refused if an ingredient is short.
- **Payroll.** Contributions and withholding tax are computed on save. There is one payroll record per employee and pay period, and a Paid record can no longer be edited.
- **Onboarding.** The Super Admin registers a client company (plan Micro, Small or Medium), links its database, and creates the Owner, who then sets up Managers and Staff.

## Security

- **Login tokens (JWT).** `POST /auth/login` returns a signed token. The desktop client sends it with every request. Tokens expire after 12 hours (`Jwt:ExpiryHours`), after which the user signs in again.
- **Every endpoint requires a login** except `POST /auth/login` and the health check at `/`.
- **Tenant isolation.** A signed-in user can only reach `tenant/{companyId}/...` routes for their own company. Super Admin can reach any company.
- **Role rules enforced by the API**, not just by hiding buttons:
  - Companies, linking databases and platform BI are Super Admin only.
  - Managing staff and permissions needs the Owner, or a Manager who was granted *Staff & Permissions*.
  - Only an Owner or Super Admin can create an Owner account or import a tenant snapshot.

### Required setting: `Jwt:Key`

The API refuses to start without a secret of at least 32 characters. Generate one (PowerShell):

```
$b = New-Object byte[] 48; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); [Convert]::ToBase64String($b)
```

Set it on the host as the environment variable `Jwt__Key` (or in the host's configuration panel). Never commit it. Development uses a dev-only key from `appsettings.Development.json`.

### Offline / local API

The local API runs in Development with `"Auth:Enforce": false` so offline mode keeps working with tokens issued by the cloud. This flag is **ignored outside Development**, so a hosted API always enforces login. If you log in while offline, queued changes cannot sync to the cloud until you log in again while online.

## Known gaps / roadmap

- Module-level enforcement on the API (today, per-module access such as Payroll is enforced by the desktop app).
- Rate limiting on login.
- HTTPS for the cloud base URL in `ApiClient`.
- Move business logic out of large controllers into services, and add tests.
