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

## Local setup (all databases on this computer)

The app currently runs in **local mode** (`CloudEnabled = false` in `ApiClient.cs`): every database is local, the cloud backup, offline queue and sync are switched off, and the Sync button is hidden.

1. Put the Master database and each tenant database on the local SQL Server or LocalDB instance.
2. In the Master database, make sure each client company is registered and linked to its own tenant database (server name, database name and credential key). The Super Admin screen "Manage Clients & Link DBs" does this.
3. In `appsettings.Development.json`, each credential key used by a tenant needs an entry under `TenantCredentials` (the existing `TenantA`, `TenantB` and `TenantC` use Windows authentication). Several tenants may share one key.
4. Keep `PinnedTenant` switched off (it is stored as `_PinnedTenant_off`). When it is on, every company is forced onto one database.
5. Start `ERP.api`, then the desktop client, and sign in as the Owner of each company in turn.

### Demo data for the three clients

The repo can rebuild the three demo clients (A = Micro, B = Small, C = Medium) with plan-appropriate data, so every machine ends up with the same databases. Stop the API and close any SSMS windows connected to the demo databases, then run this in the `ERP.api` folder:

```
dotnet run --launch-profile https -- --seed-demo
```

It drops and recreates each client's tenant database from the migrations (the Master database is created if missing), registers the companies, and resets their users. It only runs in Development, and it only touches databases linked to COMP-A, COMP-B and COMP-C whose names start with `HoneyCrumb`. Use `--no-reset` to fill only databases that are empty.

| Client | Plan | What gets seeded |
|---|---|---|
| COMP-A | Micro | menu, ingredients, customers, 55 orders with payments, production batches, stock ledger |
| COMP-B | Small | everything in Micro, plus 62 orders, suppliers, 14 purchase orders, 5 employees and 25 payroll records |
| COMP-C | Medium | everything in Small, plus 72 orders, 3 branches, 20 purchase orders, 8 employees and 40 payroll records |

Demo logins (password `Demo1234`, or set `Seed:Demo:Password`; the Owner and Manager access codes are `1234` and `5678`):

| Company code | Owner | Manager | Staff |
|---|---|---|---|
| COMP-A | ownera | managera | staffa |
| COMP-B | ownerb | managerb | staffb |
| COMP-C | ownerc | managerc | staffc |

If no Super Admin exists, `superadmin` is created with the same password. Do not use this seeder or the demo password anywhere except a development machine.

### Using this project next to other copies on the same computer

By default this project uses the databases `HoneyCrumbMaster` and `HoneyCrumbTenantA/B/C` and the port 7247. If other copies of the project already live on the machine, give this copy its own names so nothing is shared:

1. Clone into a **new** folder.
2. Copy `ERP.api/appsettings.Local.example.json` to `ERP.api/appsettings.Local.json` (it is git-ignored, so it stays on that copy only). It makes this copy use `HCDemoMaster` and `HCDemoTenantA/B/C`. Pick other names if those already exist.
3. Run the demo seeder. It prints exactly which databases it will create or drop and asks you to type the Master database name before it drops anything. If it lists a database you do not recognise as this copy's, answer with anything else to cancel.
4. Two copies cannot run their API at the same time on the same port. To run both, add `"Urls": "https://localhost:7300"` to this copy's `appsettings.Local.json` and set the Windows environment variable `HONEYCRUMB_API_URL` to `https://localhost:7300/` before starting the desktop app.

### Creating or resetting the Super Admin

If you do not have a Super Admin account (or forgot its password), the API can create one on startup. Keep the values out of git by using user-secrets (run these in the `ERP.api` folder):

```
dotnet user-secrets set "Seed:SuperAdmin:UserName" "superadmin"
dotnet user-secrets set "Seed:SuperAdmin:Password" "ChooseAPassword1"
```

Start the API once. The log shows `Super Admin 'superadmin' was created.` Then sign in with a **blank** company code. To reset a forgotten password later, also set `Seed:SuperAdmin:ResetPassword` to `true`, start the API once, then remove the secrets:

```
dotnet user-secrets remove "Seed:SuperAdmin:Password"
dotnet user-secrets remove "Seed:SuperAdmin:ResetPassword"
```

The password needs at least 6 characters including a digit and a lowercase letter. An existing company user is never changed by this.

To bring the cloud backup back later, set `CloudEnabled` to `true` and review the sync design first (the intended design is local first, with the cloud as a one-way backup).

## Business processes

- **Order to cash.** A Staff member takes an order (Pending), stock is deducted at once, and the order moves Pending → Baking → Ready → Completed, or Cancelled. Cancelling puts the stock back. Payments can be partial; the order shows Unpaid, Partial or Paid. A cancelled order cannot be reopened and a completed one cannot be cancelled.
- **Prices on an order.** Each line keeps the price the customer was quoted. Editing an order only uses today's menu price for products newly added to it.
- **Stock ledger.** Every change to stock (order, edit, cancel, purchase, production, manual adjustment) writes a stock transaction, so the ledger always explains the quantity on hand.
- **Procurement.** A purchase order is Pending until received; receiving adds stock once. Archived purchase orders cannot be received.
- **Production.** A batch consumes the product's recipe ingredients and adds finished stock. It is refused if an ingredient is short.
- **Payroll.** Contributions and withholding tax are computed on save. The Payroll screen has a "+ New employee" link, so a Small plan (which has no Human Resource screen) can still add the employees it pays. There is one payroll record per employee and pay period, and a Paid record can no longer be edited.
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
