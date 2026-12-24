// Web/CharleysNails.Web/Demo/IDatabaseProbe.cs

namespace CharleysNails.Web.Demo
{
    using System.Threading.Tasks;

    /// <summary>
    /// Checks whether the database is awake.
    /// </summary>
    public interface IDatabaseProbe
    {
        /// <summary>
        /// Tries to connect once. The attempt also makes a paused Azure SQL database resume.
        /// </summary>
        /// <returns>
        /// <c>false</c> if the database is paused or resuming. Any other failure returns
        /// <c>true</c>: waiting will not fix it, so the app should go on and report it.
        /// </returns>
        Task<bool> IsAwakeAsync();
    }
}
