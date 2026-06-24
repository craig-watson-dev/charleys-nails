// Services/CharleysNails.Services.Mapping/Mappers/ServiceMapper.cs
namespace CharleysNails.Services.Mapping.Mappers
{
    using System.Linq;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.Home;
    using CharleysNails.Web.ViewModels.SalonServices;
    using Riok.Mapperly.Abstractions;

    /// <summary>
    /// Maps service domain models to service view models.
    /// </summary>
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class ServiceMapper
    {
        // Retained as the Mapperly config host for the Service -> IndexServiceViewModel projection:
        // [MapProperty] config cannot live on a queryable ProjectTo* method (RMG065), so this object-mapping
        // method must exist to supply the Id -> ServiceId rename used by ProjectToIndexViewModels.
        // Not called directly.

        /// <summary>
        /// Maps a service entity to a featured service view model.
        /// </summary>
        [MapProperty("Id", "ServiceId")]
        public static partial IndexServiceViewModel ToIndexViewModel(
            Service source);

        /// <summary>
        /// Projects service entities to featured service view models.
        /// </summary>
        public static partial IQueryable<IndexServiceViewModel>
            ProjectToIndexViewModels(
                IQueryable<Service> source);

        // Retained as the Mapperly config host for the Service -> StaffServiceViewModel projection:
        // [MapProperty] config cannot live on a queryable ProjectTo* method (RMG065), so this object-mapping
        // method must exist to supply the Id -> ServiceId rename used by ProjectToStaffViewModels.
        // Not called directly.

        /// <summary>
        /// Maps a service entity to a staff management view model.
        /// </summary>
        [MapProperty("Id", "ServiceId")]
        public static partial StaffServiceViewModel ToStaffViewModel(
            Service source);

        /// <summary>
        /// Projects service entities to staff management view models.
        /// </summary>
        public static partial IQueryable<StaffServiceViewModel>
            ProjectToStaffViewModels(
                IQueryable<Service> source);
    }
}
