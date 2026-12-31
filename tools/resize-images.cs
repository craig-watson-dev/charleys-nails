#:project ../Web/CharleysNails.Web/CharleysNails.Web.csproj

// Makes the smaller copies of the images that come with the site. Run it from the repository root
// after adding or changing one, and commit the copies:
//
//     dotnet run tools/resize-images.cs
//
// It covers every blog image and the others listed below, and saves the footer
// and error page photos as WebP. Images that staff upload get their copies
// when they are saved.
using CharleysNails.Web.Helpers;
using SkiaSharp;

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

// The brand photos keep their size: at 2x they are shown larger than they are. The header photo is
// not made here: its licensed original is not in the repository.
var brand = Path.Combine(images, "Brand");
Save("FooterBrand.jpg", "FooterBrand.webp");
Save("ErrorBrand404.jpg", "ErrorBrand404.webp");

void Save(string from, string to)
{
    using var photo = SKBitmap.Decode(Path.Combine(brand, from));
    using var file = File.Create(Path.Combine(brand, to));
    photo.Encode(file, SKEncodedImageFormat.Webp, 90);
    Console.WriteLine($"Saved {to}");
}
