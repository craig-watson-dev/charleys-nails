// Data/CharleysNails.Data/Configurations/DatabaseServiceCollectionExtensions.cs
namespace CharleysNails.Data.Configurations
{
    using System;

    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Registers the application's database context.
    /// </summary>
    public static class DatabaseServiceCollectionExtensions
    {
        /// <summary>
        /// The number of times a failed database operation is retried.
        /// </summary>
        public const int MaxRetryCount = 9;

        /// <summary>
        /// The longest wait between two tries.
        /// </summary>
        public static readonly TimeSpan MaxRetryDelay = TimeSpan.FromSeconds(15);

        /// <summary>
        /// Adds <see cref="ApplicationDbContext"/> for SQL Server, retrying transient failures.
        /// </summary>
        /// <remarks>
        /// The free Azure SQL tier pauses an idle database and takes about a minute to resume it,
        /// refusing connections meanwhile. EF Core waits 0, 1, 3 and 7 seconds and then the
        /// longest wait each time, so these settings keep trying for at least 86 seconds. The
        /// defaults give up after about 56. Queries, saves and startup migrations all use them.
        /// </remarks>
        /// <param name="services">The service collection.</param>
        /// <param name="connectionString">The SQL Server connection string.</param>
        /// <returns>The same service collection.</returns>
        public static IServiceCollection AddApplicationDbContext(this IServiceCollection services, string? connectionString)
            => services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(
                connectionString,
                sql => sql.EnableRetryOnFailure(MaxRetryCount, MaxRetryDelay, errorNumbersToAdd: null)));
    }
}
