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
        // Retained as the Mapperly config host for the Appointment -> AppointmentRatingViewModel projection:
        // [MapperIgnoreTarget] config cannot live on a queryable ProjectTo* method (RMG065), so this
        // object-mapping method must exist to ignore the unmapped RateValue target used by
        // ProjectToRatingViewModels. Not called directly.

        /// <summary>
        /// Maps an appointment entity to an appointment rating view model.
        /// </summary>
        [MapperIgnoreTarget(nameof(AppointmentRatingViewModel.RateValue))]
        public static partial AppointmentRatingViewModel ToRatingViewModel(Appointment source);

        // Retained as the Mapperly config host for the Appointment -> AppointmentDetailsViewModel projection:
        // [MapperIgnoreTarget] config cannot live on a queryable ProjectTo* method (RMG065), so this
        // object-mapping method must exist to ignore the computed AvailableStatuses target used by
        // ProjectToDetailsViewModels. Not called directly.
        // RatingValue and ReviewText are not on Appointment; AppointmentsService fills them from
        // the appointment's rating after the projection.

        /// <summary>
        /// Maps an appointment entity to an appointment details view model.
        /// </summary>
        [MapperIgnoreTarget(nameof(AppointmentDetailsViewModel.AvailableStatuses))]
        [MapperIgnoreTarget(nameof(AppointmentDetailsViewModel.RatingValue))]
        [MapperIgnoreTarget(nameof(AppointmentDetailsViewModel.ReviewText))]
        public static partial AppointmentDetailsViewModel ToDetailsViewModel(Appointment source);

        /// <summary>
        /// Projects appointment entities to appointment view models.
        /// </summary>
        public static partial IQueryable<AppointmentViewModel> ProjectToViewModels(IQueryable<Appointment> source);

        /// <summary>
        /// Projects appointment entities to appointment rating view models.
        /// </summary>
        public static partial IQueryable<AppointmentRatingViewModel> ProjectToRatingViewModels(IQueryable<Appointment> source);

        /// <summary>
        /// Projects appointment entities to appointment details view models.
        /// </summary>
        public static partial IQueryable<AppointmentDetailsViewModel> ProjectToDetailsViewModels(IQueryable<Appointment> source);
    }
}
