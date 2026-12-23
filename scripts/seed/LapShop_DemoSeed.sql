/* =====================================================================
   LapShop - demo catalog seed (idempotent, additive only)
   ---------------------------------------------------------------------
   What it does
     * Adds brand categories, item types and operating systems that the
       product catalog needs (TbItems has NOT NULL foreign keys to all three).
     * Adds 31 laptop products with specifications from the existing
       TbItems columns.
     * Adds gallery rows in TbItemImages (one IsDefault = 1 per product).

   Safety rules
     * Inserts only. No UPDATE / DELETE / TRUNCATE / DDL.
     * Every insert is guarded by NOT EXISTS on a natural key:
         TbCategories.CategoryName, TbItemTypes.ItemTypeName, TbOs.OsName,
         TbItems.ItemName.
       Rows are matched whatever their CurrentState, so a product that an
       admin soft-deleted is NOT re-created on the next run.
     * Gallery rows are only added to a seeded product that has no image
       rows yet, so changes made later in the admin UI are never overridden.
     * Runs in one transaction (XACT_ABORT) and refuses any database other
       than LapShop.
     * Image files are NOT copied by this script. They must already be in
       LapShop.MVC/wwwroot/Uploads/Items and /Categories (they are: the
       same files as C:\Users\<you>\Downloads\Uploads\LAPSHOP). The
       database stores the file name only; views build ~/Uploads/<Folder>/<name>.

   Run
     sqlcmd -S . -E -C -d LapShop -b -i scripts/seed/LapShop_DemoSeed.sql
   ===================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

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

BEGIN TRANSACTION;

/* ---------------------------------------------------------------- */
/* 1. Categories (the app uses categories as brands; images come     */
/*    from wwwroot/Uploads/Categories)                                */
/* ---------------------------------------------------------------- */
DECLARE @Categories TABLE (CategoryName nvarchar(100) NOT NULL, ImageName nvarchar(200) NOT NULL);
INSERT @Categories (CategoryName, ImageName) VALUES
 (N'Alienware', N'01992e00-28f9-7ed1-b353-65dbc19fb776.jpeg'),
 (N'Dell',      N'0198a017-cd58-705c-9bf7-09efe2a4c38d.jpeg'),
 (N'ASUS ROG',  N'01992e00-4ee3-79cf-8bcc-7ddf56692ab8.jpeg'),
 (N'HP',        N'0198d50f-e035-77bf-8def-b4860326f1e3.jpeg'),
 (N'Huawei',    N'0198d513-223c-73ad-800a-59b2bfc445a9.jpeg');

-- ShowInHomePage = 1 is required: CategoryService.GetAllInShortAsync (used by the
-- admin item form drop-down and the home page) only returns categories with it set.
INSERT dbo.TbCategories (CategoryName, CreatedBy, CreatedDate, CurrentState, ImageName, ShowInHomePage)
SELECT c.CategoryName, @AdminId, @Now, 1, c.ImageName, 1
FROM @Categories c
WHERE NOT EXISTS (SELECT 1 FROM dbo.TbCategories t WHERE t.CategoryName = c.CategoryName);
PRINT CONCAT(N'Categories added: ', @@ROWCOUNT);

/* ---------------------------------------------------------------- */
/* 2. Item types                                                     */
/* ---------------------------------------------------------------- */
DECLARE @Types TABLE (ItemTypeName nvarchar(100) NOT NULL);
INSERT @Types VALUES (N'Gaming'), (N'Ultrabook'), (N'Creator'), (N'Business'), (N'Everyday'), (N'Chromebook');

INSERT dbo.TbItemTypes (ItemTypeName, ImageName, CurrentState, CreatedDate, CreatedBy)
SELECT t.ItemTypeName, N'', 1, @Now, @AdminId
FROM @Types t
WHERE NOT EXISTS (SELECT 1 FROM dbo.TbItemTypes x WHERE x.ItemTypeName = t.ItemTypeName);
PRINT CONCAT(N'Item types added: ', @@ROWCOUNT);

/* ---------------------------------------------------------------- */
/* 3. Operating systems                                              */
/* ---------------------------------------------------------------- */
DECLARE @Os TABLE (OsName nvarchar(100) NOT NULL);
INSERT @Os VALUES (N'Windows 11 Home'), (N'Windows 11 Pro'), (N'ChromeOS');

INSERT dbo.TbOs (OsName, ImageName, ShowInHomePage, CurrentState, CreatedDate, CreatedBy)
SELECT o.OsName, N'', 0, 1, @Now, @AdminId
FROM @Os o
WHERE NOT EXISTS (SELECT 1 FROM dbo.TbOs x WHERE x.OsName = o.OsName);
PRINT CONCAT(N'Operating systems added: ', @@ROWCOUNT);

/* ---------------------------------------------------------------- */
/* 4. Products                                                       */
/* ---------------------------------------------------------------- */
DECLARE @Items TABLE (
    Ord int NOT NULL, ItemName nvarchar(100) NOT NULL, Category nvarchar(100) NOT NULL,
    ItemType nvarchar(100) NOT NULL, Os nvarchar(100) NOT NULL,
    SalesPrice decimal(18,2) NOT NULL, PurchasePrice decimal(18,2) NOT NULL,
    Processor nvarchar(100), Gpu nvarchar(100), RamSize int NOT NULL, HardDisk nvarchar(100),
    ScreenSize nvarchar(50), ScreenReslution nvarchar(100), Weight nvarchar(50),
    Description nvarchar(500), MainImage nvarchar(200) NOT NULL);

