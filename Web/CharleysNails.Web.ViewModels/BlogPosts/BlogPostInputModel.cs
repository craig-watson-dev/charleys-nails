// CharleysNails.Web.ViewModels/BlogPosts/BlogPostInputModel.cs

namespace CharleysNails.Web.ViewModels.BlogPosts;

using System.ComponentModel.DataAnnotations;

using CharleysNails.Data.Common;
using CharleysNails.Web.ViewModels.Common;

public class BlogPostInputModel : BaseInputModel
{
    [Required]
    [StringLength(
        GlobalConstants.DataValidations.TitleMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Title,
        MinimumLength = GlobalConstants.DataValidations.TitleMinLength)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(
        GlobalConstants.DataValidations.ContentMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Content,
        MinimumLength = GlobalConstants.DataValidations.ContentMinLength)]
    public string Content { get; set; } = string.Empty;

    [Required]
    [StringLength(
        GlobalConstants.DataValidations.NameMaxLength,
        ErrorMessage = GlobalConstants.ErrorMessages.Author,
        MinimumLength = GlobalConstants.DataValidations.NameMinLength)]
    public string Author { get; set; } = string.Empty;
}
