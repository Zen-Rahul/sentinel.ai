# FraudSentinel.AI.MCP.Commerce

<p>
  <img alt=".NET" src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="MCP" src="https://img.shields.io/badge/MCP-Server-0F766E?style=for-the-badge&logo=protocolsdotio&logoColor=white" />
  <img alt="SQLite" src="https://img.shields.io/badge/SQLite-Seeded_DB-003B57?style=for-the-badge&logo=sqlite&logoColor=white" />
</p>

**Partner-facing POC MCP server** for the **E-commerce / Quick Commerce** domain.

> Partners can implement this MCP in **any tech stack**. The only thing that must remain compatible is the **tool specification**: see [../docs/MCP_TOOL_SPEC.md](../docs/MCP_TOOL_SPEC.md).

## Quick info

| Item | Value |
|---|---|
| MCP endpoint | https://localhost:7192/mcp |
| Health | https://localhost:7192/health |
| SQLite DB | $(System.Collections.Hashtable.Db) |
| Seed data | ord-2001/u-2001 (suspicious), ord-2002/u-2002 (normal) |
| Auth header | X-API-Key (McpSecurity:ApiKey) |

## Tools

`get_order_context`, `get_customer_order_history_snapshot`, `assess_order_activity`, `get_recent_fraud_events`

## Run

``powershell
dotnet run --project .\FraudSentinel.AI.MCP.Commerce\FraudSentinel.AI.MCP.Commerce.csproj
``

## DB notes

- Uses a **separate SQLite DB**: $(System.Collections.Hashtable.Db)
- Seeded on startup via EF Core HasData + EnsureCreatedAsync()
- To switch to SQL Server / another provider, see the root [README.md](../README.md#-poc-databases-separate-per-mcp) and [docs/ARCHITECTURE.md](../docs/ARCHITECTURE.md).