INSERT @Items VALUES
-- Alienware ---------------------------------------------------------------
( 1, N'Alienware x17 R2', N'Alienware', N'Gaming', N'Windows 11 Home', 3199, 2690,
  N'Intel Core i9-12900HK (14 cores, up to 5.0 GHz)', N'NVIDIA GeForce RTX 3080 Ti 16GB GDDR6', 32, N'1TB PCIe NVMe SSD',
  N'17.3"', N'1920 x 1080 FHD, 360Hz', N'3.06 kg',
  N'Thin 17-inch flagship with a 360Hz FHD panel, Alienware Cryo-tech cooling and a per-key RGB CherryMX ultra-low-profile keyboard. Built for competitive esports and high-refresh AAA gaming.',
  N'019847d5-e5d1-702b-96d4-fed339ff5a73.jpg'),
( 2, N'Alienware m17 R5 AMD Advantage', N'Alienware', N'Gaming', N'Windows 11 Home', 2499, 2080,
  N'AMD Ryzen 9 6900HX (8 cores, up to 4.9 GHz)', N'AMD Radeon RX 6850M XT 12GB GDDR6', 32, N'1TB PCIe NVMe SSD',
  N'17.3"', N'2560 x 1440 QHD, 240Hz', N'3.40 kg',
  N'All-AMD 17-inch gaming laptop with SmartAccess Memory, a QHD 240Hz display and Dark Side of the Moon finish. Plenty of headroom for 1440p gaming and streaming.',
  N'01992dfe-2f86-7c95-aaff-b1cf3f864bdc.jpg'),
( 3, N'Alienware m16 R1', N'Alienware', N'Gaming', N'Windows 11 Home', 1799, 1490,
  N'Intel Core i7-13700HX (16 cores, up to 5.0 GHz)', N'NVIDIA GeForce RTX 4060 8GB GDDR6', 16, N'1TB M.2 PCIe NVMe SSD',
  N'16"', N'2560 x 1600 QHD+, 240Hz', N'3.25 kg',
  N'16-inch QHD+ gaming laptop with 16GB (2 x 8GB) DDR5-4800 memory, quad-fan Cryo-tech cooling with a vapor chamber, and a 12-month McAfee LiveSafe subscription.',
  N'019928f4-9bd0-7620-9e0f-cefd4d0ed69b.jpg'),
( 4, N'Alienware x15 R2 Lunar Silver', N'Alienware', N'Gaming', N'Windows 11 Home', 2199, 1830,
  N'Intel Core i7-12700H (14 cores, up to 4.7 GHz)', N'NVIDIA GeForce RTX 3070 Ti 8GB GDDR6', 16, N'512GB PCIe NVMe SSD',
  N'15.6"', N'2560 x 1440 QHD, 240Hz', N'2.27 kg',
  N'One of the thinnest Alienware laptops, in Lunar Silver with the signature rear thermal shelf and lighting ring. A portable machine that still runs modern games at QHD.',
  N'019928f4-0386-7e6a-ba49-0ac5f4c7cc48.jpg'),
( 5, N'Alienware x16 R2', N'Alienware', N'Gaming', N'Windows 11 Home', 2599, 2160,
  N'Intel Core Ultra 9 185H (16 cores, up to 5.1 GHz)', N'NVIDIA GeForce RTX 4070 8GB GDDR6', 32, N'1TB PCIe Gen4 NVMe SSD',
  N'16"', N'2560 x 1600 QHD+, 240Hz', N'2.72 kg',
  N'Premium 16-inch gaming laptop with Intel Core Ultra, a 240Hz QHD+ panel, an aluminium chassis and an AlienFX lighting strip.',
  N'019953c8-911d-7f77-913a-977c12829467.jpg'),
( 6, N'Alienware x14 R2', N'Alienware', N'Gaming', N'Windows 11 Home', 1749, 1450,
  N'Intel Core i7-13620H (10 cores, up to 4.9 GHz)', N'NVIDIA GeForce RTX 4060 8GB GDDR6', 16, N'1TB PCIe NVMe SSD',
  N'14"', N'2560 x 1600 QHD+, 165Hz', N'1.83 kg',
  N'Compact 14-inch gaming laptop with an illuminated touchpad, a 165Hz QHD+ G-SYNC display and a thin aluminium build that fits in a backpack.',
  N'0198d566-fb08-71c9-a2df-6538f547668d.jpeg'),
( 7, N'Alienware m18 R2', N'Alienware', N'Gaming', N'Windows 11 Home', 3099, 2610,
  N'Intel Core i9-14900HX (24 cores, up to 5.8 GHz)', N'NVIDIA GeForce RTX 4080 12GB GDDR6', 32, N'2TB PCIe NVMe SSD',
  N'18"', N'2560 x 1600 QHD+, 165Hz', N'4.04 kg',
  N'18-inch desktop-replacement gaming laptop with a full-size keyboard and number pad, top-tier HX processor and RTX 4080 graphics.',
  N'01988f51-06d5-7046-85a2-2717d4933967.jpeg'),
