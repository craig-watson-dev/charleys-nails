// Data/CharleysNails.Data/Seeding/SeedAccounts.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using CharleysNails.Data.Common;

    /// <summary>
    /// The seeded accounts, shared by the seeder, the login panel and the demo mode rules.
    /// They are fictitious: example.com is reserved for documentation, so these addresses can
    /// never belong to a real person, and the phone numbers are 555 numbers.
    /// </summary>
    public static class SeedAccounts
    {
        /// <summary>
        /// The site owner's administrator account. In demo mode it has its own password, is
        /// never shown on the login page and is not restricted.
        /// </summary>
        public const string AdminEmail = "admin@example.com";

        /// <summary>
        /// The public administrator account, seeded only in demo mode. It can open every
        /// admin page but cannot do anything destructive.
        /// </summary>
        public const string DemoAdminEmail = "demo.admin@example.com";

        /// <summary>
        /// Gets the accounts seeded outside demo mode.
        /// </summary>
        public static IReadOnlyList<SeedAccount> Standard { get; } = new[]
        {
            new SeedAccount(AdminEmail, "Admin", GlobalConstants.AdministratorRoleName, "Alex", "Admin", "604 555 0100"),
            new SeedAccount("manager@example.com", "Manager", GlobalConstants.SalonManagerRoleName, "Morgan", "Manager", "604 555 0101"),
            new SeedAccount("casey.customer@example.com", "Customer", null, "Casey", "Customer", "604 555 0103"),
            new SeedAccount("jordan.lee@example.com", "Customer", null, "Jordan", "Lee", "604 555 0104"),
            new SeedAccount("sam.patel@example.com", "Customer", null, "Sam", "Patel", "604 555 0105"),
            new SeedAccount("riley.chen@example.com", "Customer", null, "Riley", "Chen", "604 555 0106"),
            new SeedAccount("taylor.brooks@example.com", "Customer", null, "Taylor", "Brooks", "604 555 0107"),
        };

        /// <summary>
        /// Gets the accounts anyone may sign in to in demo mode: everything except the owner's.
        /// </summary>
        public static IReadOnlyList<SeedAccount> Demo { get; } = Standard
            .Where(x => x.Email != AdminEmail)
            .Prepend(new SeedAccount(DemoAdminEmail, "Demo Admin", GlobalConstants.AdministratorRoleName, "Dana", "Demo", "604 555 0102"))
            .ToArray();

        /// <summary>
        /// Checks whether an address belongs to one of the public <see cref="Demo"/> accounts.
        /// </summary>
        /// <param name="email">The email address or user name; they are the same in this app.</param>
        /// <returns>True for a public demo account.</returns>
        public static bool IsDemoAccount(string? email)
            => Demo.Any(x => string.Equals(x.Email, email, StringComparison.OrdinalIgnoreCase));
    }
}
