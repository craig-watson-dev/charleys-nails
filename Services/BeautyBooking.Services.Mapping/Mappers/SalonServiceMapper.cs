namespace BeautyBooking.Services.Mapping.Mappers
{
    using System.Linq;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Web.ViewModels.SalonServices;
    using Riok.Mapperly.Abstractions;

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class SalonServiceMapper
    {
        public static partial SalonServiceSimpleViewModel ToSimpleViewModel(SalonService source);

        [MapProperty("Salon.Name", "SalonName")]
        [MapProperty("Salon.City.Name", "SalonCityName")]
        [MapProperty("Salon.Address", "SalonAddress")]
        [MapProperty("Service.Name", "ServiceName")]
        public static partial SalonServiceDetailsViewModel ToDetailsViewModel(SalonService source);

        public static partial IQueryable<SalonServiceSimpleViewModel> ProjectToSimpleViewModels(IQueryable<SalonService> source);

        public static partial IQueryable<SalonServiceDetailsViewModel> ProjectToDetailsViewModels(IQueryable<SalonService> source);
    }
}