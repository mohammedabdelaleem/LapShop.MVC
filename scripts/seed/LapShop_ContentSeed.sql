/* =====================================================================
   LapShop - website content seed (idempotent, additive only)
   ---------------------------------------------------------------------
   Run after LapShop_DemoSeed.sql. Fills the content tables the storefront
   reads but that the catalog seed leaves empty:
     * TbSettings : the single settings row (the app only updates an
                    existing row, so the first one must be inserted here).
     * TbSlider   : five home page slides.
     * TbPages    : Id 1 (About us) and Id 3 (Terms of use). These two ids
                    are hard-coded in _ShopLayout and the SiteFooter view.
     * TbReviews  : customer messages shown on /Review.

   About TbReviews
     The table has no product, rating, date, status or user column. It holds
     contact-form messages (Name, Email, Subject, Message), so star ratings
     and per-product reviews cannot be stored. The rows below are sample
     feedback under the existing "Demo Member" accounts. None of them claims
     a purchase.

   Safety rules
     * Inserts only. No UPDATE / DELETE / TRUNCATE / DDL.
     * Every insert is guarded by NOT EXISTS:
         TbSettings : any row
         TbSlider   : ImageName (whatever its CurrentState, so a slide an
                      admin soft-deleted is not re-created)
         TbPages    : Id
         TbReviews  : Email + Subject
     * One transaction (XACT_ABORT), validated before commit, and refuses any
       database other than LapShop.
     * Image files are NOT copied. slider-*.jpg must be in
       LapShop.MVC/wwwroot/Uploads/Sliders. The database stores the file
       name only; the views add ~/Uploads/<Folder>/.

   Run (from the repository root)
     sqlcmd -S . -E -C -d LapShop -b -i scripts/seed/LapShop_ContentSeed.sql
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;

IF DB_NAME() <> N'LapShop'
BEGIN
    RAISERROR (N'This seed must run against the LapShop database only.', 16, 1);
    RETURN;
END;

DECLARE @AdminId nvarchar(450) =
    (SELECT Id FROM dbo.AspNetUsers WHERE NormalizedEmail = N'ADMIN@LAP-SHOP.COM');
IF @AdminId IS NULL
BEGIN
    RAISERROR (N'Admin account admin@lap-shop.com was not found. Nothing was seeded.', 16, 1);
    RETURN;
END;

DECLARE @Now datetime2 = SYSUTCDATETIME();
DECLARE @Settings int, @Sliders int, @Pages int, @Reviews int;

BEGIN TRANSACTION;

/* ---------------------------------------------------------------- */
/* 1. Site settings (singleton)                                      */
/*    ContactNumber is the number already published on the Contact    */
/*    page. Social links stay NULL: the project has no real accounts, */
/*    and the footer hides empty links. LastBanner stays NULL: the    */
/*    only artwork for it advertises a discount that does not exist.  */
/* ---------------------------------------------------------------- */
INSERT dbo.TbSettings (WebsiteName, WebsiteDescription, ContactNumber, Logo, MiddleBanner)
SELECT N'LapShop',
       N'LapShop is an online laptop store. Browse gaming, business, creator and everyday laptops, compare their specifications and order online.',
       N'+201030632293',
       N'0198abf6-5bcc-78e4-a3c2-da153ebd1cd1.png',
       N'0198a1de-927a-7d27-aeb7-d487aec9b3c1.jpg'
WHERE NOT EXISTS (SELECT 1 FROM dbo.TbSettings);
SET @Settings = @@ROWCOUNT;

/* ---------------------------------------------------------------- */
/* 2. Home page slides. There is no order column: the home page      */
/*    shows them in Id order, so they are inserted in display order. */
/* ---------------------------------------------------------------- */
DECLARE @Slides TABLE (Pos int PRIMARY KEY, Title nvarchar(200) NOT NULL, Description nvarchar(500) NOT NULL, ImageName nvarchar(200) NOT NULL);
INSERT @Slides (Pos, Title, Description, ImageName) VALUES
 (1, N'Unleash Your Potential',
     N'Discover powerful laptops built to handle your toughest tasks, boost productivity, and bring your ideas to life.',
     N'slider-performance.jpg'),
 (2, N'Game Without Limits',
     N'Experience next-level gaming with high-performance laptops designed for speed, stunning graphics, and ultimate gameplay.',
     N'slider-gaming.jpg'),
 (3, N'Work Smarter, Achieve More',
     N'Find the perfect laptop for your workflow, whether you''re studying, working remotely, or building something extraordinary.',
     N'slider-productivity.jpg'),
 (4, N'Upgrade to What''s Next',
     N'Explore the latest laptop technology, modern designs, and innovative features that keep you ahead.',
     N'slider-technology.jpg'),
 (5, N'Your Next Laptop Starts Here',
     N'From everyday essentials to professional powerhouses, discover the right laptop that fits your needs and budget.',
     N'slider-discover.jpg');

