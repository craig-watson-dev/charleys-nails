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
                    Content = @"We hear it all the time, stress is the leading factor of disease within the body, and the skin is no different. As our largest organ, it's paramount we learn how to keep damage in check during anxiety-ridden times, especially if your face is the place that's showing signs of stress.

Wrinkles Noticing more fine lines and laxity in your skin? Stress may be impacting you on a hormonal level. Cortisol, the hormone released in response to stress, is the natural enemy of collagen, breaking down the connective tissue that keeps your complexion taut and firm.

But beyond damaging collagen, anxiety can also cause us to hold certain facial expressions, such as furrowing the brow which can eventually cause permanent wrinkling on the forehead and around the eyes.

The Solution: Become mindful of when you are holding facial expressions in moments of stress. Breathe in deeply, and as you exhale, visualize your face being relaxed and smooth. Meditation is also helpful, even if you have just a few moments.

Download a meditation app onto your mobile device so you have no excuse to take a quick beauty bliss moment. Lack of hydration is typically a wrinkle culprit, so make sure you consume at least 8 glasses of pure water each day to prevent dry skin and to eliminate toxins.

For a quick hydration fix, use a serum that contains hyaluronic acid, an ingredient that naturally occurs in your body and holds 1,000 times its weight in water. It even pulls moisture from the air into the skin, instantly hydrating and leaving you with a gorgeous glow.

Under-Eye Bags Tomorrow's to-do list can weigh on your mind, keeping you from getting enough beauty sleep. This can cause fluid to pool below your lower eyelid resulting in a puffy mess in the morning.

Stomach sleepers, bad news: You can expect the puffiness of your under-eye bags to be even worse due to gravity.

The Solution: Get at least eight hours of sleep. Since the light from your smartphone's screen simulates sunlight, shut off any electronic devices an hour before you go to sleep. Use your downtime to enjoy a cup of caffeine-free chamomile tea to help calm and relax you before bed.

If you still wake up with puffy eyes in the morning, hold the back of a cold spoon, pop it in the fridge, up to your under-eye area and massage it from the inner to the outer corner of your eye to jumpstart the fluid's drainage.

Then, apply concealer in an inverted triangle under your eye. The brightness will start slightly below your nostrils and build toward your eye, concealing the puffiness.

