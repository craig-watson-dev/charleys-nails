namespace CharleysNails.Data.Configurations
{
    using CharleysNails.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// EF Core fluent configuration for <see cref="Appointment"/>, defining its relationships
    /// to <see cref="ApplicationUser"/>, <see cref="Salon"/>, <see cref="Service"/>, and <see cref="SalonService"/>.
    /// </summary>
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<Appointment> appointment)
        {
            appointment
                .HasOne(a => a.User)
                .WithMany(u => u.Appointments)
                .HasForeignKey(a => a.UserId);

            appointment
                .HasOne(a => a.SalonService)
                .WithMany(ss => ss.Appointments)
                .HasForeignKey(a => a.SalonServiceId);
        }
    }
}
