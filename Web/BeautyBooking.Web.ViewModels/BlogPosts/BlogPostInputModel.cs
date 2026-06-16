// BeautyBooking.Web.ViewModels/BlogPosts/BlogPostInputModel.cs
using System.ComponentModel.DataAnnotations;
using BeautyBooking.Common;
using BeautyBooking.Web.ViewModels.Common;

namespace BeautyBooking.Web.ViewModels.BlogPosts;

public class BlogPostInputModel : BaseInputModel
{
    [Required]
    [StringLength(GlobalConstants.DataValidations.TitleMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Title,
        MinimumLength = GlobalConstants.DataValidations.TitleMinLength)]
    public string Title { get; set; }

    [Required]
    [StringLength(GlobalConstants.DataValidations.ContentMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Content,
        MinimumLength = GlobalConstants.DataValidations.ContentMinLength)]
    public string Content { get; set; }

    [Required]
    [StringLength(GlobalConstants.DataValidations.NameMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Author,
        MinimumLength = GlobalConstants.DataValidations.NameMinLength)]
    public string Author { get; set; }
}
