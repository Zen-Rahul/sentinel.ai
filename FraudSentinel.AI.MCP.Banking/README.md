# FraudSentinel.AI.MCP.Banking

<p>
  <img alt=".NET" src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="MCP" src="https://img.shields.io/badge/MCP-Server-0F766E?style=for-the-badge&logo=protocolsdotio&logoColor=white" />
  <img alt="SQLite" src="https://img.shields.io/badge/SQLite-Seeded_DB-003B57?style=for-the-badge&logo=sqlite&logoColor=white" />
</p>

**Partner-facing POC MCP server** for the **Banking / Fintech** domain.

> Partners can implement this MCP in **any tech stack**. The only thing that must remain compatible is the **tool specification**: see [../docs/MCP_TOOL_SPEC.md](../docs/MCP_TOOL_SPEC.md).

## Quick info

| Item | Value |
|---|---|
| MCP endpoint | https://localhost:7193/mcp |
| Health | https://localhost:7193/health |
| SQLite DB | $(System.Collections.Hashtable.Db) |
| Seed data | tx-9001/acc-9001 (suspicious), tx-9002/acc-9002 (normal) |
| Auth header | X-API-Key (McpSecurity:ApiKey) |

## Tools

`get_transaction_context`, `get_account_risk_snapshot`, `assess_bank_transaction`, `get_recent_fraud_events`

## Run

``powershell
dotnet run --project .\FraudSentinel.AI.MCP.Banking\FraudSentinel.AI.MCP.Banking.csproj
``

## DB notes

- Uses a **separate SQLite DB**: $(System.Collections.Hashtable.Db)
- Seeded on startup via EF Core HasData + EnsureCreatedAsync()
- To switch to SQL Server / another provider, see the root [README.md](../README.md#-poc-databases-separate-per-mcp) and [docs/ARCHITECTURE.md](../docs/ARCHITECTURE.md).