( 8, N'Alienware m15 R7', N'Alienware', N'Gaming', N'Windows 11 Home', 1499, 1240,
  N'Intel Core i7-12700H (14 cores, up to 4.7 GHz)', N'NVIDIA GeForce RTX 3060 6GB GDDR6', 16, N'512GB PCIe NVMe SSD',
  N'15.6"', N'1920 x 1080 FHD, 360Hz', N'2.69 kg',
  N'15-inch gaming laptop with a 360Hz FHD display, DDR5 memory and Alienware Command Center for performance and lighting control.',
  N'01988f51-7535-7162-a401-0e05f4c30f75.jpeg'),
( 9, N'Alienware 15 R4 (Certified Refurbished)', N'Alienware', N'Gaming', N'Windows 11 Home', 899, 690,
  N'Intel Core i7-8750H (6 cores, up to 4.1 GHz)', N'NVIDIA GeForce GTX 1070 8GB GDDR5', 16, N'512GB SSD + 1TB HDD',
  N'15.6"', N'1920 x 1080 FHD', N'3.49 kg',
  N'Certified refurbished classic Alienware 15 with the illuminated TactX keyboard and touchpad. Inspected, cleaned and tested, with a 90-day warranty. Good value for 1080p gaming.',
  N'01992dff-642d-7746-82a4-5dc10dd7a472.jpg'),
(10, N'Alienware m15 R6 Lunar Light', N'Alienware', N'Gaming', N'Windows 11 Home', 1699, 1410,
  N'Intel Core i7-11800H (8 cores, up to 4.6 GHz)', N'NVIDIA GeForce RTX 3070 8GB GDDR6', 16, N'1TB PCIe NVMe SSD',
  N'15.6"', N'2560 x 1440 QHD, 240Hz', N'2.69 kg',
  N'Lunar Light chassis with the rear tron-style lighting ring, a QHD 240Hz display and RTX 3070 graphics.',
  N'01992dfd-26bc-7ece-b1c4-c62dadc083a3.jpeg'),
-- Dell XPS ----------------------------------------------------------------
(11, N'Dell XPS 13 9345 Snapdragon X Elite', N'Dell', N'Ultrabook', N'Windows 11 Home', 1299, 1080,
  N'Qualcomm Snapdragon X Elite X1E-80-100 (12 cores)', N'Qualcomm Adreno GPU', 16, N'512GB PCIe NVMe SSD',
  N'13.4"', N'1920 x 1200 FHD+, 120Hz', N'1.19 kg',
  N'Copilot+ PC with an NPU for on-device AI, all-day battery life, a capacitive function row and a quad-speaker design (tweeter + woofer). Weighs 1.19 kg.',
  N'0198dab0-5fb4-7f59-8f33-56b2c20e9369.jpg'),
(12, N'Dell XPS 13 9315', N'Dell', N'Ultrabook', N'Windows 11 Home', 899, 740,
  N'Intel Core i5-1230U (10 cores, up to 4.4 GHz)', N'Intel Iris Xe Graphics', 8, N'512GB PCIe NVMe SSD',
  N'13.4"', N'1920 x 1200 FHD+', N'1.17 kg',
  N'Fanless-feel, silent 13-inch ultrabook with a CNC aluminium chassis and a 16:10 InfinityEdge display. A good everyday carry for students and travellers.',
  N'01992dfd-26ba-72fd-881c-ca1e34f7e39d.jpeg'),
(13, N'Dell XPS 15 9530', N'Dell', N'Creator', N'Windows 11 Home', 1899, 1580,
  N'Intel Core i7-13700H (14 cores, up to 5.0 GHz)', N'NVIDIA GeForce RTX 4050 6GB GDDR6', 16, N'1TB PCIe NVMe SSD',
  N'15.6"', N'1920 x 1200 FHD+', N'1.86 kg',
  N'Creator-class 15-inch laptop with a 16:10 InfinityEdge display, studio-quality speakers and RTX graphics for photo and video editing.',
  N'0199412a-19a6-786e-b4b1-1d44eb12f373.jpeg'),
(14, N'Dell XPS 17 9730', N'Dell', N'Creator', N'Windows 11 Pro', 2999, 2510,
  N'Intel Core i9-13900H (14 cores, up to 5.4 GHz)', N'NVIDIA GeForce RTX 4070 8GB GDDR6', 32, N'1TB PCIe NVMe SSD',
  N'17"', N'3840 x 2400 UHD+ touch', N'2.44 kg',
  N'The largest XPS: a 17-inch UHD+ touch display, a carbon-fibre palm rest and RTX 4070 graphics for demanding creative workloads.',
  N'01995cff-b2a2-73bf-acd6-5a61ad374c07.jpeg'),
