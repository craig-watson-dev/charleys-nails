// Services/CharleysNails.Services.Mapping/Mappers/BlogPostMapper.cs
namespace CharleysNails.Services.Mapping.Mappers
{
    using System.Linq;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.BlogPosts;

    /// <summary>
    /// Maps blog post domain models to blog post view models.
    /// </summary>
    public static class BlogPostMapper
    {
        /// <summary>
        /// Projects blog post entities to blog post view models.
        /// </summary>
        /// <remarks>
        /// Written by hand so the public author name is chosen explicitly. A generated mapping
        /// turns the author into text with ToString(), which is the account's email address.
        /// </remarks>
        public static IQueryable<BlogPostViewModel> ProjectToViewModels(IQueryable<BlogPost> source)
            => source.Select(x => new BlogPostViewModel
            {
                Author = x.Author.IsDeleted || x.Author.FirstName == string.Empty
                    ? GlobalConstants.SystemName
                    : x.Author.FirstName,
                Content = x.Content,
                Id = x.Id,
                ImageUrl = x.ImageUrl,
                PublishedOn = x.PublishedOn,
                Title = x.Title,
            });
    }
}