In today's world, stress seems inevitable, yet, there are simple solutions that can make all the difference in showing a face that appears to have just returned from a relaxing vacation.
",
                    ImageUrl = "/Images/Blog/SavingStressedSkin.jpg",
                    PublishedOn = publishedOn.AddDays(-45),
                    Slug = "saving-stressed-skin",
                    Title = "Saving Stressed Skin",
                },
                new BlogPost
                {
                    AuthorId = authorId,
                    Content = @"Use non-comedogenic products. Non-comedogenic beauty products are designed not to clog pores which can lead to irritation and blemishes. This is important to remember for sunscreens, but may impact you more if you moisturize often and are prone to acne – especially in the summer. Hot and humid weather leads to sweat which takes a longer time to evaporate off your skin. Combining that with oily products isn't exactly a party for your pores. Go the oil-free or non-comedogenic route to ward off pimples.

Stay moisturized with good clean/organic products. A faithful moisturizing routine can do so many beneficial things for your complexion. Your skin is a barrier that protects you from environmental factors like pollution, bacteria and moisture loss, and keeping it moisturized helps keep that barrier working properly. Dry skin is unhappy, damage-prone skin, so apply a light moisturizer to protect it from summertime drying agents like sunburn, salt and chlorine.

Exfoliate at the right times – and don't overdo it! Not only will it help you maintain a fresh fake tan (when your dead skin cells flake off, the old tan will come off with it), but gentle facial exfoliation will help keep your skin free of clogged pores and create a better canvas for makeup application. However, keep in mind that exfoliation reveals new, sensitive skin that can be more prone to burning in the sun. Reserve your exfoliating habits for the evening (and not right before a special occasion), or for days when you aren't heading straight from the shower to the pool.

Aloe can be your new best friend during the summer. It is a known anti-inflammatory that also provides moisturizing relief. Applying products containing aloe vera after sun exposure will calm and soothe your skin, leaving you far less likely to experience that awful scaly dryness that comes with summer. It's also said to contain antioxidants that can help repair damaged skin and prevent free radicals from doing their undesirable work. Keep an aloe plant in your backyard or even your kitchen and use when needed!

Invest in moisturizers that work on wet skin when best absorbed. Don't skip the after-bathing rehydration! Many brands now make body washes that provide hydration via their oil ingredients with many that you apply even before you towel off.

Buy quality sunscreens. Look beyond the SPF and buy quality sunscreens with safe ingredients. Reapply every hour or so, and if you take a dip in the water, reapply when you get out. Water attracts the sun (like snow), creating a glare that can cause sunburns.",
                    ImageUrl = "/Images/Blog/SummerBeautyTips.jpg",
                    PublishedOn = publishedOn.AddDays(-30),
                    Slug = "summer-beauty-tips",
                    Title = "Summer Beauty Tips",
                },
                new BlogPost
                {
                    AuthorId = authorId,
                    Content = @"To maintain that healthy facial glow, here are some helpful facts about the shelf life for your cosmetic products.

Mascara should be replaced every three months, as its liquid consistency and exposure to air every time it is opened make it more vulnerable to bacteria. Its proximity to your eye area can lead to possible infections. If you end up with conjunctivitis, commonly called ""pink eye"" or any other eye infections, it's best to throw your mascara away immediately! Also, be cautious when sharing your mascara with others; it is not recommended.

Liquid eyeliners present the same concerns as mascaras, so they should be replaced every six months. Pencil eyeliners, however, can last up two years. Sharpen your pencil with each use to keep it fresh and easy to use/apply. Regularly cleaning your sharpener with a discarded toothbrush is a good idea, as well.

Most foundations should last up to one year; however, you should throw away liquid foundations if you notice any change in smell, texture or color. If you're prone to acne, consider replacing your foundation every six months and be sure to wash hands, sponges and brushes much more often.

Because of the liquid consistency of lip-gloss, it will need to be replaced more often than an actual lipstick; every 12 months is recommended. The longevity of concealers depends upon consistency. Liquid concealer should be tossed after one year; however, powder concealer can last up to two years. Non-liquid lipsticks can last up to two years, as well.

If you notice a change in color in your nail polish or even a bad smell, it's time to throw your polish away. Typically, it should last you up to two years. Some brands have expiration dates on the back of the bottle. When making a purchase, check for expiration dates before your purchase to make sure it's not old inventory! If your products do not have expiration dates, use a sharpie to note date of purchase as a freshness guide.

Powder, blush, bronzer or eyeshadow can last for two years, with proper care. And don't forget to clean your brushes often!

Heat destroys the shelf life of your favorite products, so a trick of the trade for desert dwellers is to find a handy little make-up tote and refrigerate your make-up. The bonus of refrigeration is the refreshing coolness during application!",
                    ImageUrl = "/Images/Blog/HowOftenShouldIChange.jpg",
                    PublishedOn = publishedOn.AddDays(-14),
                    Slug = "how-often-should-i-change-my-make-up",
                    Title = "How Often Should I Change My Make-Up?",
                },
                new BlogPost
                {
                    AuthorId = authorId,
                    Content = @"Sun, hot dry air, chlorine and salty water…we sure do torture our hair throughout the summer months. It's no wonder we complain about split ends, oily scalps and dull, lifeless locks. However, with the help of a few essentials, you have a good shot at keeping your hair healthy all summer long.

Trim Your Tresses. Summer seems like the most hassle-free time to grow your hair as you find yourself in messy buns and braids as opposed to a coifed up-do or a sleek blow-out. Yet, it is essential to cut the split ends before they become worse. Desert heat dries everything out – including the shaft of our hair. As hair grows, it continues to split up the shaft causing more damage and the inevitable need to lop off even more than you initially wanted. Book yourself an appointment now, and dust your ends.

Cover Your Coconut. Your hair is like any other part of your body…it needs protection from damaging UV rays. Also, it is a misconception that our hair will protect our scalp from sun damage. To protect your scalp and keep your hair shielded from becoming burnt (yep, that's actually a real thing), use coconut oil. Coconut oil is not only an antioxidant keeping the harmful rays at bay; it also has natural SPF as well. You can lather the oil onto damp hair as a deep conditioner, repairing your hair and protecting your dome, all while lounging in the pool. After all, why not multi-task? Get your pool time in and let the sun's heat work its magic.

Just Say No to Daily Shampooing.  Unless you are washing the coconut out, washing your hair daily is really not recommended. Although seemingly counterintuitive, frequent washing actually increases oil production leading to an even greasier scalp and dry brittle hair – not a good look at all.

Instead go for a dry shampoo which helps to reduce scalp oil without drying out your luscious locks. For the adventurous souls, try this DIY treatment to control oil secretion:

Mix 2-3 tbsp of coconut water with the juice of a lemon. Apply the mixture to your scalp and massage it for 5 minutes before rinsing it with cold water. For best results, do this as a weekly treatment.

Water Thyself.  Like all living things, we need water to exist. It cannot be overstated how imperative it is to drink copious amounts of water, especially during triple-digit mercury readings. The proper amount of water each person needs is different; however, newer research indicates that eight 8-ounce glasses a day are really not enough for proper hydration. A good rule of thumb is to drink enough water to produce nearly colorless urine. Feel good as you get your sip on, knowing water is our #1 defense against lifeless locks.

Regardless of how you tame your mane, the most important factor in achieving healthy summer hair is spending your days thinking happy thoughts, creating a sense of calm and peace within, and inspiring others to do the same.

Cheers to happy, healthy hair!
",
                    ImageUrl = "/Images/Blog/EssentialsForHealthyHair.jpg",
                    PublishedOn = publishedOn.AddDays(-3),
                    Slug = "summer-essentials-for-healthy-hair",
                    Title = "Summer Essentials for Healthy Hair",
                },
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
