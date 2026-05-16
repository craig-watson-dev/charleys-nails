namespace BeautyBooking.Services.Mapping.Mappers
{
    using System.Linq;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Web.ViewModels.Services;
    using Riok.Mapperly.Abstractions;

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class ServiceMapper
    {
        [MapProperty("Category.Name", "CategoryName")]
        [MapProperty("Salons.Count", "SalonsCount")]
        [MapProperty("Appointments.Count", "AppointmentsCount")]
        public static partial ServiceViewModel ToViewModel(Service source);

        public static partial IQueryable<ServiceViewModel> ProjectToViewModels(IQueryable<Service> source);
    }
}