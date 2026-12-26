# FraudSentinel.AI.MCP.Banking

POC MCP server for the Banking domain.

## Add a real database (SQL Server example)

This MCP currently uses EF Core InMemory. To add a real DB:

1. Add packages:
   ``powershell
   dotnet add .\FraudSentinel.AI.MCP.Banking\FraudSentinel.AI.MCP.Banking.csproj package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16
   dotnet add .\FraudSentinel.AI.MCP.Banking\FraudSentinel.AI.MCP.Banking.csproj package Microsoft.EntityFrameworkCore.Design --version 10.0.16
   ``

2. Add connection string (appsettings/user-secrets):
   ``json
   "ConnectionStrings": { "FraudDb": "Server=.;Database=FraudSentinelBankingDb;Trusted_Connection=True;TrustServerCertificate=True;" }
   ``

3. Update Program.cs DB registration:
   ``csharp
   builder.Services.AddDbContextFactory<FraudDbContext>(options =>
   {
       var cs = builder.Configuration.GetConnectionString("FraudDb");
       options.UseSqlServer(cs);
   });
   ``

4. Create/apply migration:
   ``powershell
   dotnet ef migrations add InitialCreate --project .\FraudSentinel.AI.MCP.Banking\FraudSentinel.AI.MCP.Banking.csproj --startup-project .\FraudSentinel.AI.MCP.Banking\FraudSentinel.AI.MCP.Banking.csproj
   dotnet ef database update --project .\FraudSentinel.AI.MCP.Banking\FraudSentinel.AI.MCP.Banking.csproj --startup-project .\FraudSentinel.AI.MCP.Banking\FraudSentinel.AI.MCP.Banking.csproj
   ``

5. (Optional) Seed initial domain data after DB creation/migration.

Use a separate DB per MCP ($(System.Collections.Hashtable.Db)).
