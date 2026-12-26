# FraudSentinel.AI.MCP.Commerce

POC MCP server for the Commerce domain.

## Add a real database (SQL Server example)

This MCP currently uses EF Core InMemory. To add a real DB:

1. Add packages:
   ``powershell
   dotnet add .\FraudSentinel.AI.MCP.Commerce\FraudSentinel.AI.MCP.Commerce.csproj package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16
   dotnet add .\FraudSentinel.AI.MCP.Commerce\FraudSentinel.AI.MCP.Commerce.csproj package Microsoft.EntityFrameworkCore.Design --version 10.0.16
   ``

2. Add connection string (appsettings/user-secrets):
   ``json
   "ConnectionStrings": { "FraudDb": "Server=.;Database=FraudSentinelCommerceDb;Trusted_Connection=True;TrustServerCertificate=True;" }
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
   dotnet ef migrations add InitialCreate --project .\FraudSentinel.AI.MCP.Commerce\FraudSentinel.AI.MCP.Commerce.csproj --startup-project .\FraudSentinel.AI.MCP.Commerce\FraudSentinel.AI.MCP.Commerce.csproj
   dotnet ef database update --project .\FraudSentinel.AI.MCP.Commerce\FraudSentinel.AI.MCP.Commerce.csproj --startup-project .\FraudSentinel.AI.MCP.Commerce\FraudSentinel.AI.MCP.Commerce.csproj
   ``

5. (Optional) Seed initial domain data after DB creation/migration.

Use a separate DB per MCP ($(System.Collections.Hashtable.Db)).
