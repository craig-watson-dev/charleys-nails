// CharleysNails.Data/Common/GlobalConstants.cs
namespace CharleysNails.Data.Common
{
    /// <summary>
    /// Contains centralized constants shared across the application.
    /// </summary>
    public static class GlobalConstants
    {
        /// <summary>
        /// Gets the role name assigned to administrators.
        /// </summary>
        public const string AdministratorRoleName = "Administrator";

        /// <summary>
        /// Gets the role name assigned to salon managers.
        /// </summary>
        public const string SalonManagerRoleName = "Manager";

        /// <summary>
        /// Gets the display name of the application.
        /// </summary>
        public const string SystemName = "Charley's Nails";

        /// <summary>
        /// Gets the role name assigned to regular users.
        /// </summary>
        public const string UserRoleName = "User";

        /// <summary>
        /// Contains core appointment scheduling rules.
        /// </summary>
        public static class AppointmentSettings
        {
            /// <summary>
            /// Gets the cleanup/preparation time added after each appointment.
            /// </summary>
            public const int BufferMinutes = 10;

            /// <summary>
            /// Gets the default minute component used when constructing time values.
            /// </summary>
            public const int DefaultMinute = 0;

            /// <summary>
            /// Gets the default second component used when constructing time values.
            /// </summary>
            public const int DefaultSecond = 0;

            /// <summary>
            /// Gets the minute value of the final standard appointment slot.
            /// </summary>
            public const int LastStandardSlotMinute = 30;

            /// <summary>
            /// Gets the extra appointment duration added when nail art is requested.
            /// </summary>
            public const int NailArtExtraDurationMinutes = 30;

            /// <summary>
            /// Gets the interval between generated appointment slots in minutes.
            /// </summary>
            public const int SlotGranularityMinutes = 30;

            /// <summary>
            /// Gets the closing hour used for weekday schedules.
            /// </summary>
            public const int WeekdayClosingHour = 20;

            /// <summary>
            /// Gets the hour of the final available weekday standard slot.
            /// </summary>
            public const int WeekdayLastStandardSlotHour = 19;

            /// <summary>
            /// Gets the opening hour used for weekday schedules.
            /// </summary>
            public const int WeekdayOpeningHour = 16;

            /// <summary>
            /// Gets the expected number of available weekday slots for a standard appointment.
            /// </summary>
            public const int WeekdayStandardSlotCount = 8;

            /// <summary>
            /// Gets the closing hour used for weekend schedules.
            /// </summary>
            public const int WeekendClosingHour = 18;

            /// <summary>
            /// Gets the opening hour used for weekend schedules.
            /// </summary>
            public const int WeekendOpeningHour = 10;

            /// <summary>
            /// Gets the number of available weekend slots for a standard appointment.
            /// </summary>
            public const int WeekendStandardSlotCount = 16;

            /// <summary>
            /// Gets the hour of the final available weekend standard slot.
            /// </summary>
            public const int WeekendLastStandardSlotHour = 17;
        }

        /// <summary>
        /// Contains appointment workflow status names.
        /// </summary>
        public static class AppointmentStatuses
        {
            /// <summary>
            /// Gets the cancelled appointment status name.
            /// </summary>
            public const string Cancelled = "Cancelled";

            /// <summary>
            /// Gets the completed appointment status name.
            /// </summary>
            public const string Completed = "Completed";

            /// <summary>
            /// Gets the confirmed appointment status name.
            /// </summary>
            public const string Confirmed = "Confirmed";

            /// <summary>
            /// Gets the declined appointment status name.
            /// </summary>
            public const string Declined = "Declined";

            /// <summary>
            /// Gets the pending appointment status name.
            /// </summary>
            public const string Pending = "Pending";
        }

        /// <summary>
        /// Contains validation length constraints used by entities and view models.
        /// </summary>
        public static class DataValidations
        {
            /// <summary>
            /// Gets the maximum allowed length for an address field.
            /// </summary>
            public const int AddressMaxLength = 100;

