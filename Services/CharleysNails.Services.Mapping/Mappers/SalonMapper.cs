namespace CharleysNails.Services.Mapping.Mappers
{
    using System.Linq;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.Salons;
    using Riok.Mapperly.Abstractions;

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class SalonMapper
    {
        [MapProperty("City", "CityName")]
        [MapPropertyFromSource(nameof(SalonViewModel.AppointmentsCount), Use = nameof(CountAppointments))]
        public static partial SalonViewModel ToViewModel(Salon source);

        [MapProperty("City", "CityName")]
        public static partial SalonWithServicesViewModel ToWithServicesViewModel(Salon source);

        public static partial SalonSimpleViewModel ToSimpleViewModel(Salon source);

        public static partial IQueryable<SalonViewModel> ProjectToViewModels(IQueryable<Salon> source);

        public static partial IQueryable<SalonWithServicesViewModel> ProjectToWithServicesViewModels(IQueryable<Salon> source);

        public static partial IQueryable<SalonSimpleViewModel> ProjectToSimpleViewModels(IQueryable<Salon> source);

        [MapProperty("Service.Name", "ServiceName")]
        [MapProperty("Service.Description", "ServiceDescription")]
        [MapProperty("Service.ImageUrl", "ImageUrl")]
        [MapProperty("Service.DurationMinutes", "DurationMinutes")]
        private static partial SalonServiceViewModel MapSalonService(SalonService source);

        private static int CountAppointments(Salon source) => source.Services.Sum(ss => ss.Appointments.Count);
    }
}
