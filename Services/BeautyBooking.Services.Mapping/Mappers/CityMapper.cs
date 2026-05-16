namespace BeautyBooking.Services.Mapping.Mappers
{
    using System.Linq;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Web.ViewModels.Cities;
    using BeautyBooking.Web.ViewModels.Common.SelectLists;
    using Riok.Mapperly.Abstractions;

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class CityMapper
    {
        [MapProperty("Salons.Count", "SalonsCount")]
        public static partial CityViewModel ToViewModel(City source);

        public static partial CitySelectListViewModel ToSelectViewModel(City source);

        public static partial IQueryable<CityViewModel> ProjectToViewModels(IQueryable<City> source);

        public static partial IQueryable<CitySelectListViewModel> ProjectToSelectViewModels(IQueryable<City> source);
    }
}