            /// <summary>
            /// Gets the minimum required length for an address field.
            /// </summary>
            public const int AddressMinLength = 5;

            /// <summary>
            /// Gets the maximum allowed length for an appointment status description.
            /// </summary>
            public const int AppointmentStatusDescriptionMaxLength = 500;

            /// <summary>
            /// Gets the maximum allowed length for an appointment status name.
            /// </summary>
            public const int AppointmentStatusNameMaxLength = 255;

            /// <summary>
            /// Gets the maximum allowed length for a city name.
            /// </summary>
            public const int CityMaxLength = 100;

            /// <summary>
            /// Gets the maximum allowed length for blog post content.
            /// </summary>
            public const int ContentMaxLength = 3500;

            /// <summary>
            /// Gets the minimum required length for blog post content.
            /// </summary>
            public const int ContentMinLength = 700;

            /// <summary>
            /// Gets the maximum allowed length for a description field.
            /// </summary>
            public const int DescriptionMaxLength = 700;

            /// <summary>
            /// Gets the minimum required length for a description field.
            /// </summary>
            public const int DescriptionMinLength = 50;

            /// <summary>
            /// Gets the maximum allowed length for a salon contact email address.
            /// </summary>
            public const int EmailMaxLength = 100;

            /// <summary>
            /// Gets the maximum allowed length for a name field.
            /// </summary>
            public const int NameMaxLength = 40;

            /// <summary>
            /// Gets the minimum required length for a name field.
            /// </summary>
            public const int NameMinLength = 2;

            /// <summary>
            /// Gets the maximum allowed length for a salon contact phone number.
            /// </summary>
            public const int PhoneMaxLength = 20;

            /// <summary>
            /// Gets the maximum allowed length for appointment review text.
            /// </summary>
            public const int ReviewTextMaxLength = 1000;

            /// <summary>
            /// Gets the maximum allowed length for a URL-friendly slug.
            /// </summary>
            public const int SlugMaxLength = 100;

            /// <summary>
            /// Gets the maximum allowed length for a blog post title.
            /// </summary>
            public const int TitleMaxLength = 60;

            /// <summary>
            /// Gets the minimum required length for a blog post title.
            /// </summary>
            public const int TitleMinLength = 5;
        }

        /// <summary>
        /// Contains date and time display/parsing formats.
        /// </summary>
        public static class DateTimeFormats
        {
            /// <summary>
            /// Gets the combined date/time format used by appointment forms.
            /// </summary>
            public const string DateTimeFormat = "dd-MM-yyyy h:mmtt";

            /// <summary>
            /// Gets the date format used by appointment forms.
            /// </summary>
            public const string DateFormat = "dd-MM-yyyy";

            /// <summary>
            /// Gets the time format used by appointment forms.
            /// </summary>
            public const string TimeFormat = "h:mmtt";
        }

        /// <summary>
        /// Contains user-facing validation error messages.
        /// </summary>
        public static class ErrorMessages
        {
            /// <summary>
            /// Gets the validation message for an invalid address field.
            /// </summary>
            public const string Address = "Address must be between 5 and 100 characters.";

            /// <summary>
            /// Gets the validation message for an invalid author name.
            /// </summary>
            public const string Author = "Author name must be between 2 and 40 characters.";

            /// <summary>
            /// Gets the validation message for invalid blog post content.
            /// </summary>
            public const string Content = "Content must be between 700 and 3500 characters.";

            /// <summary>
            /// Gets the validation message for an invalid appointment date/time.
            /// </summary>
            public const string DateTime = "Please select a valid DATE and TIME from the datepicker calendar on the left.";

            /// <summary>
            /// Gets the validation message for an invalid description field.
            /// </summary>
            public const string Description = "Description must be between 50 and 700 characters.";

            /// <summary>
            /// Gets the validation message for an invalid image upload.
            /// </summary>
            public const string Image = "Please select a JPG, JPEG or PNG image smaller than 1MB.";

            /// <summary>
            /// Gets the validation message for an invalid name field.
            /// </summary>
            public const string Name = "Name must be between 2 and 40 characters.";

