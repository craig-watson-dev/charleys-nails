// Data/CharleysNails.Data/Seeding/SeedAccount.cs
namespace CharleysNails.Data.Seeding
{
    /// <summary>
    /// One seeded account. Every account also gets the Customer role.
    /// </summary>
    /// <param name="Email">The email address, also used as the user name.</param>
    /// <param name="Label">The short label shown on the login panel.</param>
    /// <param name="RoleName">The extra role, if any.</param>
    /// <param name="FirstName">The first name.</param>
    /// <param name="LastName">The last name.</param>
    /// <param name="PhoneNumber">The phone number.</param>
    public sealed record SeedAccount(
        string Email,
        string Label,
        string? RoleName,
        string FirstName,
        string LastName,
        string PhoneNumber);
}
