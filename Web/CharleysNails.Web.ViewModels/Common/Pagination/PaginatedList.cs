// Web/CharleysNails.Web.ViewModels/Common/Pagination/PaginatedList.cs
namespace CharleysNails.Web.ViewModels.Common.Pagination
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Represents a single page of items with pagination metadata.
    /// </summary>
    /// <typeparam name="T">
    /// The item type contained within the paginated list.
    /// </typeparam>
    public class PaginatedList<T> : List<T>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PaginatedList{T}"/> class.
        /// </summary>
        /// <param name="items">
        /// The items for the current page.
        /// </param>
        /// <param name="count">
        /// The total number of items across all pages.
        /// </param>
        /// <param name="pageIndex">
        /// The one-based index of the current page.
        /// </param>
        /// <param name="pageSize">
        /// The maximum number of items displayed per page.
        /// </param>
        public PaginatedList(
            List<T> items,
            int count,
            int pageIndex,
            int pageSize)
        {
            this.PageIndex = pageIndex;

            this.TotalPages =
                (int)Math.Ceiling(count / (double)pageSize);

            this.AddRange(items);
        }

        /// <summary>
        /// Gets a value indicating whether a next page exists.
        /// </summary>
        public bool HasNextPage => this.PageIndex < this.TotalPages;

        /// <summary>
        /// Gets a value indicating whether a previous page exists.
        /// </summary>
        public bool HasPreviousPage => this.PageIndex > 1;

        /// <summary>
        /// Gets the one-based index of the current page.
        /// </summary>
        public int PageIndex { get; }

        /// <summary>
        /// Gets the total number of pages.
        /// </summary>
        public int TotalPages { get; }

        /// <summary>
        /// Creates a paginated list from the provided query source.
        /// </summary>
        /// <param name="source">
        /// The queryable data source.
        /// </param>
        /// <param name="pageIndex">
        /// The one-based index of the page to retrieve.
        /// </param>
        /// <param name="pageSize">
        /// The maximum number of items displayed per page.
        /// </param>
        /// <returns>
        /// A task that represents the asynchronous operation.
        /// The task result contains the populated paginated list.
        /// </returns>
        public static async Task<PaginatedList<T>> CreateAsync(
            IQueryable<T> source,
            int pageIndex,
            int pageSize)
        {
            var count = await source.CountAsync();

            var items = await source
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<T>(
                items,
                count,
                pageIndex,
                pageSize);
        }
    }
}
