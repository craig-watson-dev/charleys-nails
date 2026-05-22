namespace BeautyBooking.Services.Mapping.Mappers
{
    using System.Linq;

    using BeautyBooking.Data.Models;
    using BeautyBooking.Web.ViewModels.Appointments;
    using Riok.Mapperly.Abstractions;

    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class AppointmentMapper
    {
        [MapProperty("User.Email", "UserEmail")]
        [MapProperty("User.FirstName", "UserFirstName")]
        [MapProperty("Salon.Name", "SalonName")]
        [MapProperty("Salon.City.Name", "SalonCityName")]
        [MapProperty("Salon.Address", "SalonAddress")]
        [MapProperty("Service.Name", "ServiceName")]
        [MapProperty("Service.DurationMinutes", "ServiceDurationMinutes")]
        public static partial AppointmentViewModel ToViewModel(Appointment source);

        [MapProperty("Salon.Name", "SalonName")]
        [MapProperty("Salon.Category.Name", "SalonCategoryName")]
        [MapProperty("Salon.City.Name", "SalonCityName")]
        [MapProperty("Salon.Address", "SalonAddress")]
        [MapProperty("Salon.ImageUrl", "SalonImageUrl")]
        [MapperIgnoreTarget(nameof(AppointmentRatingViewModel.RateValue))]
        public static partial AppointmentRatingViewModel ToRatingViewModel(Appointment source);

        public static partial IQueryable<AppointmentViewModel> ProjectToViewModels(IQueryable<Appointment> source);

        public static partial IQueryable<AppointmentRatingViewModel> ProjectToRatingViewModels(IQueryable<Appointment> source);
    }
}
