// Web/CharleysNails.Web.ViewModels/Common/CustomValidationAttributes/RequiredFileAttribute.cs
namespace CharleysNails.Web.ViewModels.Common.CustomValidationAttributes
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

    /// <summary>
    /// Validates that an uploaded file is provided and contains data.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class RequiredFileAttribute : ValidationAttribute, IClientModelValidator
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RequiredFileAttribute"/> class.
        /// </summary>
        public RequiredFileAttribute()
        {
            this.ErrorMessage = "Please select a file.";
        }

        /// <summary>
        /// Adds client-side validation metadata for the required file validator.
        /// </summary>
        /// <param name="context">
        /// The client model validation context.
        /// </param>
        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes.TryAdd("data-val", "true");

            context.Attributes.TryAdd(
                "data-val-requiredfile",
                this.ErrorMessage ?? string.Empty);
        }

        /// <summary>
        /// Validates that the uploaded file exists and contains data.
        /// </summary>
        /// <param name="value">
        /// The uploaded file value.
        /// </param>
        /// <param name="validationContext">
        /// The validation context.
        /// </param>
        /// <returns>
        /// <see cref="ValidationResult.Success"/> if the file is valid;
        /// otherwise, a validation error result.
        /// </returns>
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value is IFormFile file && file.Length > 0)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(this.ErrorMessage);
        }
    }
}
