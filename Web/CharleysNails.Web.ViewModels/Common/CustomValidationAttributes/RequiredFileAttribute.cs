// CharleysNails.Web.ViewModels/Common/CustomValidationAttributes/RequiredFileAttribute.cs
namespace CharleysNails.Web.ViewModels.Common.CustomValidationAttributes;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

[AttributeUsage(AttributeTargets.Property)]
public class RequiredFileAttribute : ValidationAttribute, IClientModelValidator
{
    public RequiredFileAttribute()
    {
        this.ErrorMessage = "Please select a file.";
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes.TryAdd("data-val", "true");
        context.Attributes.TryAdd("data-val-requiredfile", this.ErrorMessage ?? string.Empty);
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is IFormFile file && file.Length > 0)
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(this.ErrorMessage);
    }
}
