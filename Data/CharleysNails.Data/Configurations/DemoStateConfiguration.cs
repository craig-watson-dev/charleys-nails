// Data/CharleysNails.Data/Configurations/DemoStateConfiguration.cs
namespace CharleysNails.Data.Configurations
{
    using CharleysNails.Data.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    /// <summary>
    /// EF Core fluent configuration for the <see cref="DemoState"/> entity.
    /// </summary>
    public class DemoStateConfiguration : IEntityTypeConfiguration<DemoState>
    {
        /// <inheritdoc/>
        public void Configure(EntityTypeBuilder<DemoState> state)
        {
            // The id is a fixed value, so the primary key rules out a second row.
            state.Property(s => s.Id).ValueGeneratedNever();
        }
    }
}
