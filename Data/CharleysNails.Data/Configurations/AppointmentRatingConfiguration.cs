// Data/CharleysNails.Data/Configurations/AppointmentRatingConfiguration.cs
namespace CharleysNails.Data.Configurations
{
    using CharleysNails.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// EF Core fluent configuration for the <see cref="AppointmentRating"/> entity.
    /// </summary>
    public class AppointmentRatingConfiguration : IEntityTypeConfiguration<AppointmentRating>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<AppointmentRating> appointmentRating)
        {
            appointmentRating
                .HasIndex(r => r.AppointmentId)
                .IsUnique();

            appointmentRating
                .HasOne(r => r.Appointment)
                .WithOne()
                .HasForeignKey<AppointmentRating>(r => r.AppointmentId);
        }
    }
}
