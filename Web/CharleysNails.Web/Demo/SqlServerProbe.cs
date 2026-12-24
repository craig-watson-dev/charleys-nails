// Web/CharleysNails.Web/Demo/SqlServerProbe.cs

namespace CharleysNails.Web.Demo
{
    using System;
    using System.Threading.Tasks;

    using CharleysNails.Data;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Checks the application's SQL Server database with a single login.
    /// </summary>
    public sealed class SqlServerProbe : IDatabaseProbe
    {
        private const int ConnectionTimeoutError = -2;
        private const int CannotOpenDatabaseError = 4060;

        private readonly IServiceScopeFactory scopeFactory;
        private readonly ILogger<SqlServerProbe> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlServerProbe"/> class.
        /// </summary>
        /// <param name="scopeFactory">Used to get the database context's connection string.</param>
        /// <param name="logger">The logger.</param>
        public SqlServerProbe(IServiceScopeFactory scopeFactory, ILogger<SqlServerProbe> logger)
        {
            this.scopeFactory = scopeFactory;
            this.logger = logger;
        }

        /// <inheritdoc/>
        public async Task<bool> IsAwakeAsync()
        {
            using var scope = this.scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // The tests use the in-memory provider.
            if (!dbContext.Database.IsSqlServer())
            {
                return true;
            }

            try
            {
                // A real login each time, not a pooled connection, and no silent retries.
                var settings = new SqlConnectionStringBuilder(dbContext.Database.GetConnectionString())
                {
                    ConnectRetryCount = 0,
                    Pooling = false,
                };
                await using var connection = new SqlConnection(settings.ConnectionString);
                await connection.OpenAsync();
                return true;
            }
            catch (Exception exception) when (new TransientErrors(dbContext).Include(exception))
            {
                this.logger.LogInformation("The database is not available yet: {Reason}", exception.Message);
                return false;
            }
            catch (Exception exception)
            {
                this.logger.LogWarning(exception, "The database check failed, and not because it is paused.");
                return true;
            }
        }

        // The errors EF Core retries, which include Azure SQL's "not currently available" (40613),
        // and a timeout. Not a missing database, which EF Core also retries: the server is awake,
        // and startup must go on to create it.
        private sealed class TransientErrors : SqlServerRetryingExecutionStrategy
        {
            public TransientErrors(DbContext dbContext)
                : base(dbContext)
            {
            }

            public bool Include(Exception exception)
                => exception is SqlException { Number: var number }
                    ? number != CannotOpenDatabaseError && (number == ConnectionTimeoutError || this.ShouldRetryOn(exception))
                    : this.ShouldRetryOn(exception);
        }
    }
}
