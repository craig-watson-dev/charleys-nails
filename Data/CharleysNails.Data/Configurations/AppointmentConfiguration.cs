// Data/CharleysNails.Data/Configurations/AppointmentConfiguration.cs
namespace CharleysNails.Data.Configurations
{
    using CharleysNails.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// EF Core fluent configuration for the <see cref="Appointment"/> entity.
    /// </summary>
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<Appointment> appointment)
        {
            appointment
                .Property(a => a.PriceAtBooking)
                .HasPrecision(6, 2);

            appointment
                .HasOne(a => a.AppointmentStatus)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.AppointmentStatusId);

            appointment
                .HasOne(a => a.Service)
                .WithMany(s => s.Appointments)
                .HasForeignKey(a => a.ServiceId);

            appointment
                .HasOne(a => a.User)
                .WithMany(u => u.Appointments)
                .HasForeignKey(a => a.UserId);
        }
    }
}
