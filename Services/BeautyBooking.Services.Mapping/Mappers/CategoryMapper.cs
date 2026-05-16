namespace BeautyBooking.Services.Mapping.Mappers
{
    using System.Linq;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Web.ViewModels.Categories;
    using BeautyBooking.Web.ViewModels.Common.SelectLists;
    using BeautyBooking.Web.ViewModels.Home;
    using Riok.Mapperly.Abstractions;

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class CategoryMapper
    {
        [MapProperty("Salons.Count", "SalonsCount")]
        [MapProperty("Services.Count", "ServicesCount")]
        public static partial CategoryViewModel ToViewModel(Category source);

        [MapProperty("Salons.Count", "SalonsCount")]
        public static partial CategorySimpleViewModel ToSimpleViewModel(Category source);

        public static partial IndexCategoryViewModel ToIndexViewModel(Category source);

        public static partial CategorySelectListViewModel ToSelectViewModel(Category source);

        public static partial IQueryable<CategoryViewModel> ProjectToViewModels(IQueryable<Category> source);

        public static partial IQueryable<CategorySimpleViewModel> ProjectToSimpleViewModels(IQueryable<Category> source);

        public static partial IQueryable<IndexCategoryViewModel> ProjectToIndexViewModels(IQueryable<Category> source);

        public static partial IQueryable<CategorySelectListViewModel> ProjectToSelectViewModels(IQueryable<Category> source);
    }
}