# Architecture

## Overview

FraudSentinel.AI is a B2B fraud-detection platform built as:
- **Core engine** (`FraudSentinel.AI.Core`) — deterministic, explainable risk scoring.
- **REST API** (`FraudSentinel.AI.API`) — partner/system integration for real-time decisions.
- **Partner POC MCP servers** (3) — reference MCP implementations for OTT, Commerce, Banking.

## Components

```text
Partner System / Agent
        |
        | (calls partner MCP tools - POC templates provided)
        v
+---------------------------+      +-----------------------------+
| Partner MCP (OTT/Commerce | ---> | Partner Data (read-only)    |
| /Banking POC)             |      | (DB/API/events in real prod)|
+---------------------------+      +-----------------------------+
        |
        | signals / assessment request
        v
+---------------------------+
| FraudSentinel.AI.API      |
|  /api/fraud/ott           |
|  /api/fraud/orders        |
|  /api/fraud/bank-transactions |
+---------------------------+
        |
        v
+---------------------------+
| FraudSentinel.AI.Core     |
| Rule + scoring engine     |
| (explainable signals)     |
+---------------------------+
        |
        v
Decision: Allow / Challenge / Review / Block + reasons
```

## Integration model

1. Partner exposes controlled data via MCP tools (or API adapter).
2. Sentinel evaluates signals and returns explainable risk decision.
3. Partner enforces decision (allow, OTP/step-up, hold/review, block).

## Design decisions

- **Deterministic first:** rule engine is auditable and testable; ML/LLM can augment explanations later.
- **Separate MCP per domain:** mirrors partner boundaries and independent deployment.
- **Shared Core:** avoids rule drift between API and MCPs.
- **SQLite POC DBs:** separate seeded DB per MCP (`fraudsentinel-ott.db`, `fraudsentinel-commerce.db`, `fraudsentinel-banking.db`) for local/demo use.
- **Contract over implementation:** partners may use any tech stack; MCP tool spec is the contract.

## Security (POC vs production)

POC:
- API key via `X-API-Key`
- local dev keys in Development config

Production (required next):
- OIDC/mTLS/service identity, key rotation, per-partner scopes
- rate limiting, WAF, request limits
- audit logs, correlation IDs, OpenTelemetry
- PII minimization/masking/encryption
- tenant isolation and data governance
