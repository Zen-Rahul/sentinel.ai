# 🛡️ FraudSentinel.AI

> **B2B, explainable fraud-detection platform** (REST API + MCP) that helps partners detect suspicious activity in real time and decide: **Allow / Challenge / Review / Block**.

<p>
  <img alt=".NET" src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="C#" src="https://img.shields.io/badge/C%23-ASP.NET_Core-239120?style=for-the-badge&logo=csharp&logoColor=white" />
  <img alt="MCP" src="https://img.shields.io/badge/MCP-Model_Context_Protocol-0F766E?style=for-the-badge&logo=protocolsdotio&logoColor=white" />
  <img alt="Swagger" src="https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge&logo=swagger&logoColor=black" />
  <img alt="SQLite" src="https://img.shields.io/badge/SQLite-Seeded_POC_DBs-003B57?style=for-the-badge&logo=sqlite&logoColor=white" />
  <img alt="EF Core" src="https://img.shields.io/badge/EF_Core-ORM-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="Security" src="https://img.shields.io/badge/API_Key-Auth-2563EB?style=for-the-badge&logo=keycdn&logoColor=white" />
</p>

---

## ⚡ What FraudSentinel does

FraudSentinel evaluates activity signals and returns an **explainable decision** (not a black box):

| Field | Meaning |
|---|---|
| `isSuspicious` | Whether the activity crossed the risk threshold |
| `riskScore` | `0-100` deterministic score |
| `riskLevel` | `Low` / `Medium` / `High` / `Critical` |
| `recommendedAction` | `Allow` / `Challenge` / `Review` / `Block` |
| `signals[]` | Reason codes + human-readable explanations + score impact |
| `summary` | Quick analyst-friendly decision summary |

---

## 🧩 Integration model (partner-facing)

> **Important:** The 3 MCP apps in this repo are **client-facing POC/reference implementations**. Partners can build their own MCP servers in **any tech stack**. The only thing that must stay compatible is the **MCP tool specification**.

```mermaid
flowchart LR
    P[Partner System / Agent] -->|calls tools| M[Partner MCP Server<br/>OTT / Commerce / Banking]
    M -->|read-only signals| D[(Partner Data / POC SQLite DB)]
    P -->|assessment request| A[FraudSentinel API]
    A --> C[FraudSentinel.Core<br/>Deterministic Rule Engine]
    C --> R[Decision + Risk Score + Signals]
    R --> E[Partner enforces action<br/>Allow / OTP / Hold / Block]
```

<details>
<summary><strong>How the integration works (step-by-step)</strong></summary>

1. **Partner exposes data (partner side).** Partner creates an MCP server (or secured adapter) exposing read-only signals (account/order/transaction context).
2. **FraudSentinel analyzes (our side).** Sentinel scores the signals using an explainable rule engine and returns a decision with reasons.
3. **Partner enforces (partner side).** Partner applies the action in their product: allow, step-up verification (OTP/3DS), manual review, or block.

</details>

---

## 🎯 Use cases

| Domain | Partner examples | What we detect | Example action |
|---|---|---|---|
| **OTT / Streaming** | Netflix, Prime Video | credential sharing, account takeover, impossible travel, brute force, VPN/proxy abuse, abnormal concurrency | block/limit stream, force re-auth |
| **E-commerce / Quick Commerce** | Amazon, Zepto, Zomato | velocity spikes, amount anomalies, new-account abuse, address/payment mismatch, bulk/bot ordering | OTP/3DS, hold, block/cancel order |
| **Banking / Fintech** | Banks, wallets, fintech apps | unusual amount/velocity, impossible travel, new beneficiary risk, new device + intl transfer, PIN/OTP brute force | step-up auth, hold, block, alert ops |

<details>
<summary><strong>Signal examples by domain</strong></summary>

### OTT
- Concurrent streams above plan limit
- Failed login bursts / brute-force pattern
- Multi-country / multi-IP access in 24h
- Impossible travel (geo jump)
- New device + recent password change
- VPN/proxy suspicion

### E-commerce / Quick Commerce
- Order amount spike vs user average
- High order velocity (24h)
- New account placing high-value order
- New shipping address + billing/shipping mismatch
- Unusual quantity per item
- Recent address change before high-value order

### Banking / Fintech
- Amount spike vs account average
- Daily limit breach
- High transaction velocity
- International + new/first-seen device
- New beneficiary + high-value outgoing transfer
- Failed PIN/OTP attempts
- Unusual-hour high-value transaction

