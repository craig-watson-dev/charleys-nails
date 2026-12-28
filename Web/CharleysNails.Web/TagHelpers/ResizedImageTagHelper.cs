// Web/CharleysNails.Web/TagHelpers/ResizedImageTagHelper.cs

namespace CharleysNails.Web.TagHelpers
{
    using System.Linq;

    using CharleysNails.Web.Helpers;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Razor.TagHelpers;

    /// <summary>
    /// Shows an image from its smaller copies: <c>&lt;img resized-src="@url" sizes="146px"&gt;</c>.
    /// The browser picks one from <c>sizes</c>, the width the image is shown at. An image without
    /// copies is shown as it is. See <see cref="ImageSizes"/>.
    /// </summary>
    [HtmlTargetElement("img", Attributes = "resized-src,sizes")]
    public class ResizedImageTagHelper : TagHelper
    {
        private readonly IWebHostEnvironment environment;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResizedImageTagHelper"/> class.
        /// </summary>
        /// <param name="environment">Gives the folder the images are in.</param>
        public ResizedImageTagHelper(IWebHostEnvironment environment)
        {
            this.environment = environment;
        }

        /// <summary>
        /// Gets or sets the original image's URL.
        /// </summary>
        [HtmlAttributeName("resized-src")]
        public string? ResizedSrc { get; set; }

        /// <inheritdoc/>
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var copies = ImageSizes.Find(this.environment.WebRootPath, this.ResizedSrc);
            if (copies.Count == 0)
            {
                output.Attributes.RemoveAll("sizes");
                output.Attributes.SetAttribute("src", this.ResizedSrc);
                return;
            }

            output.Attributes.SetAttribute("srcset", string.Join(", ", copies.Select(x => $"{x.Url} {x.Width}w")));
            output.Attributes.SetAttribute("src", copies[^1].Url);
        }
    }
}
