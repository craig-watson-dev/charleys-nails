namespace BeautyBooking.Web.ViewModels.Common.Pagination
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// A generic list that holds a single page of items and exposes pagination metadata.
    /// </summary>
    /// <typeparam name="T">The item type in the list.</typeparam>
    public class PaginatedList<T> : List<T>
    {
        /// <summary>
        /// Initializes a new instance of <see cref="PaginatedList{T}"/> from a pre-fetched item list.
        /// </summary>
        /// <param name="items">The items for the current page.</param>
        /// <param name="count">The total number of items across all pages.</param>
        /// <param name="pageIndex">The one-based index of the current page.</param>
        /// <param name="pageSize">The maximum number of items per page.</param>
        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            this.PageIndex = pageIndex;
            this.TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            this.AddRange(items);
        }

        /// <summary>Gets the one-based index of the current page.</summary>
        public int PageIndex { get; private set; }

        /// <summary>Gets the total number of pages.</summary>
        public int TotalPages { get; private set; }

        /// <summary>Gets a value indicating whether there is a page before the current one.</summary>
        public bool HasPreviousPage => this.PageIndex > 1;

        /// <summary>Gets a value indicating whether there is a page after the current one.</summary>
        public bool HasNextPage => this.PageIndex < this.TotalPages;

        /// <summary>
        /// Asynchronously creates a <see cref="PaginatedList{T}"/> by executing count and page queries against the data source.
        /// </summary>
        /// <param name="source">The queryable data source.</param>
        /// <param name="pageIndex">The one-based index of the page to retrieve.</param>
        /// <param name="pageSize">The maximum number of items per page.</param>
        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
    }
}