(15, N'Dell XPS 14 9440', N'Dell', N'Creator', N'Windows 11 Home', 2199, 1840,
  N'Intel Core Ultra 7 155H (16 cores, up to 4.8 GHz)', N'NVIDIA GeForce RTX 4050 6GB GDDR6', 32, N'1TB PCIe NVMe SSD',
  N'14.5"', N'3200 x 2000 3.2K OLED touch', N'1.69 kg',
  N'Graphite XPS with a seamless glass touchpad, a 3.2K OLED touch display and Intel Core Ultra with a built-in NPU.',
  N'01992dff-88bd-7c8b-b9e7-90d4302dde24.jpeg'),
(16, N'Dell XPS 15 9520', N'Dell', N'Creator', N'Windows 11 Home', 1449, 1200,
  N'Intel Core i7-12700H (14 cores, up to 4.7 GHz)', N'NVIDIA GeForce RTX 3050 Ti 4GB GDDR6', 16, N'512GB PCIe NVMe SSD',
  N'15.6"', N'1920 x 1200 FHD+', N'1.92 kg',
  N'Previous-generation XPS 15 at a lower price, with a 16:10 display, a large glass touchpad and dedicated RTX graphics.',
  N'01994e26-b5ca-77ad-a476-b11c7cd02fff.jpeg'),
-- Dell G-series -----------------------------------------------------------
(17, N'Dell G16 7630 Gaming Laptop', N'Dell', N'Gaming', N'Windows 11 Home', 1499, 1240,
  N'Intel Core i7-13650HX (14 cores, up to 4.9 GHz)', N'NVIDIA GeForce RTX 4060 8GB GDDR6', 16, N'1TB PCIe NVMe SSD',
  N'16"', N'2560 x 1600 QHD+, 165Hz', N'2.81 kg',
  N'16-inch QHD+ (2560 x 1600) 165Hz, 3ms display with ComfortView Plus, NVIDIA G-SYNC + DDS and 100% sRGB. Alienware-inspired thermals at a G-series price.',
  N'0198dab0-5fb6-7e8f-bf7c-97dc13098dfc.jpg'),
(18, N'Dell G16 7630 Quantum White', N'Dell', N'Gaming', N'Windows 11 Home', 1899, 1580,
  N'Intel Core i9-13900HX (24 cores, up to 5.4 GHz)', N'NVIDIA GeForce RTX 4070 8GB GDDR6', 32, N'1TB PCIe NVMe SSD',
  N'16"', N'2560 x 1600 QHD+, 240Hz', N'2.81 kg',
  N'Top configuration of the G16 in the Quantum White finish with Clear Mint accents, i9 HX processor and RTX 4070 graphics.',
  N'019847ae-ac7c-739e-bf49-c9bef177ece9.jpeg'),
(19, N'Dell G15 5530 Gaming Laptop', N'Dell', N'Gaming', N'Windows 11 Home', 1199, 990,
  N'Intel Core i7-13650HX (14 cores, up to 4.9 GHz)', N'NVIDIA GeForce RTX 4050 6GB GDDR6', 16, N'1TB PCIe NVMe SSD',
  N'15.6"', N'1920 x 1080 FHD, 165Hz', N'2.81 kg',
  N'15-inch gaming laptop with a 165Hz FHD display, an orange-backlit keyboard with Game Shift key and DDR5 memory.',
  N'019953cb-ae68-7b65-8801-264361f41621.jpg'),
(20, N'Dell G15 5520 Gaming Laptop', N'Dell', N'Gaming', N'Windows 11 Home', 1099, 900,
  N'Intel Core i7-12700H (14 cores, up to 4.7 GHz)', N'NVIDIA GeForce RTX 3060 6GB GDDR6', 16, N'512GB PCIe NVMe SSD',
  N'15.6"', N'1920 x 1080 FHD, 165Hz', N'2.81 kg',
  N'Balanced 1080p gaming laptop with RTX 3060 graphics, a 165Hz panel and Alienware Command Center.',
  N'01992866-4db7-7798-bdd7-2b1ee358f68e.jpeg'),
(21, N'Dell G15 5511 Gaming Laptop', N'Dell', N'Gaming', N'Windows 11 Home', 799, 650,
  N'Intel Core i5-11400H (6 cores, up to 4.5 GHz)', N'NVIDIA GeForce RTX 3050 4GB GDDR6', 8, N'512GB PCIe NVMe SSD',
  N'15.6"', N'1920 x 1080 FHD, 120Hz', N'2.44 kg',
  N'Entry-level gaming laptop for esports titles and study, with RTX 3050 graphics and a 120Hz FHD display.',
  N'019928f4-f50d-7884-ada3-f4a7ec5fe691.jpeg'),
(22, N'Dell G15 5535 AMD Gaming Laptop', N'Dell', N'Gaming', N'Windows 11 Home', 1299, 1080,
  N'AMD Ryzen 7 7840HS (8 cores, up to 5.1 GHz)', N'NVIDIA GeForce RTX 4060 8GB GDDR6', 16, N'1TB PCIe NVMe SSD',
  N'15.6"', N'1920 x 1080 FHD, 165Hz', N'2.65 kg',
  N'AMD Ryzen 7000-series G15 with RTX 4060 graphics and a 165Hz FHD display.',
  N'01995cff-b2a4-7d43-9f6d-ef8ed6637e3a.jpeg'),
