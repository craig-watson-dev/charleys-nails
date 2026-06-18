namespace BeautyBooking.Web.ViewModels.Common.CustomValidationAttributes
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;

    using BeautyBooking.Data.Common;

    /// <summary>
    /// Validates that a string value is a non-empty date in the expected format and is not in the past.
    /// </summary>
    public class ValidateDateStringAttribute : RequiredAttribute
    {
        /// <inheritdoc/>
        public override bool IsValid(object? value)
        {
            var dateString = value as string;

            if (string.IsNullOrEmpty(dateString))
            {
                return false;
            }

            DateTime dt;
            bool parsed = DateTime.TryParseExact(
                            dateString,
                            GlobalConstants.DateTimeFormats.DateFormat,
                            CultureInfo.InvariantCulture,
                            style: DateTimeStyles.AssumeUniversal,
                            result: out dt);
            if (!parsed)
            {
                return false;
            }

            // Phase 1 shortcut: UTC-arithmetic floor with a 1-day buffer so a same-day local date
            // is never falsely rejected by UTC rollover (e.g. Pacific evening = UTC tomorrow).
            // Works on both a Pacific dev machine and a UTC Azure server.
            // Proper client-local date validation belongs in Phase 2 with timezone support.
            if (dt < DateTime.UtcNow.Date.AddDays(-1))
            {
                return false;
            }

            return true;
        }
    }
}
