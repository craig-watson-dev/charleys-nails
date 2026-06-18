namespace CharleysNails.Services.Mapping.Mappers
{
    using System.Linq;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.BlogPosts;
    using Riok.Mapperly.Abstractions;

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class BlogPostMapper
    {
        public static partial BlogPostViewModel ToViewModel(BlogPost source);

        public static partial IQueryable<BlogPostViewModel> ProjectToViewModels(IQueryable<BlogPost> source);
    }
}
