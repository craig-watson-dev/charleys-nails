// Tests/CharleysNails.Web.Tests/Configuration/DatabaseRetryTests.cs

namespace CharleysNails.Web.Tests.Configuration
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    using CharleysNails.Data;
    using CharleysNails.Data.Configurations;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Storage;
    using Microsoft.Extensions.DependencyInjection;
    using Xunit;

    /// <summary>
    /// The free Azure SQL tier pauses when idle and refuses connections for about a minute while
    /// it resumes. The app must keep trying for longer than that, including at startup.
    /// </summary>
    public class DatabaseRetryTests
    {
        private const int DatabaseNotCurrentlyAvailable = 40613;
        private static readonly TimeSpan ResumeTime = TimeSpan.FromSeconds(60);

        [Fact]
        public void RetriesShouldOutlastADatabaseResuming()
        {
            using var provider = new ServiceCollection()
                .AddApplicationDbContext("Server=unused-by-tests")
                .BuildServiceProvider();
            using var scope = provider.CreateScope();
            var strategy = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.CreateExecutionStrategy();
            Assert.IsType<SqlServerRetryingExecutionStrategy>(strategy);

            var total = TotalDelay((ExecutionStrategy)strategy, CreateSqlException(DatabaseNotCurrentlyAvailable));

            // A margin, because a resume can take a little longer than usual.
            Assert.True(total >= ResumeTime * 1.25, $"Gives up after waiting {total.TotalSeconds:0} seconds");
        }

        // Asks the strategy for each wait in turn, without waiting. Both members are protected.
        private static TimeSpan TotalDelay(ExecutionStrategy strategy, Exception exception)
        {
            const BindingFlags Protected = BindingFlags.Instance | BindingFlags.NonPublic;
            var shouldRetry = strategy.GetType().GetMethod("ShouldRetryOn", Protected)!;
            var getNextDelay = strategy.GetType().GetMethod("GetNextDelay", Protected)!;
            var encountered = (List<Exception>)typeof(ExecutionStrategy).GetProperty("ExceptionsEncountered", Protected)!.GetValue(strategy)!;

            Assert.True((bool)shouldRetry.Invoke(strategy, [exception])!, "The error is not retried");

            var total = TimeSpan.Zero;
            while (true)
            {
                encountered.Add(exception);
                if (getNextDelay.Invoke(strategy, [exception]) is not TimeSpan delay)
                {
                    return total;
                }

                total += delay;
            }
        }

        // SqlException has no public constructor.
        private static SqlException CreateSqlException(int number)
        {
            const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

            var errorConstructor = typeof(SqlError).GetConstructors(Any)
                .First(x => x.GetParameters() is [{ ParameterType: var first }, ..] && first == typeof(int));
            var error = errorConstructor.Invoke(errorConstructor.GetParameters()
                .Select((x, i) => i == 0 ? number : DefaultFor(x.ParameterType)).ToArray());

            var errors = (SqlErrorCollection)Activator.CreateInstance(typeof(SqlErrorCollection), nonPublic: true)!;
            typeof(SqlErrorCollection).GetMethod("Add", Any)!.Invoke(errors, [error]);

            var create = typeof(SqlException).GetMethods(Any)
                .First(x => x.Name == "CreateException" && x.GetParameters() is [_, { ParameterType: var second }] && second == typeof(string));
            return (SqlException)create.Invoke(null, [errors, "1.0"])!;
        }

        private static object? DefaultFor(Type type)
            => type == typeof(string) ? "test" : type.IsValueType ? Activator.CreateInstance(type) : null;
    }
}
