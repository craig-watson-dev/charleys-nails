#:project ../Web/CharleysNails.Web/CharleysNails.Web.csproj

// Makes the smaller copies of the images that come with the site. Run it from the repository root
// after adding or changing one, and commit the copies:
//
//     dotnet run tools/resize-images.cs
//
// It covers every blog image and the others listed below, and saves the brand photos as WebP. Images that staff upload get their copies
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

// The brand photos keep their size: at 2x they are shown larger than they are. HeaderBrand.png is
// the original; the site uses its JPEG and WebP copies.
var brand = Path.Combine(images, "Brand");
Save("HeaderBrand.png", "HeaderBrand.webp", SKEncodedImageFormat.Webp);
Save("HeaderBrand.png", "HeaderBrand.jpg", SKEncodedImageFormat.Jpeg);
Save("FooterBrand.jpg", "FooterBrand.webp", SKEncodedImageFormat.Webp);
Save("ErrorBrand404.jpg", "ErrorBrand404.webp", SKEncodedImageFormat.Webp);

void Save(string from, string to, SKEncodedImageFormat format)
{
    using var photo = SKBitmap.Decode(Path.Combine(brand, from));
    using var file = File.Create(Path.Combine(brand, to));
    photo.Encode(file, format, 80);
    Console.WriteLine($"Saved {to}");
}
