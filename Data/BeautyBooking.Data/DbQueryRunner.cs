namespace BeautyBooking.Data
{
    using System;
    using System.Threading.Tasks;

    using BeautyBooking.Data.Common;

    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Executes raw SQL queries against the application database.
    /// Implements <see cref="IDbQueryRunner"/> and disposes the underlying context when done.
    /// </summary>
    public class DbQueryRunner : IDbQueryRunner
    {
        /// <summary>
        /// Initializes a new instance of <see cref="DbQueryRunner"/>.
        /// </summary>
        /// <param name="context">The database context to execute queries against.</param>
        public DbQueryRunner(ApplicationDbContext context)
        {
            this.Context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>Gets or sets the underlying database context.</summary>
        public ApplicationDbContext Context { get; set; }

        /// <inheritdoc/>
        public Task RunQueryAsync(string query, params object[] parameters)
        {
            return this.Context.Database.ExecuteSqlRawAsync(query, parameters);
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Releases the managed context when <paramref name="disposing"/> is <c>true</c>.
        /// </summary>
        /// <param name="disposing">Whether managed resources should be released.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.Context?.Dispose();
            }
        }
    }
}