</details>

---

## 🏗️ Solution structure

| Project | Role | Notes |
|---|---|---|
| `FraudSentinel.AI.Core` | Shared contracts + rule engine | deterministic scoring, no DB dependency |
| `FraudSentinel.AI.API` | Main fraud-detection REST API | Swagger + demo UI + API-key auth |
| `FraudSentinel.AI.MCP.Ott` | OTT partner-facing POC MCP | seeded SQLite DB: `fraudsentinel-ott.db` |
| `FraudSentinel.AI.MCP.Commerce` | Commerce partner-facing POC MCP | seeded SQLite DB: `fraudsentinel-commerce.db` |
| `FraudSentinel.AI.MCP.Banking` | Banking partner-facing POC MCP | seeded SQLite DB: `fraudsentinel-banking.db` |

<details>
<summary><strong>Project tree (quick view)</strong></summary>

```text
FraudSentinel.AI/
├── FraudSentinel.AI.Core/                 # Shared models + rule engine
├── FraudSentinel.AI.API/                  # REST API + Swagger + demo UI
├── FraudSentinel.AI.MCP.Ott/              # POC MCP (OTT) + SQLite + seed
├── FraudSentinel.AI.MCP.Commerce/         # POC MCP (Commerce) + SQLite + seed
├── FraudSentinel.AI.MCP.Banking/          # POC MCP (Banking) + SQLite + seed
├── docs/
│   ├── MCP_TOOL_SPEC.md                   # Partner MCP tool contract (source of truth)
│   ├── ARCHITECTURE.md
│   └── SECURITY.md
└── README.md
```

</details>

---

## 🔌 POC MCP servers (separate per domain)

Each MCP is a **separate app** with its **own seeded SQLite DB** (EF Core `HasData` + `EnsureCreated()` on startup).

| MCP | URL (dev) | DB | Seed IDs |
|---|---|---|---|
| OTT | `https://localhost:7191/mcp` | `fraudsentinel-ott.db` | `acct-1001` (suspicious), `acct-1002` (normal) |
| Commerce | `https://localhost:7192/mcp` | `fraudsentinel-commerce.db` | `ord-2001/u-2001` (suspicious), `ord-2002/u-2002` (normal) |
| Banking | `https://localhost:7193/mcp` | `fraudsentinel-banking.db` | `tx-9001/acc-9001` (suspicious), `tx-9002/acc-9002` (normal) |

### MCP tool contract (source of truth)

📄 **See:** [`docs/MCP_TOOL_SPEC.md`](docs/MCP_TOOL_SPEC.md)

<details>
<summary><strong>Tool list (all 3 MCPs)</strong></summary>

#### OTT MCP (`FraudSentinel.AI.MCP.Ott`)
- `get_account_stream_snapshot(accountId)`
- `get_recent_login_signals(accountId)`
- `assess_ott_activity(requestJson)`
- `get_recent_fraud_events(suspiciousOnly, take)`

#### Commerce MCP (`FraudSentinel.AI.MCP.Commerce`)
- `get_order_context(orderId)`
- `get_customer_order_history_snapshot(userId)`
- `assess_order_activity(requestJson)`
- `get_recent_fraud_events(suspiciousOnly, take)`

#### Banking MCP (`FraudSentinel.AI.MCP.Banking`)
- `get_transaction_context(transactionId)`
- `get_account_risk_snapshot(accountId)`
- `assess_bank_transaction(requestJson)`
- `get_recent_fraud_events(suspiciousOnly, take)`

</details>

---

## 🚀 Run locally

### Prerequisites
- .NET SDK with `net10.0` support

### 1) Configure keys (recommended: user-secrets)

```powershell
dotnet user-secrets set "FraudSentinel:ApiKey" "<api-key>" --project .\FraudSentinel.AI.API\FraudSentinel.AI.API.csproj
dotnet user-secrets set "McpSecurity:ApiKey" "<mcp-key>" --project .\FraudSentinel.AI.MCP.Ott\FraudSentinel.AI.MCP.Ott.csproj
dotnet user-secrets set "McpSecurity:ApiKey" "<mcp-key>" --project .\FraudSentinel.AI.MCP.Commerce\FraudSentinel.AI.MCP.Commerce.csproj
dotnet user-secrets set "McpSecurity:ApiKey" "<mcp-key>" --project .\FraudSentinel.AI.MCP.Banking\FraudSentinel.AI.MCP.Banking.csproj
```