-- Dell Inspiron / Latitude / Chromebook -----------------------------------
(23, N'Dell Inspiron 14 7440 2-in-1', N'Dell', N'Everyday', N'Windows 11 Home', 699, 570,
  N'Intel Core 5 120U (10 cores, up to 5.0 GHz)', N'Intel Graphics', 8, N'512GB PCIe NVMe SSD',
  N'14"', N'1920 x 1200 FHD+ touch', N'1.58 kg',
  N'Convertible 14-inch laptop with a 360-degree hinge and touch display, for notes, streaming and everyday work.',
  N'01995cff-b29a-71e2-bf24-20080b5e6c6b.jpeg'),
(24, N'Dell Inspiron 16 5630', N'Dell', N'Everyday', N'Windows 11 Home', 849, 700,
  N'Intel Core i7-1360P (12 cores, up to 5.0 GHz)', N'Intel Iris Xe Graphics', 16, N'1TB PCIe NVMe SSD',
  N'16"', N'1920 x 1200 FHD+', N'1.87 kg',
  N'Large-screen everyday laptop with an aluminium lid, a 16:10 display and a full-size keyboard with number pad.',
  N'01992dff-88bf-70e4-bd60-408208ac5b4b.jpeg'),
(25, N'Dell Latitude 3140 Education Laptop', N'Dell', N'Business', N'Windows 11 Pro', 529, 430,
  N'Intel Processor N200 (4 cores, up to 3.7 GHz)', N'Intel UHD Graphics', 8, N'256GB PCIe NVMe SSD',
  N'11.6"', N'1366 x 768 HD', N'1.36 kg',
  N'Rugged classroom laptop with rubberised bumpers, a spill-resistant keyboard and long battery life.',
  N'0198daa4-a377-7e8e-8ac1-61b9d63dad77.jpeg'),
(26, N'Dell Latitude 7440', N'Dell', N'Business', N'Windows 11 Pro', 1649, 1370,
  N'Intel Core i7-1365U vPro (10 cores, up to 5.2 GHz)', N'Intel Iris Xe Graphics', 16, N'512GB PCIe NVMe SSD',
  N'14"', N'1920 x 1200 FHD+', N'1.32 kg',
  N'Premium business laptop with vPro manageability, a privacy shutter, Wi-Fi 6E and enterprise-grade security.',
  N'01992e01-cdc2-7ea4-9280-4d28e1028ecc.jpeg'),
(27, N'Dell Chromebook 3110', N'Dell', N'Chromebook', N'ChromeOS', 279, 220,
  N'Intel Celeron N4500 (2 cores, up to 2.8 GHz)', N'Intel UHD Graphics', 4, N'32GB eMMC',
  N'11.6"', N'1366 x 768 HD', N'1.29 kg',
  N'Durable, affordable Chromebook for school, with fast boot, automatic updates and Google apps built in.',
  N'0198dab0-5fb9-7214-ae74-4f4e61dc4ede.jpg'),
-- ASUS ROG -----------------------------------------------------------------
(28, N'ASUS ROG Strix SCAR 17 G733', N'ASUS ROG', N'Gaming', N'Windows 11 Home', 2399, 1990,
  N'AMD Ryzen 9 5900HX (8 cores, up to 4.6 GHz)', N'NVIDIA GeForce RTX 3080 16GB GDDR6', 32, N'1TB PCIe NVMe SSD',
  N'17.3"', N'1920 x 1080 FHD, 360Hz', N'2.70 kg',
  N'Esports-focused 17-inch ROG laptop with a 360Hz panel, an RGB light bar and optical-mechanical keys.',
  N'01988f56-d9ba-79e6-a00a-f719973d62c4.png'),
(29, N'ASUS ROG Zephyrus G14 GA402', N'ASUS ROG', N'Gaming', N'Windows 11 Home', 1599, 1320,
  N'AMD Ryzen 9 6900HS (8 cores, up to 4.9 GHz)', N'AMD Radeon RX 6800S 8GB GDDR6', 16, N'1TB PCIe NVMe SSD',
  N'14"', N'2560 x 1600 QHD+, 120Hz', N'1.72 kg',
  N'Compact 14-inch gaming laptop with an all-AMD platform and a 16:10 QHD+ 120Hz display.',
  N'019953c6-6a61-7f47-99db-d7c5b5e12bcb.jpg'),
-- HP -----------------------------------------------------------------------
(30, N'HP 17-cn3000 Laptop', N'HP', N'Everyday', N'Windows 11 Home', 749, 610,
  N'Intel Core i5-1335U (10 cores, up to 4.6 GHz)', N'Intel Iris Xe Graphics', 16, N'512GB PCIe NVMe SSD',
  N'17.3"', N'1920 x 1080 FHD', N'2.10 kg',
  N'Big-screen 17.3-inch FHD laptop for home and office, with a full keyboard, number pad and fast-charge battery.',
  N'0198aefa-000e-7395-ad78-548584934c1c.jpeg'),
