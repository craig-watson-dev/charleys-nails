// Data/CharleysNails.Data/Configurations/ServiceConfiguration.cs
namespace CharleysNails.Data.Configurations
{
    using CharleysNails.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// EF Core fluent configuration for the <see cref="Service"/> entity.
    /// </summary>
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<Service> service)
        {
            service
                .Property(s => s.Price)
                .HasPrecision(6, 2);

            service
                .Property(s => s.AverageRating)
                .HasPrecision(3, 2);
        }
    }
}
