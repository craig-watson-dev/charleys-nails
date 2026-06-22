// Web/CharleysNails.Web.ViewModels/Common/CustomValidationAttributes/ValidateTimeStringAttribute.cs
namespace CharleysNails.Web.ViewModels.Common.CustomValidationAttributes
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;

    using CharleysNails.Data.Common;

    /// <summary>
    /// Validates that a string value contains a valid time
    /// in the expected application time format.
    /// </summary>
    public class ValidateTimeStringAttribute : RequiredAttribute
    {
        /// <inheritdoc/>
        public override bool IsValid(object? value)
        {
            var timeString = value as string;

            if (string.IsNullOrWhiteSpace(timeString))
            {
                return false;
            }

            return DateTime.TryParseExact(
                timeString,
                GlobalConstants.DateTimeFormats.TimeFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal,
                out _);
        }
    }
}