-- Huawei -------------------------------------------------------------------
(31, N'HUAWEI MateBook X Pro', N'Huawei', N'Ultrabook', N'Windows 11 Home', 1499, 1240,
  N'Intel Core i7-1165G7 (4 cores, up to 4.7 GHz)', N'Intel Iris Xe Graphics', 16, N'1TB PCIe NVMe SSD',
  N'13.9"', N'3000 x 2000 3K touch', N'1.33 kg',
  N'Slim metal ultrabook with a 3K 3:2 FullView touch display and a 91% screen-to-body ratio.',
  N'0198d560-cab8-7256-9da1-e17029f6f04d.jpeg');

-- Fail fast if a lookup row is missing (would otherwise violate an FK).
IF EXISTS (SELECT 1 FROM @Items i
           WHERE NOT EXISTS (SELECT 1 FROM dbo.TbCategories c WHERE c.CategoryName = i.Category)
              OR NOT EXISTS (SELECT 1 FROM dbo.TbItemTypes  t WHERE t.ItemTypeName = i.ItemType)
              OR NOT EXISTS (SELECT 1 FROM dbo.TbOs         o WHERE o.OsName       = i.Os))
    THROW 50001, N'A category, item type or OS referenced by the catalog is missing.', 1;

INSERT dbo.TbItems (ItemName, SalesPrice, PurchasePrice, CategoryId, ImageName, CreatedDate, CreatedBy,
                    CurrentState, Description, Gpu, HardDisk, ItemTypeId, Processor, RamSize,
                    ScreenReslution, ScreenSize, Weight, OsId)
SELECT i.ItemName, i.SalesPrice, i.PurchasePrice,
       (SELECT MIN(Id) FROM dbo.TbCategories WHERE CategoryName = i.Category),
       i.MainImage,
       DATEADD(HOUR, -i.Ord * 6, @Now),       -- staggered so "newest first" lists vary
       @AdminId, 1, i.Description, i.Gpu, i.HardDisk,
       (SELECT MIN(Id) FROM dbo.TbItemTypes WHERE ItemTypeName = i.ItemType),
       i.Processor, i.RamSize, i.ScreenReslution, i.ScreenSize, i.Weight,
       (SELECT MIN(Id) FROM dbo.TbOs WHERE OsName = i.Os)
FROM @Items i
WHERE NOT EXISTS (SELECT 1 FROM dbo.TbItems x WHERE x.ItemName = i.ItemName)
ORDER BY i.Ord DESC;                          -- lowest Ord ends up newest
PRINT CONCAT(N'Products added: ', @@ROWCOUNT);

