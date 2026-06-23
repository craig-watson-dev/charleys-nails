// Services/CharleysNails.Services.Mapping/Mappers/AppointmentStatusMapper.cs
namespace CharleysNails.Services.Mapping.Mappers
{
    using System.Linq;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.Appointments;
    using Riok.Mapperly.Abstractions;

    /// <summary>
    /// Maps appointment status domain models to appointment status view models.
    /// </summary>
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class AppointmentStatusMapper
    {
        /// <summary>
        /// Projects appointment status entities to appointment status view models.
        /// </summary>
        public static partial IQueryable<AppointmentStatusViewModel> ProjectToViewModels(IQueryable<AppointmentStatus> appointmentStatuses);
    }
}
