// Services/CharleysNails.Services.Mapping/Mappers/SalonMapper.cs
namespace CharleysNails.Services.Mapping.Mappers
{
    using System.Linq;

    using CharleysNails.Data.Models;
    using CharleysNails.Web.ViewModels.Salons;
    using Riok.Mapperly.Abstractions;

    /// <summary>
    /// Maps salon domain models to salon view models.
    /// </summary>
    [Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
    public static partial class SalonMapper
    {
        /// <summary>
        /// Maps a salon entity to a salon view model.
        /// </summary>
        [MapProperty("City", "CityName")]
        public static partial SalonViewModel ToViewModel(Salon source);

        /// <summary>
        /// Maps a salon entity to a salon details view model.
        /// </summary>
        [MapProperty("City", "CityName")]
        public static partial SalonWithServicesViewModel ToWithServicesViewModel(
            Salon source);

        /// <summary>
        /// Maps a salon entity to a lightweight salon view model.
        /// </summary>
        public static partial SalonSimpleViewModel ToSimpleViewModel(
            Salon source);

        /// <summary>
        /// Projects salon entities to salon view models.
        /// </summary>
        public static partial IQueryable<SalonViewModel> ProjectToViewModels(
            IQueryable<Salon> source);

        /// <summary>
        /// Projects salon entities to salon details view models.
        /// </summary>
        public static partial IQueryable<SalonWithServicesViewModel>
            ProjectToWithServicesViewModels(
                IQueryable<Salon> source);

        /// <summary>
        /// Projects salon entities to lightweight salon view models.
        /// </summary>
        public static partial IQueryable<SalonSimpleViewModel>
            ProjectToSimpleViewModels(
                IQueryable<Salon> source);
    }
}
