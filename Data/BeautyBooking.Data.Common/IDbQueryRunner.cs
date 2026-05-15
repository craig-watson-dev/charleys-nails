namespace BeautyBooking.Data.Common
{
    using System;
    using System.Threading.Tasks;

    /// <summary>
    /// Provides a method for executing raw SQL queries against the database.
    /// </summary>
    public interface IDbQueryRunner : IDisposable
    {
        /// <summary>
        /// Executes a raw SQL query with the given parameters.
        /// </summary>
        /// <param name="query">The SQL query string.</param>
        /// <param name="parameters">Parameters to pass to the query.</param>
        Task RunQueryAsync(string query, params object[] parameters);
    }
}
