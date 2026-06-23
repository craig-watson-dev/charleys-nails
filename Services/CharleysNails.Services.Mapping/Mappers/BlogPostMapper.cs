// Services/CharleysNails.Services.Mapping/Mappers/BlogPostMapper.cs
namespace CharleysNails.Services.Mapping.Mappers
{
    using System.Linq;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.BlogPosts;
    using Riok.Mapperly.Abstractions;

    /// <summary>
    /// Maps blog post domain models to blog post view models.
    /// </summary>
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class BlogPostMapper
    {
        /// <summary>
        /// Projects blog post entities to blog post view models.
        /// </summary>
        public static partial IQueryable<BlogPostViewModel> ProjectToViewModels(
            IQueryable<BlogPost> source);
    }
}
