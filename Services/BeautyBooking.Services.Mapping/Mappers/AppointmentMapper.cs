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
        [MapProperty("SalonService.SalonId", "SalonId")]
        [MapProperty("SalonService.Salon.Name", "SalonName")]
        [MapProperty("SalonService.Salon.City", "SalonCityName")]
        [MapProperty("SalonService.Salon.Address", "SalonAddress")]
        [MapProperty("SalonService.ServiceId", "ServiceId")]
        [MapProperty("SalonService.Service.Name", "ServiceName")]
        [MapProperty("SalonService.Service.DurationMinutes", "ServiceDurationMinutes")]
        public static partial AppointmentViewModel ToViewModel(Appointment source);

        [MapProperty("SalonService.Salon.Name", "SalonName")]
        [MapProperty("SalonService.Salon.City", "SalonCityName")]
        [MapProperty("SalonService.Salon.Address", "SalonAddress")]
        [MapProperty("SalonService.Salon.ImageUrl", "SalonImageUrl")]
        [MapperIgnoreTarget(nameof(AppointmentRatingViewModel.RateValue))]
        public static partial AppointmentRatingViewModel ToRatingViewModel(Appointment source);

        public static partial IQueryable<AppointmentViewModel> ProjectToViewModels(IQueryable<Appointment> source);

        public static partial IQueryable<AppointmentRatingViewModel> ProjectToRatingViewModels(IQueryable<Appointment> source);
    }
}
