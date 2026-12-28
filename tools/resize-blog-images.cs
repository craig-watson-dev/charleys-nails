#:project ../Web/CharleysNails.Web/CharleysNails.Web.csproj

// Makes the smaller copies of the blog images that come with the site. Run it from the repository
// root after adding or changing a file in wwwroot/Images/Blog, and commit the copies:
//
//     dotnet run tools/resize-blog-images.cs
//
// Images that staff upload get theirs when they are saved.
using CharleysNails.Web.Helpers;

var folder = Path.Combine("Web", "CharleysNails.Web", "wwwroot", "Images", "Blog");
foreach (var image in Directory.GetFiles(folder).Where(x => !x.EndsWith(".webp")).Order())
{
    Console.WriteLine($"{(ImageSizes.Create(image) ? "Resized" : "Could not read")} {Path.GetFileName(image)}");
}