/* ---------------------------------------------------------------- */
/* 5. Product galleries (TbItemImages)                               */
/*    Sort = 1 is the main image (also TbItems.ImageName).           */
/* ---------------------------------------------------------------- */
DECLARE @Images TABLE (ItemName nvarchar(100) NOT NULL, Sort int NOT NULL, ImageName nvarchar(200) NOT NULL);
INSERT @Images VALUES
 (N'Alienware x17 R2',1,N'019847d5-e5d1-702b-96d4-fed339ff5a73.jpg'),(N'Alienware x17 R2',2,N'019847b3-d34e-7d09-85b2-c98b75503318.jpg'),(N'Alienware x17 R2',3,N'01988f51-ecd9-7da4-8e9f-941fb0bd11ca.jpg'),(N'Alienware x17 R2',4,N'01992dfd-26b0-749e-8072-991c615d4c7a.jpg'),(N'Alienware x17 R2',5,N'019928f4-9bcd-7e9e-994e-5a3b83569efe.jpg'),
 (N'Alienware m17 R5 AMD Advantage',1,N'01992dfe-2f86-7c95-aaff-b1cf3f864bdc.jpg'),(N'Alienware m17 R5 AMD Advantage',2,N'01992dfe-2f87-7eaa-93b2-669313dabc51.jpg'),(N'Alienware m17 R5 AMD Advantage',3,N'01992dfe-2f88-756b-bcb3-b340265fbd3b.jpg'),(N'Alienware m17 R5 AMD Advantage',4,N'01992dfe-2f88-7eda-b80c-e36b5bf3cb0f.jpg'),
 (N'Alienware m16 R1',1,N'019928f4-9bd0-7620-9e0f-cefd4d0ed69b.jpg'),(N'Alienware m16 R1',2,N'01992dfe-2f82-7b3f-bf8f-8bc520b98759.jpg'),(N'Alienware m16 R1',3,N'0198dab0-5fb0-731b-a135-9a22ec4570c2.jpg'),
 (N'Alienware x15 R2 Lunar Silver',1,N'019928f4-0386-7e6a-ba49-0ac5f4c7cc48.jpg'),(N'Alienware x15 R2 Lunar Silver',2,N'019928f4-9bcf-71f1-83cb-fefd9fc50357.jpg'),(N'Alienware x15 R2 Lunar Silver',3,N'01992dfe-2f81-7ecb-8a72-45c963804361.jpg'),(N'Alienware x15 R2 Lunar Silver',4,N'01995cff-b299-7189-bb4c-33cdc3c2cf2b.jpeg'),
 (N'Alienware x16 R2',1,N'019953c8-911d-7f77-913a-977c12829467.jpg'),(N'Alienware x16 R2',2,N'01992dfe-2f81-77d2-851c-18aeb379cc91.jpg'),
 (N'Alienware x14 R2',1,N'0198d566-fb08-71c9-a2df-6538f547668d.jpeg'),(N'Alienware x14 R2',2,N'0198daa4-a37c-74a6-b215-6f928e70c483.jpeg'),(N'Alienware x14 R2',3,N'01992dfe-2f85-7758-975c-0edd582a1950.jpeg'),(N'Alienware x14 R2',4,N'01988f50-e5ee-77a2-822a-9e87e96cb118.jpeg'),(N'Alienware x14 R2',5,N'019953c7-bbfd-7b44-a76a-a65ea06c981d.jpeg'),
 (N'Alienware m18 R2',1,N'01988f51-06d5-7046-85a2-2717d4933967.jpeg'),(N'Alienware m18 R2',2,N'01992dff-88c0-7416-b2d1-3a2e615acedc.jpeg'),(N'Alienware m18 R2',3,N'01992dfd-26b3-72c5-9e09-0f9e9877fbc5.jpeg'),
 (N'Alienware m15 R7',1,N'01988f51-7535-7162-a401-0e05f4c30f75.jpeg'),(N'Alienware m15 R7',2,N'0198daa4-a37d-72d3-8c4d-d0f8944b9ef3.jpeg'),
 (N'Alienware 15 R4 (Certified Refurbished)',1,N'01992dff-642d-7746-82a4-5dc10dd7a472.jpg'),(N'Alienware 15 R4 (Certified Refurbished)',2,N'01989c93-fb2b-7bf4-bf31-2c3f24ba4fc6.jpg'),
 (N'Alienware m15 R6 Lunar Light',1,N'01992dfd-26bc-7ece-b1c4-c62dadc083a3.jpeg'),(N'Alienware m15 R6 Lunar Light',2,N'01992dfd-26b7-7795-becb-62b0f2251956.jpeg'),(N'Alienware m15 R6 Lunar Light',3,N'01992dfd-26b9-70ee-8bf9-fedd6ca10a4d.jpeg'),(N'Alienware m15 R6 Lunar Light',4,N'01992dfd-26be-7e11-a38b-d0a36471eda4.jpeg'),
 (N'Dell XPS 13 9345 Snapdragon X Elite',1,N'0198dab0-5fb4-7f59-8f33-56b2c20e9369.jpg'),(N'Dell XPS 13 9345 Snapdragon X Elite',2,N'019928f4-9bd0-7e75-bebb-5273a0ce02bf.jpg'),(N'Dell XPS 13 9345 Snapdragon X Elite',3,N'01992dff-88c1-7179-a985-ac56d1bf2766.jpeg'),(N'Dell XPS 13 9345 Snapdragon X Elite',4,N'0199286e-3802-7955-b3cf-cb6625fe715d.jpeg'),
 (N'Dell XPS 13 9315',1,N'01992dfd-26ba-72fd-881c-ca1e34f7e39d.jpeg'),(N'Dell XPS 13 9315',2,N'019847c1-31d4-7180-86d4-43805c34a553.jpeg'),(N'Dell XPS 13 9315',3,N'0198d563-ff53-77b4-bcac-e000ebee9e88.jpeg'),(N'Dell XPS 13 9315',4,N'0198daa4-a37d-73e1-99a7-ddb6e4b956cd.jpeg'),
 (N'Dell XPS 15 9530',1,N'0199412a-19a6-786e-b4b1-1d44eb12f373.jpeg'),(N'Dell XPS 15 9530',2,N'0199412a-19a3-74d0-920e-d9ecd16af4dd.jpeg'),(N'Dell XPS 15 9530',3,N'0199412b-1815-7898-b607-c18a78c8303b.jpeg'),
 (N'Dell XPS 17 9730',1,N'01995cff-b2a2-73bf-acd6-5a61ad374c07.jpeg'),(N'Dell XPS 17 9730',2,N'01995cff-b2a1-7c0e-9cc1-cd8c96a482ea.jpeg'),(N'Dell XPS 17 9730',3,N'019928f4-f509-74c1-b359-794084cac4e6.jpeg'),
 (N'Dell XPS 14 9440',1,N'01992dff-88bd-7c8b-b9e7-90d4302dde24.jpeg'),(N'Dell XPS 14 9440',2,N'01988f51-cee7-73a2-b89e-a6e1abb5055c.jpeg'),(N'Dell XPS 14 9440',3,N'019847d6-565a-70f8-8332-1b3454bfed96.jpeg'),(N'Dell XPS 14 9440',4,N'01984396-f4f4-7c53-bea9-e15d2d92c3b3.jpeg'),
 (N'Dell XPS 15 9520',1,N'01994e26-b5ca-77ad-a476-b11c7cd02fff.jpeg'),(N'Dell XPS 15 9520',2,N'01994e26-0349-7d9c-9873-48a0dccc6dee.jpeg'),
 (N'Dell G16 7630 Gaming Laptop',1,N'0198dab0-5fb6-7e8f-bf7c-97dc13098dfc.jpg'),(N'Dell G16 7630 Gaming Laptop',2,N'01984392-3781-7e72-b22c-167ac64651ce.jpeg'),(N'Dell G16 7630 Gaming Laptop',3,N'019847bb-c990-73f3-be19-f4eb50d82b16.jpeg'),
 (N'Dell G16 7630 Quantum White',1,N'019847ae-ac7c-739e-bf49-c9bef177ece9.jpeg'),(N'Dell G16 7630 Quantum White',2,N'01992dff-88be-78a9-a70d-011b7be7973b.jpeg'),(N'Dell G16 7630 Quantum White',3,N'0199412a-19a7-732d-98d2-a0c1456230e7.jpeg'),
 (N'Dell G15 5530 Gaming Laptop',1,N'019953cb-ae68-7b65-8801-264361f41621.jpg'),(N'Dell G15 5530 Gaming Laptop',2,N'01992dfe-2f90-76cd-9a5a-6538a5958000.jpg'),(N'Dell G15 5530 Gaming Laptop',3,N'0198d566-faeb-710a-95dd-b5e074e6fbfe.jpeg'),(N'Dell G15 5530 Gaming Laptop',4,N'01992dfd-26bd-7471-ad45-809b9b1e43e1.jpeg'),
 (N'Dell G15 5520 Gaming Laptop',1,N'01992866-4db7-7798-bdd7-2b1ee358f68e.jpeg'),(N'Dell G15 5520 Gaming Laptop',2,N'01989c94-90ef-784c-81df-713733466c90.jpeg'),(N'Dell G15 5520 Gaming Laptop',3,N'01992dfd-26b0-7eb1-a254-8ca30a5a0f45.jpeg'),(N'Dell G15 5520 Gaming Laptop',4,N'0199412a-19a2-7d15-950f-28142136796f.jpeg'),
 (N'Dell G15 5511 Gaming Laptop',1,N'019928f4-f50d-7884-ada3-f4a7ec5fe691.jpeg'),(N'Dell G15 5511 Gaming Laptop',2,N'01992dff-88bf-7595-8684-6b488b6bf123.jpeg'),(N'Dell G15 5511 Gaming Laptop',3,N'01988f51-38b1-748f-9eca-bb2c63efb661.jpeg'),(N'Dell G15 5511 Gaming Laptop',4,N'01988f52-0ca9-7474-b4e8-8810f0bf4d0a.jpeg'),
 (N'Dell G15 5535 AMD Gaming Laptop',1,N'01995cff-b2a4-7d43-9f6d-ef8ed6637e3a.jpeg'),
 (N'Dell Inspiron 14 7440 2-in-1',1,N'01995cff-b29a-71e2-bf24-20080b5e6c6b.jpeg'),
 (N'Dell Inspiron 16 5630',1,N'01992dff-88bf-70e4-bd60-408208ac5b4b.jpeg'),(N'Dell Inspiron 16 5630',2,N'01992dfe-2f95-777d-a4c6-cd8b287bcd53.jpeg'),
 (N'Dell Latitude 3140 Education Laptop',1,N'0198daa4-a377-7e8e-8ac1-61b9d63dad77.jpeg'),
 (N'Dell Latitude 7440',1,N'01992e01-cdc2-7ea4-9280-4d28e1028ecc.jpeg'),
 (N'Dell Chromebook 3110',1,N'0198dab0-5fb9-7214-ae74-4f4e61dc4ede.jpg'),(N'Dell Chromebook 3110',2,N'0198dab0-5fb4-7d68-accc-992be511e988.jpg'),(N'Dell Chromebook 3110',3,N'01992dfd-26be-7688-aecc-56800ee7d231.jpg'),
 (N'ASUS ROG Strix SCAR 17 G733',1,N'01988f56-d9ba-79e6-a00a-f719973d62c4.png'),
 (N'ASUS ROG Zephyrus G14 GA402',1,N'019953c6-6a61-7f47-99db-d7c5b5e12bcb.jpg'),
 (N'HP 17-cn3000 Laptop',1,N'0198aefa-000e-7395-ad78-548584934c1c.jpeg'),
 (N'HUAWEI MateBook X Pro',1,N'0198d560-cab8-7256-9da1-e17029f6f04d.jpeg');

-- Only for seeded products that have no gallery rows yet.
INSERT dbo.TbItemImages (ImageName, ItemId, IsDefault)
SELECT g.ImageName, it.Id, CASE WHEN g.Sort = 1 THEN 1 ELSE 0 END
FROM @Images g
JOIN dbo.TbItems it ON it.ItemName = g.ItemName AND it.CurrentState = 1
WHERE NOT EXISTS (SELECT 1 FROM dbo.TbItemImages x WHERE x.ItemId = it.Id)
ORDER BY it.Id, g.Sort;
PRINT CONCAT(N'Gallery images added: ', @@ROWCOUNT);

COMMIT TRANSACTION;

/* ---------------------------------------------------------------- */
/* 6. Summary                                                        */
/* ---------------------------------------------------------------- */
SELECT c.CategoryName, COUNT(i.Id) AS Products
FROM dbo.TbCategories c LEFT JOIN dbo.TbItems i ON i.CategoryId = c.Id AND i.CurrentState = 1
GROUP BY c.CategoryName ORDER BY c.CategoryName;
