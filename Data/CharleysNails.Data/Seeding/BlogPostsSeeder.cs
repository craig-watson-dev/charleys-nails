// Data/CharleysNails.Data/Seeding/BlogPostsSeeder.cs
namespace CharleysNails.Data.Seeding
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;

    using CharleysNails.Data.Common;
    using CharleysNails.Data.Models;
    using CharleysNails.Data.Seeding.Common;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    /// <summary>
    /// Seeds the initial blog posts if none exist in the database.
    /// </summary>
    public class BlogPostsSeeder : ISeeder
    {
        private const string BlogAuthorEmail = "admin@example.com";

        /// <inheritdoc/>
        public async Task SeedAsync(ApplicationDbContext dbContext, IServiceProvider serviceProvider)
        {
            if (dbContext.BlogPosts.Any())
            {
                return;
            }

            var authorId = await dbContext.Users
                .Where(u => u.Email == BlogAuthorEmail)
                .Select(u => u.Id)
                .FirstOrDefaultAsync();

            if (authorId == null)
            {
                throw new InvalidOperationException(
                    "BlogPostsSeeder: seeded blog author account was not found.");
            }

            var timeProvider = serviceProvider.GetService<TimeProvider>() ?? TimeProvider.System;
            var publishedOn = PacificTime.FromUtc(timeProvider.GetUtcNow().UtcDateTime);

            var blogPosts = new BlogPost[]
            {
                new BlogPost
                {
                    AuthorId = authorId,
                    Content = @"A fresh gel manicure can make you feel polished, confident and ready for anything. The shine, strength and chip-resistant finish are some of the biggest reasons gel nails are so popular. However, even the best gel manicure needs a little care if you want it to stay beautiful between appointments. The first rule is simple: be gentle with your nails. Gel polish is durable, but it is not indestructible. Avoid using your nails as tools to open cans, scrape labels or pry at small objects. These little habits can lift the gel from the natural nail and cause peeling earlier than expected.

Hydration is another key to long-lasting nails. Cuticle oil may seem like a small step, but it makes a big difference. Applying oil once or twice a day helps keep the skin around your nails soft and supports flexibility in the natural nail. When nails become dry, they are more likely to split, peel or pull away from the gel. A rich hand cream is also helpful, especially after washing your hands or using sanitizer.

It is also important to protect your manicure from harsh chemicals. Cleaning products, dish soap and even some gardening products can weaken the gel finish over time. Wearing gloves while cleaning or washing dishes is one of the easiest ways to preserve your manicure. Think of it as skincare for your hands and armor for your nails.

If you notice lifting, resist the urge to pick or peel. Peeling gel polish can remove layers of your natural nail, leaving it thin and sensitive. Instead, book a proper removal or repair appointment. Professional removal keeps your nails healthier and helps your next manicure apply more smoothly.

Finally, keep your appointments consistent. Most gel manicures look their best for two to three weeks, depending on nail growth and lifestyle. Waiting too long can create extra stress near the grown-out area, making breaks more likely. With a little daily care, your gel nails can stay glossy, strong and salon-fresh for as long as possible.
",
                    ImageUrl = "/Images/Blog/MakeYourManicureLast.png",
                    PublishedOn = publishedOn.AddDays(-2),
                    Slug = "how-to-make-your-manicure-last-longer",
                    Title = "How To Make Your Manicure Last Longer",
                },
                new BlogPost
                {
                    AuthorId = authorId,
                    Content = @"Your nail shape can completely change the look of your manicure. The same polish colour can appear soft, bold, elegant or dramatic depending on the shape underneath it. Choosing the right shape is not about following one rule; it is about finding the style that fits your hands, lifestyle and personality.

Round nails are a classic choice for anyone who likes a natural, low-maintenance look. They follow the curve of the fingertip and are less likely to catch or break, making them ideal for shorter nails. If you type often, work with your hands or prefer a clean everyday manicure, round nails are easy to wear and always flattering.

Oval nails create a slightly more elongated look. They are soft, feminine and elegant without being too dramatic. This shape works beautifully with nude, blush, French and sheer polish styles. Oval nails can make fingers appear longer, which is why they are a favourite for clients who want a graceful, polished finish.

Square nails have a modern and confident look. They work especially well for medium-length nails and structured gel manicures. A crisp square shape can make bold colours, French tips and nail art look very clean. However, sharp corners may catch more easily, so a soft square shape is often more practical. Soft square gives you the neat edges of a square nail with a little more comfort.

Almond nails are a beautiful choice if you want something stylish and lengthening. The sides taper gently toward a rounded point, creating a delicate, elegant silhouette. Almond nails are perfect for gel overlays, soft ombre designs, chrome finishes and minimalist nail art. They usually need a bit more length to achieve the shape properly.

Coffin or ballerina nails are bold and glamorous. They taper like almond nails but finish with a flat tip. This shape is popular for longer nails and statement designs, but it does require more maintenance.

The best nail shape is the one that makes you feel comfortable and confident. A good nail technician can help recommend a shape based on your natural nail bed, finger shape and daily routine. Sometimes the smallest change in shape is all it takes to make your manicure feel brand new.
",
                    ImageUrl = "/Images/Blog/NailShapeForYourHands.png",
                    PublishedOn = publishedOn.AddDays(-7),
                    Slug = "choosing-the-perfect-nail-shape-for-your-hands",
                    Title = "Choosing The Perfect Nail Shape",
                },
                new BlogPost
                {
                    AuthorId = authorId,
                    Content = @"Choosing between gel polish and regular polish depends on what you want from your manicure. Both can be beautiful, but they suit different lifestyles, budgets and beauty routines. Regular polish is the traditional option. It is easy to apply, easy to remove and perfect if you like changing your nail colour often. If you enjoy matching your nails to an outfit, holiday or mood, regular polish gives you flexibility without a big commitment.

The downside is that regular polish takes longer to fully dry and is more likely to chip within a few days. Even when it feels dry to the touch, it can still smudge or dent if you reach into your bag, put on shoes or go to bed too soon. A good base coat, top coat and a little patience can help, but regular polish generally requires more touch-ups.

Gel polish is designed for longer wear. It cures under a UV or LED lamp, which means it is dry before you leave the salon. The finish is glossy, smooth and more resistant to chips than regular polish. For busy clients, gel is a favourite because it can last around two to three weeks with proper care. It is especially helpful before vacations, events or busy work periods when you want your nails to look done without worrying about them.

Gel polish does require proper removal. This is where many nail problems begin. Picking, peeling or forcing gel off can damage the natural nail. When removed correctly, gel can be part of a healthy nail routine. When removed incorrectly, it can leave nails thin, rough or sensitive.

If your nails are naturally weak or peeling, your technician may suggest extra strengthening options or shorter wear times. If you are taking a break from gel, regular polish or a nourishing manicure can help maintain a neat appearance while your nails recover.

So which one is right for you? Choose regular polish if you love variety and easy removal. Choose gel polish if you want shine, durability and a manicure that keeps up with a busy schedule. Either way, beautiful nails start with healthy nail care, proper prep and a little attention between appointments.
",
                    ImageUrl = "/Images/Blog/GelPolishVsRegularPolish.png",
                    PublishedOn = publishedOn.AddDays(-5),
                    Slug = "gel-polish-vs-regular-polish",
                    Title = "Gel Polish vs. Regular Polish",
                },
                new BlogPost
                {
                    AuthorId = authorId,
                    Content = @"A beautiful manicure does not end when you leave the salon. What you do between appointments plays a big role in how your nails look and feel. With a few simple habits, you can keep your hands soft, your cuticles healthy and your manicure looking fresh longer.

Start with cuticle oil. This is one of the easiest and most overlooked steps in nail care. Your cuticles protect the new nail growth, and when they become dry, they can crack, peel or make the manicure look grown out faster. Massage a drop of oil into each nail once a day, especially before bed. If your hands are very dry, apply hand cream over the oil to seal in moisture.

Be mindful of water exposure. Washing your hands is important, of course, but soaking your nails for long periods can weaken them. Dishes, baths and cleaning can all cause the natural nail to expand and contract. Over time, this can lead to lifting, peeling or breakage. Wearing gloves while washing dishes or cleaning is a small habit that protects both your skin and your manicure.

Avoid picking at polish, gel or skin around the nails. It can be tempting to pull at a tiny lifted edge or a dry piece of skin, but that small moment can create bigger damage. Picking gel can remove natural nail layers, and tearing hangnails can lead to soreness or infection. Keep a small nail file nearby to smooth rough edges and use cuticle nippers only when needed and only on loose skin.

Pay attention to nail length. If your nails grow quickly, they may become unbalanced before your next appointment. Longer nails are more likely to bend or break, especially if the grown-out area creates extra pressure. Booking regular fills, removals or fresh manicures helps prevent damage and keeps your nails looking intentional.

Finally, treat your hands like part of your skincare routine. Sunscreen, moisturizer and gentle exfoliation can keep them looking youthful and healthy. Your nails are a detail, but they are a detail people notice. With a little daily care, your manicure can stay beautiful from appointment to appointment.
",
                    ImageUrl = "/Images/Blog/NailCareBetweenSalonVisits.png",
                    PublishedOn = publishedOn.AddDays(-5),
                    Slug = "nail-care-between-salon-visits",
                    Title = "Nail Care Between Salon Visits",
                },
                new BlogPost
                {
                    AuthorId = authorId,
                    Content = @"Nail trends are fun, but the best ones are the styles that feel fresh without becoming too much for everyday life. If you love beauty but still want your manicure to look polished at work, events and casual days, there are plenty of modern nail trends that stay elegant.

The first is the glazed finish. Soft chrome over a nude, pink or milky base creates a luminous effect that catches the light without looking heavy. It is subtle, clean and flattering on almost every nail shape. The glazed look is perfect if you want something trendy but still timeless.

Micro French tips are another beautiful option. Instead of a thick white tip, this style uses a very fine line at the edge of the nail. It can be done in classic white, soft pink, gold, silver or even a seasonal colour. Micro French manicures look especially pretty on short oval, almond or squoval nails. They give the feeling of a French manicure but with a more delicate modern touch.

Milky nails are also here to stay. This soft, semi-sheer look is clean, feminine and easy to wear. Milky white, milky pink and sheer beige shades make the nails look healthy and refined. They are ideal for weddings, interviews, vacations or anyone who wants a “your nails but better” finish.

For clients who like nail art, minimalist details are a great choice. Tiny dots, fine lines, small flowers, gold accents or one feature nail can add personality without overwhelming the manicure. The key is balance. A little detail on a neutral base often looks more expensive and intentional than a design that tries to do everything at once.

Seasonal colours can also be elegant when chosen carefully. Soft berry, deep red, chocolate brown, sage green, pearl, champagne and navy all feel stylish while staying wearable. A glossy finish gives a classic look, while a matte top coat can make darker shades feel modern.

Trends should make you feel excited, not pressured. The most beautiful manicure is one that fits your style, your hands and your daily life. Elegant nails do not have to be boring; they simply know when to whisper instead of shout.
",
                    ImageUrl = "/Images/Blog/TrendsThatStillLookElegant.png",
                    PublishedOn = publishedOn.AddDays(-5),
                    Slug = "nail-trends-that-still-look-elegant",
                    Title = "Nail Trends That Still Look Elegant",
                },
            };

            await dbContext.BlogPosts.AddRangeAsync(blogPosts);
            await dbContext.SaveChangesAsync();
        }
    }
}