            /// <summary>
            /// Gets the validation message for an invalid appointment rating.
            /// </summary>
            public const string Rating = "Please choose a valid number of stars from 1 to 5.";

            /// <summary>
            /// Gets the validation message for an invalid blog post title.
            /// </summary>
            public const string Title = "Title must be between 5 and 60 characters.";
        }

        /// <summary>
        /// Contains static image paths used by seeded content and shared layout areas.
        /// </summary>
        public static class Images
        {
            /// <summary>
            /// Gets the image displayed on the 404 error page.
            /// </summary>
            public const string Error404 = "/Images/404_mcjscs.jpg";

            /// <summary>
            /// Gets the background image used in the footer.
            /// </summary>
            public const string Footer = "/Images/footer_rvuuls.jpg";

            /// <summary>
            /// Gets the background image used on the home page hero.
            /// </summary>
            public const string HeroBackground = "/Images/index_iyfzwc.png";

            /// <summary>
            /// Gets the blog post image for make-up content.
            /// </summary>
            public const string MakeUp = "/Images/How_Often_Should_I_Change_My_Make-Up_n4a2mt.jpg";

            /// <summary>
            /// Gets the hero image for gel polish.
            /// </summary>
            public const string Nails = "/Images/Hero/hero1600-gel.jpg";

            /// <summary>
            /// Gets the hero image for gel removal.
            /// </summary>
            public const string Nails1 = "/Images/Hero/hero1600-gelRemoval.jpg";

            /// <summary>
            /// Gets the hero image for classic manicure.
            /// </summary>
            public const string Nails2 = "/Images/Hero/hero1600-manicure.jpg";

            /// <summary>
            /// Gets the card image for the gel pedicure service.
            /// </summary>
            public const string GelPedicure = "/Images/Card/card1200-gelPedicure.jpeg";

            /// <summary>
            /// Gets the alternate hero image for signature nail art.
            /// </summary>
            public const string Nails4 = "/Images/Hero/hero1600-nailArtSignature3.jpg";

            /// <summary>
            /// Gets the hero image for pedicure.
            /// </summary>
            public const string Nails5 = "/Images/Hero/hero1600-pedicure.jpg";

            /// <summary>
            /// Gets the blog post image for stressed skin content.
            /// </summary>
            public const string StressedSkin = "/Images/Saving_Stressed_Skin_xdcjam.jpg";

            /// <summary>
            /// Gets the blog post image for summer beauty tips content.
            /// </summary>
            public const string SummerBeautyTips = "/Images/Summer_Beauty_Tips_ebdgqa.jpg";

            /// <summary>
            /// Gets the blog post image for summer healthy hair content.
            /// </summary>
            public const string SummerHealthyHair = "/Images/Summer_Essentials_for_Healthy_Hair_lztxwm.jpg";
        }

        /// <summary>
        /// Contains seed data configuration values used by application seeders.
        /// </summary>
        public static class SeededDataCounts
        {
            /// <summary>
            /// Gets the number of appointments seeded initially.
            /// </summary>
            public const int Appointments = 0;

            /// <summary>
            /// Gets the number of blog posts seeded.
            /// </summary>
            public const int BlogPosts = 4;

            /// <summary>
            /// Gets the number of cities seeded.
            /// </summary>
            public const int Cities = 2;

            /// <summary>
            /// Gets the id prefix applied to seeded salon records.
            /// </summary>
            public const string SeededSalonIdPrefix = "seeded";

            /// <summary>
            /// Gets the number of salons seeded.
            /// </summary>
            public const int Salons = 1;

            /// <summary>
            /// Gets the number of services seeded.
            /// </summary>
            public const int Services = 4;

            /// <summary>
            /// Gets the number of appointment slots used in seeded weekday schedules.
            /// </summary>
            public const int WeekdayAppointmentSlotCount = 8;

            /// <summary>
            /// Gets the number of appointment slots used in seeded weekend schedules.
            /// </summary>
            public const int WeekendAppointmentSlotCount = 16;
        }
    }
}
