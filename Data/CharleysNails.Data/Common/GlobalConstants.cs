// CharleysNails.Data.Common.Models\GlobalConstants.cs //
namespace CharleysNails.Data.Common
{
    /// <summary>
    /// Centralized constants shared across the application.
    /// </summary>
    public static class GlobalConstants
    {
        /// <summary>The display name of the application.</summary>
        public const string SystemName = "Charley's Nails";

        /// <summary>The role name assigned to administrators.</summary>
        public const string AdministratorRoleName = "Administrator";

        /// <summary>The role name assigned to salon managers.</summary>
        public const string SalonManagerRoleName = "Manager";

        /// <summary>
        /// Validation length constraints used by entities and input models.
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
        /// User-facing validation error messages.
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

            /// <summary>Validation message for an invalid image upload.</summary>
            public const string Image = "Please select a JPG, JPEG or PNG image smaller than 1MB.";

            /// <summary>Validation message for an invalid appointment date/time.</summary>
            public const string DateTime = "Please select a valid DATE and TIME from the datepicker calendar on the left.";

            /// <summary>Validation message for an invalid appointment rating.</summary>
            public const string Rating = "Please choose a valid number of stars from 1 to 5.";
        }

        /// <summary>
        /// Date and time display/parsing formats.
        /// </summary>
        public static class DateTimeFormats
        {
            /// <summary>Date format used by appointment forms.</summary>
            public const string DateFormat = "dd-MM-yyyy";

            /// <summary>Time format used by appointment forms.</summary>
            public const string TimeFormat = "h:mmtt";

            /// <summary>Combined date/time format used by appointment forms.</summary>
            public const string DateTimeFormat = "dd-MM-yyyy h:mmtt";
        }

        /// <summary>
        /// Static image paths used by seeded content and shared layout areas.
        /// </summary>
        public static class Images
        {
            /// <summary>Background image used on the home page hero.</summary>
            public const string HeroBackground = "/Images/index_iyfzwc.png";

            /// <summary>Background image used in the footer.</summary>
            public const string Footer = "/Images/footer_rvuuls.jpg";

            /// <summary>Image displayed on the 404 error page.</summary>
            public const string Error404 = "/Images/404_mcjscs.jpg";

            /// <summary>Blog post image for summer healthy hair content.</summary>
            public const string SummerHealthyHair = "/Images/Summer_Essentials_for_Healthy_Hair_lztxwm.jpg";

            /// <summary>Blog post image for make-up content.</summary>
            public const string MakeUp = "/Images/How_Often_Should_I_Change_My_Make-Up_n4a2mt.jpg";

            /// <summary>Blog post image for summer beauty tips content.</summary>
            public const string SummerBeautyTips = "/Images/Summer_Beauty_Tips_ebdgqa.jpg";

            /// <summary>Blog post image for stressed skin content.</summary>
            public const string StressedSkin = "/Images/Saving_Stressed_Skin_xdcjam.jpg";

            /// <summary>Hero image for gel polish.</summary>
            public const string Nails = "/Images/Hero/hero1600-gel.jpg";

            /// <summary>Hero image for gel removal.</summary>
            public const string Nails1 = "/Images/Hero/hero1600-gelRemoval.jpg";

            /// <summary>Hero image for classic manicure.</summary>
            public const string Nails2 = "/Images/Hero/hero1600-manicure.jpg";

            /// <summary>Hero image for signature nail art.</summary>
            public const string Nails3 = "/Images/Hero/hero1600-nailArtSignature.jpg";

            /// <summary>Alternate hero image for signature nail art.</summary>
            public const string Nails4 = "/Images/Hero/hero1600-nailArtSignature3.jpg";

            /// <summary>Hero image for pedicure.</summary>
            public const string Nails5 = "/Images/Hero/hero1600-pedicure.jpg";
        }

        /// <summary>
        /// Core appointment scheduling rules.
        /// </summary>
        public static class AppointmentSettings
        {
            /// <summary>Interval between generated appointment slots in minutes.</summary>
            public const int SlotGranularityMinutes = 30;

            /// <summary>Cleanup/preparation time added after each appointment.</summary>
            public const int BufferMinutes = 10;

            /// <summary>Extra appointment duration added when nail art is requested.</summary>
            public const int NailArtExtraDurationMinutes = 30;

            /// <summary>Opening hour used for weekend schedules.</summary>
            public const int WeekendOpeningHour = 10;

            /// <summary>Closing hour used for weekend schedules.</summary>
            public const int WeekendClosingHour = 18;

            /// <summary>Opening hour used for weekday schedules.</summary>
            public const int WeekdayOpeningHour = 16;

            /// <summary>Closing hour used for weekday schedules.</summary>
            public const int WeekdayClosingHour = 20;

            /// <summary>Default minute component used when constructing time values.</summary>
            public const int DefaultMinute = 0;

            /// <summary>Default second component used when constructing time values.</summary>
            public const int DefaultSecond = 0;

            /// <summary>Expected number of available weekday slots for a standard appointment.</summary>
            public const int WeekdayStandardSlotCount = 8;

            /// <summary>Expected number of available weekend slots for a standard appointment.</summary>
            public const int WeekendStandardSlotCount = 16;

            /// <summary>Hour of the final available weekday standard slot.</summary>
            public const int WeekdayLastStandardSlotHour = 19;

            /// <summary>Hour of the final available weekend standard slot.</summary>
            public const int WeekendLastStandardSlotHour = 17;

            /// <summary>Minute of the final standard slot.</summary>
            public const int LastStandardSlotMinute = 30;
        }

        /// <summary>
        /// Seed data configuration used by application seeders.
        /// </summary>
        public static class SeededDataCounts
        {
            /// <summary>Number of blog posts seeded.</summary>
            public const int BlogPosts = 4;

            /// <summary>Number of services seeded.</summary>
            public const int Services = 4;

            /// <summary>Number of cities seeded.</summary>
            public const int Cities = 2;

            /// <summary>Number of salons seeded.</summary>
            public const int Salons = 1;

            /// <summary>Number of appointments seeded initially.</summary>
            public const int Appointments = 0;

            /// <summary>Id prefix applied to seeder-created salon records.</summary>
            public const string SeededSalonIdPrefix = "seeded";

            /// <summary>Number of appointment slots used in seeded weekend schedules.</summary>
            public const int WeekendAppointmentSlotCount = 16;

            /// <summary>Number of appointment slots used in seeded weekday schedules.</summary>
            public const int WeekdayAppointmentSlotCount = 8;
        }
    }
}
