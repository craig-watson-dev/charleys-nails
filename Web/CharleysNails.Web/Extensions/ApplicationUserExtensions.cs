namespace CharleysNails.Web
{
    using CharleysNails.Data.Models;

    public static class ApplicationUserExtensions
    {
        public static string GetGreetingName(this ApplicationUser user)
        {
            if (!string.IsNullOrWhiteSpace(user.FirstName))
            {
                return user.FirstName;
            }

            var email = user.Email ?? string.Empty;
            var at = email.IndexOf('@');
            return at > 0 ? email[..at] : email;
        }
    }
}