INSERT dbo.TbSlider (Title, Description, ImageName, CreatedDate, CreatedBy, CurrentState)
SELECT s.Title, s.Description, s.ImageName, @Now, N'1', 1   -- SliderService also writes CreatedBy = "1"
FROM @Slides s
WHERE NOT EXISTS (SELECT 1 FROM dbo.TbSlider x WHERE x.ImageName = s.ImageName)
ORDER BY s.Pos;
SET @Sliders = @@ROWCOUNT;

/* ---------------------------------------------------------------- */
/* 3. Static pages, with the ids the layout links to                 */
/* ---------------------------------------------------------------- */
SET IDENTITY_INSERT dbo.TbPages ON;

INSERT dbo.TbPages (Id, Title, Description, MetaKeyword, MetaDescription, ImageName, CurrentState, CreatedDate, CreatedBy)
SELECT p.Id, p.Title, p.Description, p.MetaKeyword, p.MetaDescription, NULL, 1, @Now, @AdminId
FROM (VALUES
 (1, N'About us',
  N'<p>LapShop is an online store that sells one thing: laptops. The catalog covers gaming machines, ultrabooks, creator and business laptops, everyday models and Chromebooks.</p>
<h2 class="h5">What you can do here</h2>
<ul>
<li><strong>Browse by brand.</strong> The catalog includes Dell, Alienware, ASUS ROG, HP and Huawei.</li>
<li><strong>Compare specifications.</strong> Each product page lists the processor, memory, storage, screen and operating system in the same layout.</li>
<li><strong>See related laptops.</strong> Product pages suggest models from the same brand in a similar price range.</li>
<li><strong>Follow your orders.</strong> Sign in to keep a cart, place an order and check its status under My orders.</li>
</ul>
<h2 class="h5">Not sure which laptop fits?</h2>
<p>Start with what you will use it for. Gaming laptops put graphics first, ultrabooks are lighter to carry, and Chromebooks suit web-based work. If you still have a question, send it from the <a href="/Page/ContactUs">Contact page</a>.</p>',
  N'LapShop, laptops, laptop store, gaming laptops, ultrabooks',
  N'What LapShop sells and how to browse, compare and order laptops.'),
 (3, N'Terms of use',
  N'<p>These terms describe how the LapShop website works. By using the site you agree to them.</p>
<h2 class="h5">Your account</h2>
<p>You need an account to use the cart and place an order. Keep your password private and make sure your contact and address details are correct.</p>
<h2 class="h5">Products and prices</h2>
<p>Prices are shown in US dollars. Specifications and photos describe each model as listed. Check the product page before you order.</p>
<h2 class="h5">Orders and payment</h2>
<p>A new order is saved as <strong>Pending</strong>. It is approved only after payment is confirmed. Payment takes place on Stripe''s checkout page, and LapShop does not store card details.</p>
<h2 class="h5">Messages you send</h2>
<p>The name, subject and message you send from the Contact page are shown publicly on the <a href="/Review">Customer messages</a> page. Do not include private information.</p>
<h2 class="h5">Questions</h2>
<p>If something here is unclear, use the <a href="/Page/ContactUs">Contact page</a>.</p>',
  N'LapShop, terms of use, orders, payment, accounts',
  N'How accounts, prices, orders, payment and customer messages work on LapShop.')
) AS p (Id, Title, Description, MetaKeyword, MetaDescription)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TbPages x WHERE x.Id = p.Id);
SET @Pages = @@ROWCOUNT;

SET IDENTITY_INSERT dbo.TbPages OFF;