> Dev defaults exist for local POC (`dev-local-key` for API, `dev-mcp-key` for MCPs). Do **not** commit real secrets.

### 2) Start services (separate terminals)

```powershell
dotnet run --project .\FraudSentinel.AI.API\FraudSentinel.AI.API.csproj
dotnet run --project .\FraudSentinel.AI.MCP.Ott\FraudSentinel.AI.MCP.Ott.csproj
dotnet run --project .\FraudSentinel.AI.MCP.Commerce\FraudSentinel.AI.MCP.Commerce.csproj
dotnet run --project .\FraudSentinel.AI.MCP.Banking\FraudSentinel.AI.MCP.Banking.csproj
```

### 3) Open

| Service | URL |
|---|---|
| Demo UI | `https://localhost:7188/` |
| Swagger | `https://localhost:7188/swagger` |
| API health | `https://localhost:7188/api/fraud/health` |
| OTT MCP | `https://localhost:7191/mcp` |
| Commerce MCP | `https://localhost:7192/mcp` |
| Banking MCP | `https://localhost:7193/mcp` |

---

## 🧪 Try the API (sample)

> Use header `X-API-Key: dev-local-key` for local dev.

<details>
<summary><strong>OTT example (curl)</strong></summary>

```powershell
curl -k -X POST "https://localhost:7188/api/fraud/ott" ^
  -H "Content-Type: application/json" ^
  -H "X-API-Key: dev-local-key" ^
  -d "{\"accountId\":\"acct-1001\",\"userId\":\"u-1001\",\"country\":\"IN\",\"previousCountry\":\"US\",\"concurrentStreams\":5,\"maxAllowedStreams\":2,\"isNewDevice\":true,\"failedLoginAttemptsLastHour\":6,\"distinctCountriesLast24Hours\":3,\"distinctIpsLast24Hours\":9,\"locationChangedRapidly\":true}"
```

</details>

<details>
<summary><strong>Commerce example (JSON)</strong></summary>

```json
{
  "userId": "u-2001",
  "platform": "amazon",
  "orderAmount": 1200,
  "averageOrderAmount": 80,
  "ordersLast24Hours": 7,
  "accountAgeDays": 3,
  "isNewDevice": true,
  "shippingAddressIsNew": true,
  "billingShippingMismatch": true,
  "quantityPerSingleItem": 12
}
```

</details>

<details>
<summary><strong>Bank transaction example (JSON)</strong></summary>

```json
{
  "accountId": "acc-9001",
  "amount": 5000,
  "currency": "USD",
  "transactionType": "transfer",
  "channel": "online",
  "averageTransactionAmount": 120,
  "transactionsLast24Hours": 18,
  "isInternational": true,
  "isNewDevice": true,
  "beneficiaryIsNew": true,
  "failedPinAttemptsLastHour": 3,
  "locationChangedRapidly": true,
  "previousCountry": "US",
  "country": "RO",
  "dailyLimit": 3000
}
```

</details>

---

## 🗄️ POC databases (separate per MCP)

Each MCP uses its own SQLite DB (created/seeded on startup):

- `fraudsentinel-ott.db`
- `fraudsentinel-commerce.db`
- `fraudsentinel-banking.db`

See per-MCP DB setup notes:
- [`FraudSentinel.AI.MCP.Ott/README.md`](FraudSentinel.AI.MCP.Ott/README.md)
- [`FraudSentinel.AI.MCP.Commerce/README.md`](FraudSentinel.AI.MCP.Commerce/README.md)
- [`FraudSentinel.AI.MCP.Banking/README.md`](FraudSentinel.AI.MCP.Banking/README.md)

---

## 📚 Docs

- [MCP Tool Specification](docs/MCP_TOOL_SPEC.md) *(partner contract)*
- [Architecture](docs/ARCHITECTURE.md)
- [Security & Configuration](docs/SECURITY.md)

---

## 🛣️ Next phase (post-MVP)

- Real partner adapters/connectors per company schema
- Persistent case/review queue + analyst dashboard + alerts
- ML/graph scoring with rule-engine guardrails
- OIDC/mTLS, multi-tenancy, rate limiting, audit/PII governance
- Rule versioning/calibration with labeled fraud data

---

## ⚠️ Notes

- POC uses local SQLite + startup seeding for easy demos.
- Dev keys are for local use only; configure secrets properly before sharing environments.
- This repo was modeled after the `Agentic.POS` architecture style (API + MCP + agent-ready integration).
