// Data/CharleysNails.Data/ApplicationDbContext.cs
namespace CharleysNails.Data
{
    using System;
    using System.Linq;
    using System.Reflection;
    using System.Threading;
    using System.Threading.Tasks;

    using CharleysNails.Data.Configurations;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Models.Common;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// The application's primary EF Core database context, extending ASP.NET Core Identity with domain entities.
    /// Applies soft-delete query filters and automatic audit timestamps on save.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        private static readonly MethodInfo SetIsDeletedQueryFilterMethod =
            typeof(ApplicationDbContext).GetMethod(
                nameof(SetIsDeletedQueryFilter),
                BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new InvalidOperationException(
                $"Could not find method {nameof(SetIsDeletedQueryFilter)}.");

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationDbContext"/> class.
        /// </summary>
        /// <param name="options">EF Core context configuration options.</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the appointment ratings table.
        /// </summary>
        public DbSet<AppointmentRating> AppointmentRatings { get; set; } = null!;

        /// <summary>
        /// Gets or sets the appointment statuses table.
        /// </summary>
        public DbSet<AppointmentStatus> AppointmentStatuses { get; set; } = null!;

        /// <summary>
        /// Gets or sets the appointments table.
        /// </summary>
        public DbSet<Appointment> Appointments { get; set; } = null!;

        /// <summary>
        /// Gets or sets the blog posts table.
        /// </summary>
        public DbSet<BlogPost> BlogPosts { get; set; } = null!;

        /// <summary>
        /// Gets or sets the demo mode outbox table. Only used when demo mode is on.
        /// </summary>
        public DbSet<DemoEmail> DemoEmails { get; set; } = null!;

        /// <summary>
        /// Gets or sets the demo mode reset marker table. Only used when demo mode is on.
        /// </summary>
        public DbSet<DemoState> DemoStates { get; set; } = null!;

        /// <summary>
        /// Gets or sets the salons table.
        /// </summary>
        public DbSet<Salon> Salons { get; set; } = null!;

        /// <summary>
        /// Gets or sets the nail services table.
        /// </summary>
        public DbSet<Service> Services { get; set; } = null!;

        /// <inheritdoc/>
        public override int SaveChanges() => this.SaveChanges(true);

        /// <inheritdoc/>
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            this.ApplyAuditInfoRules();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        /// <inheritdoc/>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            this.SaveChangesAsync(true, cancellationToken);

        /// <inheritdoc/>
        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            this.ApplyAuditInfoRules();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        /// <inheritdoc/>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Needed for Identity models configuration.
            base.OnModelCreating(builder);

            ConfigureEntityRelations(builder);

            EntityIndexesConfiguration.Configure(builder);

            var entityTypes = builder.Model.GetEntityTypes().ToList();

            // Set global query filter for non-deleted entities only.
            var deletableEntityTypes = entityTypes
                .Where(et => et.ClrType != null && typeof(IDeletableEntity).IsAssignableFrom(et.ClrType));

            foreach (var deletableEntityType in deletableEntityTypes)
            {
                var method = SetIsDeletedQueryFilterMethod.MakeGenericMethod(deletableEntityType.ClrType);
                method.Invoke(null, new object[] { builder });
            }

            // Disable cascade delete.
            var foreignKeys = entityTypes
                .SelectMany(e => e.GetForeignKeys().Where(f => f.DeleteBehavior == DeleteBehavior.Cascade));

            foreach (var foreignKey in foreignKeys)
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

        private static void SetIsDeletedQueryFilter<T>(ModelBuilder builder)
            where T : class, IDeletableEntity
        {
            builder.Entity<T>().HasQueryFilter(e => !e.IsDeleted);
        }

        private static void ConfigureEntityRelations(ModelBuilder builder)
            => builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        private void ApplyAuditInfoRules()
        {
            var changedEntries = this.ChangeTracker
                .Entries()
                .Where(e =>
                    e.Entity is IAuditInfo &&
                    (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in changedEntries)
            {
                var entity = (IAuditInfo)entry.Entity;

                if (entry.State == EntityState.Added && entity.CreatedOn == default)
                {
                    entity.CreatedOn = DateTime.UtcNow;
                }
                else
                {
                    entity.ModifiedOn = DateTime.UtcNow;
                }
            }
        }
    }
}
