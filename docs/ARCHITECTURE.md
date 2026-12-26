# 🏛️ Architecture — FraudSentinel.AI

> How FraudSentinel integrates with partner systems using explainable fraud scoring + MCP.

## Overview

FraudSentinel.AI is built as:

- **`FraudSentinel.AI.Core`** — deterministic, explainable risk-scoring engine (shared)
- **`FraudSentinel.AI.API`** — REST API for real-time decisions
- **3 Partner POC MCP servers** — OTT / Commerce / Banking (separate apps + separate DBs)

## Component diagram

```mermaid
flowchart TB
    subgraph Partner Side
      P[Partner App / Agent]
      PMCP[Partner MCP Server<br/>OTT / Commerce / Banking POC]
      PDATA[(Partner Data<br/>POC SQLite DB)]
      P --> PMCP
      PMCP --> PDATA
    end

    subgraph FraudSentinel Side
      API[FraudSentinel.AI.API]
      CORE[FraudSentinel.AI.Core<br/>Rule Engine]
      API --> CORE
    end

    P -->|submit signals / request assessment| API
    CORE -->|riskScore + riskLevel + action + signals| P
    P -->|enforce decision| ACTION[Allow / Challenge / Review / Block]
```

## Integration flow

```mermaid
sequenceDiagram
    participant Partner as Partner System
    participant MCP as Partner MCP (POC)
    participant API as FraudSentinel API
    participant Core as Rule Engine

    Partner->>MCP: get_* context/snapshot tool
    MCP-->>Partner: domain signals (from seeded DB in POC)
    Partner->>API: POST /api/fraud/{domain}
    API->>Core: Assess(request)
    Core-->>API: FraudAssessment (score, level, action, signals)
    API-->>Partner: decision response
    Partner->>Partner: enforce Allow/Challenge/Review/Block
```

## Design decisions

| Decision | Why |
|---|---|
| Deterministic rule engine first | Auditable, testable, explainable decisions |
| Separate MCP per domain | Mirrors partner boundaries; independent deploy/scale |
| Shared Core library | Prevents rule drift between API and MCPs |
| SQLite per MCP (POC) | Zero-infra local demo; easy to replace with real DB |
| Contract-first MCP spec | Partners can use any tech stack; only tool contract must match |

## POC DBs (separate)

- `fraudsentinel-ott.db`
- `fraudsentinel-commerce.db`
- `fraudsentinel-banking.db`

## Production hardening (next)

- OIDC/mTLS, per-partner scoped auth, key rotation
- Rate limiting, request quotas, WAF
- Audit trail + correlation IDs + OpenTelemetry
- PII minimization/masking/encryption
- Rule versioning, calibration, and test fixtures
