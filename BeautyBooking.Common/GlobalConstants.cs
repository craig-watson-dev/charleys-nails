namespace BeautyBooking.Common
{
    /// <summary>
    /// Application-wide constants shared across all layers.
    /// </summary>
    public static class GlobalConstants
    {
        /// <summary>The display name of the application.</summary>
        public const string SystemName = "Charley's Nails";

        /// <summary>The role name assigned to administrators.</summary>
        public const string AdministratorRoleName = "Administrator";

        /// <summary>The role name assigned to salon managers.</summary>
        public const string SalonManagerRoleName = "Manager";

        /// <summary>The Cloudinary cloud name used for image uploads.</summary>
        public const string CloudName = "beauty-booking";

        /// <summary>
        /// Seed credentials used to create default accounts on first run.
        /// </summary>
        public static class AccountsSeeding
        {
            /// <summary>Default password for all seeded accounts.</summary>
            public const string Password = "123456";

            /// <summary>Email address for the seeded administrator account.</summary>
            public const string AdminEmail = "admin@admin.com";

            /// <summary>Email address for the seeded salon manager account.</summary>
            public const string SalonManagerEmail = "manager@manager.com";

            /// <summary>Email address for the seeded regular user account.</summary>
            public const string UserEmail = "user@user.com";
        }

        /// <summary>
        /// Min/max length constraints used in model validation attributes.
        /// </summary>
        public static class DataValidations
        {
            /// <summary>Maximum allowed length for a blog post title.</summary>
            public const int TitleMaxLength = 60;

            /// <summary>Minimum required length for a blog post title.</summary>
            public const int TitleMinLength = 5;

            /// <summary>Maximum allowed length for blog post content.</summary>
            public const int ContentMaxLength = 3500;

            /// <summary>Minimum required length for blog post content.</summary>
            public const int ContentMinLength = 700;

            /// <summary>Maximum allowed length for a name field.</summary>
            public const int NameMaxLength = 40;

            /// <summary>Minimum required length for a name field.</summary>
            public const int NameMinLength = 2;

            /// <summary>Maximum allowed length for a description field.</summary>
            public const int DescriptionMaxLength = 700;

            /// <summary>Minimum required length for a description field.</summary>
            public const int DescriptionMinLength = 50;

            /// <summary>Maximum allowed length for an address field.</summary>
            public const int AddressMaxLength = 100;

            /// <summary>Minimum required length for an address field.</summary>
            public const int AddressMinLength = 5;
        }

        /// <summary>
        /// Validation error messages displayed to the user.
        /// </summary>
        public static class ErrorMessages
        {
            /// <summary>Validation message for an invalid blog post title.</summary>
            public const string Title = "Title must be between 5 and 60 characters.";

            /// <summary>Validation message for invalid blog post content.</summary>
            public const string Content = "Content must be between 700 and 3500 characters.";

            /// <summary>Validation message for an invalid author name.</summary>
            public const string Author = "Author name must be between 2 and 40 characters.";

            /// <summary>Validation message for an invalid name field.</summary>
            public const string Name = "Name must be between 2 and 40 characters.";

            /// <summary>Validation message for an invalid description field.</summary>
            public const string Description = "Description must be between 50 and 700 characters.";

            /// <summary>Validation message for an invalid address field.</summary>
            public const string Address = "Address must be between 5 and 100 characters.";

            /// <summary>Validation message for an invalid image file.</summary>
            public const string Image = "Please select a JPG, JPEG or PNG image smaller than 1MB.";

            /// <summary>Validation message for an invalid appointment date/time.</summary>
            public const string DateTime = "Please select a valid DATE and TIME from the datepicker calendar on the left.";

            /// <summary>Validation message for an invalid rating value.</summary>
            public const string Rating = "Please choose a valid number of stars from 1 to 5.";
        }

        /// <summary>
        /// Format strings used when parsing and displaying dates and times.
        /// </summary>
        public static class DateTimeFormats
        {
            /// <summary>Date format string (dd-MM-yyyy).</summary>
            public const string DateFormat = "dd-MM-yyyy";

            /// <summary>Time format string (h:mmtt).</summary>
            public const string TimeFormat = "h:mmtt";

            /// <summary>Combined date and time format string.</summary>
            public const string DateTimeFormat = "dd-MM-yyyy h:mmtt";
        }

        /// <summary>
        /// Paths to static images used throughout the application.
        /// </summary>
        public static class Images
        {
            /// <summary>Hero image shown on the home page.</summary>
            public const string Index = "/Images/index_iyfzwc.jpg";

            /// <summary>Background image used on inner page covers.</summary>
            public const string CoverBackground = "/Images/cover-bg_nnwh6d.jpg";

            /// <summary>Background image used in the footer.</summary>
            public const string Footer = "/Images/footer_rvuuls.jpg";

            /// <summary>Image displayed on the 404 error page.</summary>
            public const string Error404 = "/Images/404_mcjscs.jpg";

            /// <summary>Blog post image — Summer Healthy Hair.</summary>
            public const string SummerHealthyHair = "/Images/Summer_Essentials_for_Healthy_Hair_lztxwm.jpg";

            /// <summary>Blog post image — Make-Up.</summary>
            public const string MakeUp = "/Images/How_Often_Should_I_Change_My_Make-Up_n4a2mt.jpg";

            /// <summary>Blog post image — Summer Beauty Tips.</summary>
            public const string SummerBeautyTips = "/Images/Summer_Beauty_Tips_ebdgqa.jpg";

            /// <summary>Blog post image — Stressed Skin.</summary>
            public const string StressedSkin = "/Images/Saving_Stressed_Skin_xdcjam.jpg";

            /// <summary>Category hero image — gel polish.</summary>
            public const string Nails = "/Images/Hero/hero1600-gel.jpg";

            /// <summary>Category hero image — gel removal.</summary>
            public const string Nails1 = "/Images/Hero/hero1600-gelRemoval.jpg";

            /// <summary>Category hero image — classic manicure.</summary>
            public const string Nails2 = "/Images/Hero/hero1600-manicure.jpg";

            /// <summary>Category hero image — nail art signature.</summary>
            public const string Nails3 = "/Images/Hero/hero1600-nailArtSignature.jpg";

            /// <summary>Category hero image — nail art signature (alternate).</summary>
            public const string Nails4 = "/Images/Hero/hero1600-nailArtSignature3.jpg";

            /// <summary>Category hero image — pedicure.</summary>
            public const string Nails5 = "/Images/Hero/hero1600-pedicure.jpg";
        }

        /// <summary>
        /// Number of records seeded per entity on first application run.
        /// </summary>
        public static class SeededDataCounts
        {
            /// <summary>Number of blog posts seeded.</summary>
            public const int BlogPosts = 4;

            /// <summary>Number of categories seeded.</summary>
            public const int Categories = 4;

            /// <summary>Number of services seeded.</summary>
            public const int Services = 4;

            /// <summary>Number of cities seeded.</summary>
            public const int Cities = 2;

            /// <summary>Number of salons seeded.</summary>
            public const int Salons = 1;

            /// <summary>Number of appointments seeded.</summary>
            public const int Appointments = 0;
        }
    }
}
