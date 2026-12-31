// CharleysNails.Data/Common/GlobalConstants.cs
namespace CharleysNails.Data.Common
{
    using System;

    using CharleysNails.Data.Models;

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
        /// Gets the role name assigned to customers.
        /// </summary>
        public const string CustomerRoleName = "Customer";

        /// <summary>
        /// Contains core appointment scheduling rules.
        /// </summary>
        public static class AppointmentSettings
        {
            /// <summary>
            /// Gets the cleanup/preparation time kept free before and after each appointment.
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
            /// Gets how many days ahead of today a search for open slots may look.
            /// </summary>
            public const int MaxSearchDaysAhead = 60;

            /// <summary>
            /// Gets the extra appointment duration added when nail art is requested.
            /// </summary>
            public const int NailArtExtraDurationMinutes = 30;

            /// <summary>
            /// Gets the interval between generated appointment slots in minutes.
            /// </summary>
            public const int SlotGranularityMinutes = 30;

            /// <summary>
            /// Gets the hour the salon opens on Saturday.
            /// </summary>
            public const int SaturdayOpeningHour = 10;

            /// <summary>
            /// Gets the hour the salon closes on Saturday.
            /// </summary>
            public const int SaturdayClosingHour = 18;

            /// <summary>
            /// Gets the hour the salon opens from Monday to Friday.
            /// </summary>
            public const int WeekdayOpeningHour = 10;

            /// <summary>
            /// Gets the hour the salon closes from Monday to Friday.
            /// </summary>
            public const int WeekdayClosingHour = 19;

            /// <summary>
            /// Gets the opening and closing hours on a date. Slots and the calendar use this.
            /// </summary>
            /// <param name="date">The date.</param>
            /// <returns>The hours, or null if the salon is closed that day, such as on a statutory holiday.</returns>
            public static (int Open, int Close)? GetOpeningHours(DateOnly date)
                => BcHolidays.GetName(date) == null ? GetWeeklyOpeningHours(date.DayOfWeek) : null;

            /// <summary>
            /// Gets the first day after a date that the salon is open.
            /// </summary>
            /// <param name="date">The date.</param>
            /// <returns>The next open day.</returns>
            public static DateOnly GetNextOpenDay(DateOnly date)
            {
                do
                {
                    date = date.AddDays(1);
                }
                while (GetOpeningHours(date) == null);

                return date;
            }

            /// <summary>
            /// Gets the usual opening and closing hours for a day of the week, which the footer shows.
            /// To find out whether the salon is open on a date, use <see cref="GetOpeningHours"/>.
            /// </summary>
            /// <param name="day">The day of the week.</param>
            /// <returns>The hours, or null if the salon is always closed that day.</returns>
            public static (int Open, int Close)? GetWeeklyOpeningHours(DayOfWeek day)
                => day switch
                {
                    DayOfWeek.Sunday => null,
                    DayOfWeek.Saturday => (SaturdayOpeningHour, SaturdayClosingHour),
                    _ => (WeekdayOpeningHour, WeekdayClosingHour),
                };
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
            /// Gets the status name for a confirmed appointment that the customer did not come to.
            /// </summary>
            public const string NoShow = "No-show";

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
            public const string DateTimeFormat = DateFormat + " " + TimeFormat;

            /// <summary>
            /// Gets the date format used by appointment forms.
            /// </summary>
            public const string DateFormat = "dd-MM-yyyy";

            /// <summary>
            /// Gets the 12-hour time format used everywhere, such as "9:39 PM".
            /// </summary>
            public const string TimeFormat = "h:mm tt";

            /// <summary>
            /// Gets the format of dates shown without a time, such as blog post dates.
            /// Use it through <see cref="DateTimeDisplayExtensions"/>.
            /// </summary>
            public const string DateDisplayFormat = "dddd, d MMMM yyyy";

            /// <summary>
            /// Gets the format of dates with times on pages, in emails and in downloads.
            /// Use it through <see cref="DateTimeDisplayExtensions"/>.
            /// </summary>
            public const string DisplayFormat = DateDisplayFormat + " " + TimeFormat;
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
            public const string ErrorBrand404 = "/Images/Brand/ErrorBrand404.jpg";

            /// <summary>
            /// Gets the WebP copy of <see cref="ErrorBrand404"/>.
            /// </summary>
            public const string ErrorBrand404Webp = "/Images/Brand/ErrorBrand404.webp";

            /// <summary>
            /// Gets the background image used in the footer.
            /// </summary>
            public const string FooterBrand = "/Images/Brand/FooterBrand.jpg";

            /// <summary>
            /// Gets the WebP copy of <see cref="FooterBrand"/>.
            /// </summary>
            public const string FooterBrandWebp = "/Images/Brand/FooterBrand.webp";

            /// <summary>
            /// Gets the background image used on the home page hero.
            /// </summary>
            public const string HeaderBrand = "/Images/Brand/HeaderBrand.jpg";

            /// <summary>
            /// Gets the WebP copy of <see cref="HeaderBrand"/>.
            /// </summary>
            public const string HeaderBrandWebp = "/Images/Brand/HeaderBrand.webp";

            /// <summary>
            /// Gets the favivon icon used in the browser tab.
            /// </summary>
            public const string FaviconBrand = "/Images/Brand/FaviconBrand.ico";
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