/* ---------------------------------------------------------------- */
/* 4. Customer messages. One per existing Member account; the name    */
/*    follows the "Demo Member N" form already used on demo orders.   */
/* ---------------------------------------------------------------- */
DECLARE @Messages TABLE (N int PRIMARY KEY, Subject nvarchar(300) NOT NULL, Message nvarchar(1000) NOT NULL);
INSERT @Messages (N, Subject, Message) VALUES
 (1,  N'Dell XPS 13 9315 is on my shortlist',
      N'At 1.17 kg with a 13.4-inch FHD+ screen, this looks like the right size for travel. The 8 GB of memory is the one thing holding me back. I would like to see a 16 GB version of the same model listed.'),
 (2,  N'Comparing the Dell G15 models was easy',
      N'I was choosing between the G15 5520 and the G15 5530. Every product page uses the same specification table, so I could see the difference in processor and graphics card within a minute.'),
 (3,  N'ASUS ROG Zephyrus G14: good balance, needs more photos',
      N'A Ryzen 9, a 120Hz QHD+ screen and only 1.72 kg is a strong combination for a gaming laptop. My complaint is that the page has a single photo. I would like to see the ports and the keyboard before deciding.'),
 (4,  N'Please add filters',
      N'The laptop list is clear, but scrolling through all of it takes a while. Filters for price, screen size and memory would help a lot.'),
 (5,  N'Dell XPS 17 9730 for photo editing',
      N'The 17-inch UHD+ touch screen and 32 GB of memory are what I look for in an editing machine. It is not a light laptop at 2.44 kg, and it is near the top of the price range, so it makes sense mainly if you work on it every day.'),
 (6,  N'Chromebook 3110: know what you are getting',
      N'With 4 GB of memory and 32 GB of storage, this one is for web apps, email and schoolwork. For that it is a sensible budget choice. For anything heavier, look at the Inspiron models instead.'),
 (7,  N'Alienware m18 R2 belongs on a desk',
      N'The specifications are impressive, but it has an 18-inch screen and weighs just over 4 kg. I liked that the description of the hardware is straightforward. I will probably go for something smaller.'),
 (8,  N'More brands, please',
      N'Good choice of Dell and Alienware. I was hoping to find Lenovo and Acer too.'),
 (9,  N'Dark mode works well',
      N'Simple, clean site, and dark mode is easy on the eyes in the evening.'),
 (10, N'Clear label on the refurbished Alienware 15 R4',
      N'The page says "Certified Refurbished" in the product name, so there is no surprise later. It is an older model with a GTX 1070 and it is heavy, but it has both an SSD and a hard drive for storage.');

INSERT dbo.TbReviews (Name, Email, Subject, Message)
SELECT CONCAT(N'Demo Member ', m.N), u.Email, m.Subject, m.Message
FROM @Messages m
JOIN dbo.AspNetUsers u ON u.NormalizedEmail = CONCAT(N'MEMBER', m.N, N'@LAP-SHOP.COM')
WHERE NOT EXISTS (SELECT 1 FROM dbo.TbReviews r WHERE r.Email = u.Email AND r.Subject = m.Subject)
ORDER BY m.N;
SET @Reviews = @@ROWCOUNT;

/* ---------------------------------------------------------------- */
/* 5. Validate, then commit                                          */
/* ---------------------------------------------------------------- */
IF (SELECT COUNT(*) FROM dbo.TbSettings) <> 1
   OR EXISTS (SELECT 1 FROM @Slides s WHERE (SELECT COUNT(*) FROM dbo.TbSlider x WHERE x.ImageName = s.ImageName) <> 1)
   OR (SELECT COUNT(*) FROM dbo.TbPages WHERE Id IN (1, 3)) <> 2
   OR EXISTS (SELECT 1 FROM dbo.TbReviews GROUP BY Email, Subject HAVING COUNT(*) > 1)
BEGIN
    ROLLBACK TRANSACTION;
    RAISERROR (N'Validation failed. Nothing was seeded.', 16, 1);
    RETURN;
END;

COMMIT TRANSACTION;

SELECT @Settings AS SettingsInserted, @Sliders AS SlidersInserted, @Pages AS PagesInserted, @Reviews AS ReviewsInserted;
