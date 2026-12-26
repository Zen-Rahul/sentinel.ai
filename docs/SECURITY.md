# 🔐 Security & Configuration

## Do not commit secrets

- Never commit real API keys, DB credentials, tokens, or customer data.
- Use `dotnet user-secrets` or environment variables.

## POC auth (current)

| Component | Config key | Header |
|---|---|---|
| API | `FraudSentinel:ApiKey` | `X-API-Key` |
| MCP servers | `McpSecurity:ApiKey` | `X-API-Key` |

> Dev defaults (`dev-local-key`, `dev-mcp-key`) are for local POC only.

## Recommended production controls

- [ ] Replace API keys with OIDC / mTLS / workload identity
- [ ] Per-partner credentials, scopes, rotation, revocation
- [ ] Rate limiting + request size limits + WAF
- [ ] Audit logs for every decision (who/what/why/correlation ID)
- [ ] OpenTelemetry traces/metrics/logs
- [ ] PII minimization, masking, encryption at rest/in transit
- [ ] Rule change governance (versioning + tests + approvals)
