// Web/CharleysNails.Web.ViewModels/Common/CustomValidationAttributes/ValidateDateStringAttribute.cs
namespace CharleysNails.Web.ViewModels.Common.CustomValidationAttributes
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;

    using CharleysNails.Data.Common;

    /// <summary>
    /// Validates that a string value contains a valid date
    /// in the expected application date format and is not in the past.
    /// </summary>
    public class ValidateDateStringAttribute : RequiredAttribute
    {
        /// <inheritdoc/>
        public override bool IsValid(object? value)
        {
            var dateString = value as string;

            if (string.IsNullOrWhiteSpace(dateString))
            {
                return false;
            }

            var parsed = DateTime.TryParseExact(
                dateString,
                GlobalConstants.DateTimeFormats.DateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal,
                out var parsedDate);

            if (!parsed)
            {
                return false;
            }

            // Phase 1 validation:
            // Uses UTC date comparison with a one-day tolerance buffer to avoid
            // false negatives caused by timezone rollover differences between
            // local development environments and UTC-hosted production servers.
            //
            // Proper timezone-aware validation can be implemented later if needed.
            return parsedDate >= DateTime.UtcNow.Date.AddDays(-1);
        }
    }
}
