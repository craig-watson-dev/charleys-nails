// CharleysNails.Data.Configurations.SalonServiceConfiguration //
namespace CharleysNails.Data.Configurations
{
    using CharleysNails.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// EF Core fluent configuration for <see cref="SalonService"/>, defining the composite primary key
    /// on <c>SalonId</c> and <c>ServiceId</c>.
    /// </summary>
    public class SalonServiceConfiguration : IEntityTypeConfiguration<SalonService>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<SalonService> salonService)
        {
            salonService.HasIndex(ss => new { ss.SalonId, ss.ServiceId }).IsUnique();
        }
    }
}
