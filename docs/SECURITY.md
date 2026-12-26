# Security & Configuration

## Do not commit secrets
- Do not commit real API keys, connection strings, tokens, or credentials.
- Use `dotnet user-secrets` or environment variables.

## API keys (POC)
- API: `FraudSentinel:ApiKey` (`X-API-Key` header)
- MCPs: `McpSecurity:ApiKey` (`X-API-Key` header)

Development defaults exist for local POC only. Override for any shared environment.

## Production hardening checklist
- Replace API keys with OIDC/mTLS/service-to-service identity.
- Add rate limiting, request size limits, and WAF/reverse-proxy controls.
- Add structured audit logs (decision + reason codes + actor/correlation ID).
- Add OpenTelemetry traces/metrics/logs.
- Encrypt sensitive data at rest/in transit; minimize PII.
- Version and test rule changes before rollout.
