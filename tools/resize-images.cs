#:project ../Web/CharleysNails.Web/CharleysNails.Web.csproj

// Makes the smaller copies of the images that come with the site. Run it from the repository root
// after adding or changing one, and commit the copies:
//
//     dotnet run tools/resize-images.cs
//
// It covers every blog image and the others listed below. Images that staff upload get their copies
// when they are saved.
using CharleysNails.Web.Helpers;

var images = Path.Combine("Web", "CharleysNails.Web", "wwwroot", "Images");
var files = Directory.GetFiles(Path.Combine(images, "Blog"))
    .Where(x => !x.EndsWith(".webp"))
    .Order()
    .Concat(new[]
    {
        // The home page.
        "ButterflyHeroImage.png",

        // The sample services and salon; see ServicesSeeder and SalonsSeeder.
        "Service/Hero/hero1600-manicure.jpg",
        "Service/Hero/hero1600-gel.jpg",
        "Service/Hero/hero1600-pedicure.jpg",
        "Service/Card/card1200-gelPedicure.jpeg",
        "Service/Hero/hero1600-nailArtSignature.jpg",
    }.Select(x => Path.Combine(images, x)));

foreach (var file in files)
{
    Console.WriteLine($"{(ImageSizes.Create(file) ? "Resized" : "Could not read")} {Path.GetFileName(file)}");
}
