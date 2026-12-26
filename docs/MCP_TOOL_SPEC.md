# FraudSentinel.AI — Client MCP Tool Specification (POC)

This document defines the **MCP tool contract** for the 3 client-facing POC MCP servers:
- `FraudSentinel.AI.MCP.Ott` (OTT / streaming)
- `FraudSentinel.AI.MCP.Commerce` (e-commerce / quick commerce)
- `FraudSentinel.AI.MCP.Banking` (bank / fintech)

> **Important:** These are sample reference MCPs. Partners may implement in **any tech stack**. The only thing that must remain compatible is the **tool specification** (tool name, purpose, input schema, output schema).

## Common conventions

- Transport: MCP over HTTP (`/mcp`) in the POC.
- Auth (POC): `X-API-Key` header (partner implementation may use their own auth; keep it secure).
- IDs: strings (`accountId`, `userId`, `orderId`, `transactionId`).
- Timestamps: ISO-8601 UTC (`2026-01-01T00:00:00Z`).
- Amounts: decimal numbers.
- Error response (recommended): `{ "error": "..." }`
- Assessment response: common `FraudAssessment` object (see below).

### Common response: `FraudAssessment`

```json
{
  "isSuspicious": true,
  "riskScore": 85,
  "riskLevel": "Critical",
  "recommendedAction": "Block",
  "summary": "Suspicious OTT activity detected...",
  "signals": [
    { "code": "OTT_IMPOSSIBLE_TRAVEL", "description": "...", "scoreImpact": 30 }
  ],
  "assessedAtUtc": "2026-01-01T00:00:00Z",
  "assessmentId": "..."
}
```

Enums:
- `riskLevel`: `Low` | `Medium` | `High` | `Critical`
- `recommendedAction`: `Allow` | `Challenge` | `Review` | `Block`

---

## 1) OTT MCP (partner: Netflix/Prime-like)

**POC DB (sample):** `fraudsentinel-ott.db` (separate per MCP).  
**Seed sample IDs:** `acct-1001` (suspicious), `acct-1002` (normal).

### Tool: `get_account_stream_snapshot`
**Purpose:** Return current account/plan/stream context for a member account.

**Input**
```json
{ "accountId": "acct-1001" }
```

**Output (example)**
```json
{
  "accountId": "acct-1001",
  "userId": "u-1001",
  "plan": "Premium",
  "maxAllowedStreams": 2,
  "activeStreams": 3,
  "knownDevices": ["tv-livingroom-01", "phone-rahul-01"],
  "recentCountries": ["IN", "US"]
}
```

### Tool: `get_recent_login_signals`
**Purpose:** Return recent auth/session risk signals for an account.

**Input**
```json
{ "accountId": "acct-1001" }
```

**Output (example)**
```json
{
  "accountId": "acct-1001",
  "failedLoginAttemptsLastHour": 6,
  "distinctCountriesLast24Hours": 3,
  "distinctIpsLast24Hours": 9,
  "lastLoginCountry": "IN",
  "previousCountry": "US",
  "locationChangedRapidly": true,
  "isNewDevice": true,
  "lastSeenUtc": "2026-01-01T00:00:00Z"
}
```

### Tool: `assess_ott_activity`
**Purpose:** Evaluate OTT activity for credential sharing / account takeover / stream abuse.

**Input**
```json
{
  "requestJson": "{...OttActivityRequest JSON...}"
}
```

`OttActivityRequest` schema (fields):
```json
{
  "userId": "u-1001",
  "accountId": "acct-1001",
  "ipAddress": "1.2.3.4",
  "country": "IN",
  "city": "Mumbai",
  "deviceId": "dev-1",
  "deviceType": "tv|mobile|web|tablet",
  "eventTimeUtc": "2026-01-01T00:00:00Z",
  "concurrentStreams": 5,
  "maxAllowedStreams": 2,
  "isNewDevice": true,
  "failedLoginAttemptsLastHour": 6,
  "distinctCountriesLast24Hours": 3,
  "distinctIpsLast24Hours": 9,
  "watchMinutesLastHour": 130,
  "locationChangedRapidly": true,
  "previousCountry": "US",
  "isVpnOrProxySuspected": false,
  "passwordChangedRecently": false
}
```
**Required:** `userId` or `accountId`.

**Output:** `FraudAssessment` (common schema).

### Tool: `get_recent_fraud_events`
**Purpose:** List recent OTT assessments stored by MCP.

**Input**
```json
{ "suspiciousOnly": true, "take": 20 }
```

**Output (example)**
```json
{
  "count": 1,
  "items": [
    {
      "id": 1,
      "assessmentId": "...",
      "domain": "ott",
      "subjectId": "acct-1001",
      "isSuspicious": true,
      "riskScore": 85,
      "riskLevel": "Critical",
      "recommendedAction": "Block",
      "summary": "...",
      "assessedAtUtc": "2026-01-01T00:00:00Z"
    }
  ]
}
```

---

## 2) Commerce MCP (partner: Amazon/Zepto/Zomato-like)

**POC DB (sample):** `fraudsentinel-commerce.db` (separate per MCP).  
**Seed sample IDs:** `ord-2001` / `u-2001` (suspicious), `ord-2002` / `u-2002` (normal).

### Tool: `get_order_context`
**Purpose:** Return order details needed for fraud checks.

**Input**
```json
{ "orderId": "ord-2001" }
```

**Output (example)**
```json
{
  "orderId": "ord-2001",
  "userId": "u-2001",
  "platform": "marketplace",
  "orderAmount": 1200.00,
  "currency": "USD",
  "itemCount": 6,
  "paymentMethod": "card",
  "shippingAddressIsNew": true,
  "billingShippingMismatch": true
}
```

