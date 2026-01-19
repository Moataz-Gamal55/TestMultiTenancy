namespace DynamicConnectionString.Data;

public class ConnectionStringResolver (
    IConfiguration configuration, 
    IHttpContextAccessor httpContextAccessor
) : IConnectionStringResolver 
{
    public string Resolve(string? connectionString = null)
    {
        
        return GetConnectionString(connectionString) ?? throw new InvalidOperationException("No connection string found");
    }
    
    private string? GetConnectionString(string? connectionName)
    {
        if (!string.IsNullOrEmpty(connectionName))
        {
            var connectionString = configuration.GetConnectionString(connectionName);
            if (!string.IsNullOrEmpty(connectionString)) return connectionString;
        }

        var tenantId = GetCurrentTenantIdOrNull();
        // cache the resutls
        if (!string.IsNullOrEmpty(tenantId))
        {
           var tenantConnectionString = configuration.GetConnectionString($"Tenant_{tenantId}"); 
           if (!string.IsNullOrEmpty(tenantConnectionString)) return tenantConnectionString;
        }

        return configuration.GetConnectionString("DefaultConnection");
    }
    
    private string? GetCurrentTenantIdOrNull()
    {
        var context = httpContextAccessor.HttpContext;
        
        if (context == null) return null;

        if (!context.Request.Query.ContainsKey("tenant")) return null;
            
        return context.Request.Query["tenant"];
    }
}