// Web/CharleysNails.Web.ViewModels/Common/Pagination/PageSizesConstants.cs
namespace CharleysNails.Web.ViewModels.Common.Pagination
{
    /// <summary>
    /// Defines the number of items displayed per page
    /// for paginated application views.
    /// </summary>
    public static class PageSizesConstants
    {
        /// <summary>
        /// Gets the number of blog posts displayed per page.
        /// </summary>
        public const int BlogPosts = 1;

        /// <summary>
        /// Gets the number of salons displayed per page.
        /// </summary>
        public const int Salons = 8;

        /// <summary>
        /// Gets the number of roles displayed per page.
        /// </summary>
        public const int Roles = 5;

        /// <summary>
        /// Gets the number of users displayed per page on role administration views.
        /// </summary>
        public const int UserRoles = 5;
    }
}
