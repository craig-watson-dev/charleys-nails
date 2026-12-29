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
        // IsPast, HasEnded, RatingValue and ReviewText are not on Appointment; AppointmentsService fills them
        // in after the projection.

        /// <summary>
        /// Maps an appointment entity to an appointment details view model.
        /// </summary>
        [MapperIgnoreTarget(nameof(AppointmentDetailsViewModel.AvailableStatuses))]
        [MapperIgnoreTarget(nameof(AppointmentDetailsViewModel.IsPast))]
        [MapperIgnoreTarget(nameof(AppointmentDetailsViewModel.HasEnded))]
        [MapperIgnoreTarget(nameof(AppointmentDetailsViewModel.RatingValue))]
        [MapperIgnoreTarget(nameof(AppointmentDetailsViewModel.ReviewText))]
        public static partial AppointmentDetailsViewModel ToDetailsViewModel(Appointment source);

        // Config host for ProjectToViewModels, for the same reason as above. IsPast is set by
        // AppointmentsService after the projection. Not called directly.

        /// <summary>
        /// Maps an appointment entity to an appointment view model.
        /// </summary>
        [MapperIgnoreTarget(nameof(AppointmentViewModel.IsPast))]
        public static partial AppointmentViewModel ToViewModel(Appointment source);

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