### Tool: `get_customer_order_history_snapshot`
**Purpose:** Return customer history/velocity/risk signals.

**Input**
```json
{ "userId": "u-2001" }
```

**Output (example)**
```json
{
  "userId": "u-2001",
  "accountAgeDays": 3,
  "averageOrderAmount": 80.00,
  "ordersLast24Hours": 7,
  "totalSpendLast24Hours": 1450.00,
  "cancelledOrdersLast30Days": 4,
  "addressChangedRecently": true
}
```

### Tool: `assess_order_activity`
**Purpose:** Evaluate an order for suspicious/fraudulent placement.

**Input**
```json
{ "requestJson": "{...OrderActivityRequest JSON...}" }
```

`OrderActivityRequest` schema (fields):
```json
{
  "userId": "u-2001",
  "orderId": "ord-2001",
  "platform": "amazon|zepto|zomato|generic",
  "orderAmount": 1200.00,
  "currency": "USD",
  "itemCount": 6,
  "category": "electronics",
  "paymentMethod": "card|cod|wallet|upi",
  "ipAddress": "1.2.3.4",
  "country": "US",
  "city": "Seattle",
  "deviceId": "dev-1",
  "isNewDevice": true,
  "orderTimeUtc": "2026-01-01T00:00:00Z",
  "ordersLast24Hours": 7,
  "totalSpendLast24Hours": 1450.00,
  "averageOrderAmount": 80.00,
  "accountAgeDays": 3,
  "shippingAddressIsNew": true,
  "billingShippingMismatch": true,
  "promoCodeUsed": false,
  "quantityPerSingleItem": 12,
  "isHighValueCategory": true,
  "cancelledOrdersLast30Days": 4,
  "addressChangedRecently": true
}
```
**Required:** `userId`; `orderAmount >= 0`.

**Output:** `FraudAssessment`.

### Tool: `get_recent_fraud_events`
**Purpose:** List recent commerce assessments stored by MCP.

**Input**
```json
{ "suspiciousOnly": true, "take": 20 }
```

**Output:** same shape as OTT `get_recent_fraud_events` with `domain` = `commerce`.

---

## 3) Banking MCP (partner: bank/fintech)

**POC DB (sample):** `fraudsentinel-banking.db` (separate per MCP).  
**Seed sample IDs:** `tx-9001` / `acc-9001` (suspicious), `tx-9002` / `acc-9002` (normal).

### Tool: `get_transaction_context`
**Purpose:** Return transaction details needed for fraud checks.

**Input**
```json
{ "transactionId": "tx-9001" }
```

**Output (example)**
```json
{
  "transactionId": "tx-9001",
  "accountId": "acc-9001",
  "amount": 5000.00,
  "currency": "USD",
  "transactionType": "transfer",
  "channel": "online",
  "isInternational": true,
  "beneficiaryIsNew": true
}
```

### Tool: `get_account_risk_snapshot`
**Purpose:** Return account history/limits/device/location risk signals.

**Input**
```json
{ "accountId": "acc-9001" }
```

**Output (example)**
```json
{
  "accountId": "acc-9001",
  "accountAgeDays": 20,
  "averageTransactionAmount": 120.00,
  "transactionsLast24Hours": 18,
  "totalAmountLast24Hours": 4200.00,
  "dailyLimit": 3000.00,
  "failedPinAttemptsLastHour": 3,
  "isNewDevice": true,
  "locationChangedRapidly": true,
  "previousCountry": "US",
  "currentCountry": "RO"
}
```

### Tool: `assess_bank_transaction`
**Purpose:** Evaluate a bank transaction for suspicious/fraudulent activity.

**Input**
```json
{ "requestJson": "{...BankTransactionRequest JSON...}" }
```

`BankTransactionRequest` schema (fields):
```json
{
  "accountId": "acc-9001",
  "transactionId": "tx-9001",
  "amount": 5000.00,
  "currency": "USD",
  "transactionType": "debit|credit|transfer",
  "channel": "atm|pos|online|wire|mobile",
  "merchantCategory": "electronics",
  "ipAddress": "1.2.3.4",
  "country": "RO",
  "city": "Bucharest",
  "deviceId": "dev-1",
  "isNewDevice": true,
  "transactionTimeUtc": "2026-01-01T00:00:00Z",
  "transactionsLast24Hours": 18,
  "totalAmountLast24Hours": 4200.00,
  "averageTransactionAmount": 120.00,
  "accountAgeDays": 20,
  "isInternational": true,
  "beneficiaryIsNew": true,
  "failedPinAttemptsLastHour": 3,
  "cardPresent": false,
  // cardPresent: true/false/null (null = unknown; do not guess)
  "locationChangedRapidly": true,
  "previousCountry": "US",
  "isFirstTransactionOnDevice": true,
  "dailyLimit": 3000.00
}
```
**Required:** `accountId`; `amount > 0`.

**Output:** `FraudAssessment`.

### Tool: `get_recent_fraud_events`
**Purpose:** List recent banking assessments stored by MCP.

**Input**
```json
{ "suspiciousOnly": true, "take": 20 }
```

**Output:** same shape as OTT `get_recent_fraud_events` with `domain` = `banking`.

---

## Compatibility notes (for partners)

- Partners may rename internal systems/DBs/tech stack freely; **keep tool names + input/output contracts stable**.
- POC uses JSON-in-string for `requestJson` in `assess_*` tools for cross-stack simplicity; partners can also add typed overloads, but keep this contract for interoperability.
- All 3 POC MCPs are independent and use separate DBs: `fraudsentinel-ott.db`, `fraudsentinel-commerce.db`, `fraudsentinel-banking.db`.
- Extend with domain-specific fields as needed, but avoid breaking existing fields.


