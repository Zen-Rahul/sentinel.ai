# FraudSentinel.AI

**FraudSentinel.AI** is a B2B, explainable fraud-detection platform (REST API + MCP) that partners integrate to detect suspicious activity in real time and decide: **Allow / Challenge / Review / Block**.

## Refined product idea

FraudSentinel is designed as an integration platform:

1. **Partner exposes data (partner side).** OTT/e-commerce/banking companies expose controlled, read-only business signals through their own MCP server (or secured API adapter).
2. **FraudSentinel analyzes (our side).** Sentinel evaluates signals using a deterministic, explainable rule + risk-scoring engine and returns a decision with reasons.
3. **Partner enforces (partner side).** The partner applies the decision in their product (block session/order/transaction, trigger OTP/step-up auth, or send to manual review).

To make onboarding easy, this repo provides **3 separate POC MCP servers** (one per domain) that partners can use as reference templates.

## Use cases

### 1) OTT platforms (Netflix, Prime Video, etc.)
- **Goal:** Protect memberships and enforce fair use (e.g., one-user-one-membership / plan limits).
- **Partner MCP data:** login events, device/IP/geo, concurrent streams, failed logins, password/device changes, plan limits, session velocity.
- **Detects:** credential sharing, account takeover, impossible travel, brute force, VPN/proxy abuse, abnormal stream concurrency.
- **Actions:** block/limit stream, force re-auth/OTP, flag account for review.

### 2) E-commerce / quick commerce (Amazon, Zepto, Zomato, etc.)
- **Goal:** Prevent fraudulent/suspicious order placement; protect users and merchant revenue.
- **Partner MCP data:** order details, account age/history, device/IP, address changes, payment method, promo/cancel history, quantity patterns.
- **Detects:** velocity spikes, amount anomalies, new-account high-value abuse, address/payment mismatch, bulk/bot-like ordering, promo abuse.
- **Actions:** allow, step-up verification (OTP/3DS), hold for manual review, block/cancel order.

### 3) Banks / fintech
- **Goal:** Secure customer accounts and transactions in real time.
- **Partner MCP data:** transaction details, account profile/age, avg spend, device/IP/geo, beneficiary history, PIN/OTP failures, channel, limits.
- **Detects:** unusual amount/velocity, impossible travel, new beneficiary + high value, new device + international transfer, PIN/OTP brute force, mule-like patterns.
- **Actions:** allow, step-up auth, temporary hold, block transaction, alert customer/fraud ops.

## What is in this repo (MVP)

| Project | Purpose |
|---|---|
| `FraudSentinel.AI.Core` | Shared contracts + deterministic explainable fraud-scoring engine |
| `FraudSentinel.AI.API` | Sentinel REST API + Swagger + demo UI |
| `FraudSentinel.AI.MCP.Ott` | **POC MCP server for OTT partners** (SQLite-backed seeded data-access tools + OTT assessment tool) |
| `FraudSentinel.AI.MCP.Commerce` | **POC MCP server for e-commerce/quick-commerce partners** (SQLite-backed seeded data-access tools + order assessment tool) |
| `FraudSentinel.AI.MCP.Banking` | **POC MCP server for bank/fintech partners** (SQLite-backed seeded data-access tools + transaction assessment tool) |

## Tech stack

- .NET 10 (`net10.0`), ASP.NET Core Web API
- Swagger / OpenAPI
- MCP servers via `ModelContextProtocol.AspNetCore` (HTTP `/mcp`)
- EF Core + SQLite (separate DB per MCP, seeded via EF Core)
- API-key auth (`X-API-Key`)
- Deterministic, explainable scoring (no black-box dependency required; Semantic Kernel/LLM can be added later for analyst summaries)

## API endpoints (FraudSentinel.AI.API)

- `POST /api/fraud/ott` — assess OTT activity
- `POST /api/fraud/orders` — assess order activity
- `POST /api/fraud/bank-transactions` — assess bank transaction
- `GET /api/fraud/health` — health

Response includes: `isSuspicious`, `riskScore` (0-100), `riskLevel`, `recommendedAction`, `signals[]` (reason codes), `summary`.

## POC MCP servers (partner templates)

**Tool contract (source of truth):** see [docs/MCP_TOOL_SPEC.md](docs/MCP_TOOL_SPEC.md).

> **Important (partner-facing POC):** These MCP apps are sample/client-facing reference implementations we provide for partners. Partners can use **any tech stack** to build their own MCP servers; the only thing that matters is the **MCP tool specification** (tool names, inputs, and outputs) so FraudSentinel/agents can integrate consistently.
>
> Each POC MCP uses its own separate seeded SQLite DB:
> - `fraudsentinel-ott.db`
> - `fraudsentinel-commerce.db`
> - `fraudsentinel-banking.db`


Each MCP server exposes domain-specific tools (POC sample data tools + assessment + recent events):

- **OTT MCP** (`FraudSentinel.AI.MCP.Ott`): `get_account_stream_snapshot`, `get_recent_login_signals`, `assess_ott_activity`, `get_recent_fraud_events`
- **Commerce MCP** (`FraudSentinel.AI.MCP.Commerce`): `get_order_context`, `get_customer_order_history_snapshot`, `assess_order_activity`, `get_recent_fraud_events`
- **Banking MCP** (`FraudSentinel.AI.MCP.Banking`): `get_transaction_context`, `get_account_risk_snapshot`, `assess_bank_transaction`, `get_recent_fraud_events`


