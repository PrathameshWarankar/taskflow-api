using Azure.Core;
using Azure.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskFlow.Infrastructure.Data;

public class TaskFlowDbContextFactory : IDesignTimeDbContextFactory<TaskFlowDbContext>
{
    public TaskFlowDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TaskFlowDbContext>();

        var connectionString = "Server=tcp:taskflow-backend.database.windows.net,1433;Initial Catalog=taskflow-db;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

        // Acquire token (DefaultAzureCredential)
        var credential = new DefaultAzureCredential();
        var tokenRequestContext = new TokenRequestContext(new[] { "https://database.windows.net/.default" });
        var token = credential.GetToken(tokenRequestContext, CancellationToken.None);

        var conn = new SqlConnection(connectionString)
        {
            AccessToken = token.Token
        };

        optionsBuilder.UseSqlServer(conn, sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure();
        });

        return new TaskFlowDbContext(optionsBuilder.Options);
    }
}
