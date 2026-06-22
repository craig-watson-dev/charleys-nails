// Services/CharleysNails.Services.Mapping/Mappers/AppointmentMapper.cs
namespace CharleysNails.Services.Mapping.Mappers
{
    using System.Linq;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.Appointments;
    using Riok.Mapperly.Abstractions;

    /// <summary>
    /// Maps appointment domain models to appointment view models.
    /// </summary>
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class AppointmentMapper
    {
        /// <summary>
        /// Maps an appointment entity to an appointment view model.
        /// </summary>
        [MapProperty("AppointmentStatus.Name", "AppointmentStatusName")]
        [MapProperty("Service.DurationMinutes", "ServiceDurationMinutes")]
        [MapProperty("Service.Id", "ServiceId")]
        [MapProperty("Service.Name", "ServiceName")]
        [MapProperty("User.Email", "UserEmail")]
        [MapProperty("User.FirstName", "UserFirstName")]
        public static partial AppointmentViewModel ToViewModel(Appointment source);

        /// <summary>
        /// Maps an appointment entity to an appointment rating view model.
        /// </summary>
        [MapperIgnoreTarget(nameof(AppointmentRatingViewModel.RateValue))]
        public static partial AppointmentRatingViewModel ToRatingViewModel(Appointment source);

        /// <summary>
        /// Projects appointment entities to appointment view models.
        /// </summary>
        public static partial IQueryable<AppointmentViewModel> ProjectToViewModels(IQueryable<Appointment> source);

        /// <summary>
        /// Projects appointment entities to appointment rating view models.
        /// </summary>
        public static partial IQueryable<AppointmentRatingViewModel> ProjectToRatingViewModels(IQueryable<Appointment> source);
    }
}