## Run locally

### Prerequisites
- .NET SDK with `net10.0` support

### Configure keys (recommended: user-secrets)

```powershell
dotnet user-secrets set "FraudSentinel:ApiKey" "<api-key>" --project .\FraudSentinel.AI.API\FraudSentinel.AI.API.csproj
dotnet user-secrets set "McpSecurity:ApiKey" "<mcp-key>" --project .\FraudSentinel.AI.MCP.Ott\FraudSentinel.AI.MCP.Ott.csproj
dotnet user-secrets set "McpSecurity:ApiKey" "<mcp-key>" --project .\FraudSentinel.AI.MCP.Commerce\FraudSentinel.AI.MCP.Commerce.csproj
dotnet user-secrets set "McpSecurity:ApiKey" "<mcp-key>" --project .\FraudSentinel.AI.MCP.Banking\FraudSentinel.AI.MCP.Banking.csproj
```

Dev defaults exist in `appsettings.Development.json` for local POC (`dev-local-key` for API, `dev-mcp-key` for MCPs). Do not commit real secrets.

### Run

```powershell
dotnet run --project .\FraudSentinel.AI.API\FraudSentinel.AI.API.csproj
dotnet run --project .\FraudSentinel.AI.MCP.Ott\FraudSentinel.AI.MCP.Ott.csproj
dotnet run --project .\FraudSentinel.AI.MCP.Commerce\FraudSentinel.AI.MCP.Commerce.csproj
dotnet run --project .\FraudSentinel.AI.MCP.Banking\FraudSentinel.AI.MCP.Banking.csproj
```

### Default local URLs

- API / demo UI: `https://localhost:7188/`
- Swagger: `https://localhost:7188/swagger`
- OTT MCP: `https://localhost:7191/mcp` (health: `/health`)
- Commerce MCP: `https://localhost:7192/mcp` (health: `/health`)
- Banking MCP: `https://localhost:7193/mcp` (health: `/health`)

## Sample request (OTT)

```powershell
curl -k -X POST "https://localhost:7188/api/fraud/ott" ^
  -H "Content-Type: application/json" ^
  -H "X-API-Key: dev-local-key" ^
  -d "{\"accountId\":\"acct-1001\",\"userId\":\"u-1001\",\"country\":\"IN\",\"previousCountry\":\"US\",\"concurrentStreams\":5,\"maxAllowedStreams\":2,\"isNewDevice\":true,\"failedLoginAttemptsLastHour\":6,\"distinctCountriesLast24Hours\":3,\"distinctIpsLast24Hours\":9,\"locationChangedRapidly\":true}"
```

## Next phase (post-MVP)

- Real partner MCP connectors/adapters per company schema
- Persistent case/review queue, analyst dashboard, alerts
- Feedback loop / ML scoring + graph/link analysis (keep rules as guardrails)
- Production IAM (OIDC/mTLS), multi-tenancy, rate limiting, audit/PII governance

## How to add a real database (per MCP)

Each MCP currently uses EF Core InMemory for POC (`FraudDb:Name`). To switch an MCP to a real database (e.g., SQL Server), apply these steps to that MCP project (`FraudSentinel.AI.MCP.Ott` / `FraudSentinel.AI.MCP.Commerce` / `FraudSentinel.AI.MCP.Banking`):

1. **Add EF Core provider package** (example: SQL Server)
   ```powershell
   dotnet add .\FraudSentinel.AI.MCP.Ott\FraudSentinel.AI.MCP.Ott.csproj package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16
   dotnet add .\FraudSentinel.AI.MCP.Ott\FraudSentinel.AI.MCP.Ott.csproj package Microsoft.EntityFrameworkCore.Design --version 10.0.16
   ```
   (Repeat for Commerce/Banking projects as needed.)

2. **Add connection string** in that MCP `appsettings.json` (or user-secrets):
   ```json
   "ConnectionStrings": {
     "FraudDb": "Server=.;Database=FraudSentinelOttDb;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```
   Use a separate DB name per MCP (e.g., `FraudSentinelOttDb`, `FraudSentinelCommerceDb`, `FraudSentinelBankingDb`).

3. **Update `Program.cs`** to use the provider instead of InMemory:
   ```csharp
   builder.Services.AddDbContextFactory<FraudDbContext>(options =>
   {
       var cs = builder.Configuration.GetConnectionString("FraudDb");
       options.UseSqlServer(cs); // requires using Microsoft.EntityFrameworkCore;
   });
   ```

4. **Create migration and update database** (run from repo root):
   ```powershell
   dotnet ef migrations add InitialCreate --project .\FraudSentinel.AI.MCP.Ott\FraudSentinel.AI.MCP.Ott.csproj --startup-project .\FraudSentinel.AI.MCP.Ott\FraudSentinel.AI.MCP.Ott.csproj
   dotnet ef database update --project .\FraudSentinel.AI.MCP.Ott\FraudSentinel.AI.MCP.Ott.csproj --startup-project .\FraudSentinel.AI.MCP.Ott\FraudSentinel.AI.MCP.Ott.csproj
   ```
   (Repeat per MCP with its own project.)

5. **(Optional) Seed data** in `Program.cs` after `EnsureCreatedAsync()` / migrations, or via a dedicated seeder, so `get_*` and `get_recent_fraud_events` return data on first run.

> Keep DBs separate per domain MCP to mirror partner boundaries and reduce blast radius.





