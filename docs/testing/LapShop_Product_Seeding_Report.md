# LapShop — Product Seeding Report (Phase 3)

Script: `scripts/seed/LapShop_DemoSeed.sql`
Run: `sqlcmd -S . -E -C -d LapShop -b -i scripts/seed/LapShop_DemoSeed.sql`

## Result

| Run | Categories | Item types | OS | Products | Gallery images |
|---|---|---|---|---|---|
| 1st | +5 | +6 | +3 | **+31** | +85 |
| 2nd (idempotency check) | 0 | 0 | 0 | 0 | 0 |

There are no duplicate `ItemName` values. Every product has exactly one `IsDefault = 1` image, and it equals `TbItems.ImageName`. Prices range from $279 to $3,199. `PurchasePrice` is set at about 80–85% of the sales price.

## Distribution

By category (brand): Dell 17 · Alienware 10 · ASUS ROG 2 · HP 1 · Huawei 1

By type: Gaming 18 · Creator 4 · Ultrabook 3 · Everyday 3 · Business 2 · Chromebook 1

By OS: Windows 11 Home 27 · Windows 11 Pro 3 · ChromeOS 1

## Catalog

The Id is the database id; the seed inserts in reverse order so that the first item in the list is the newest.

| Id | Product | Brand | Type | CPU | GPU | RAM | Storage | Display | Price |
|---|---|---|---|---|---|---|---|---|---|
| 31 | Alienware x17 R2 | Alienware | Gaming | i9-12900HK | RTX 3080 Ti 16GB | 32 | 1TB | 17.3" FHD 360Hz | 3,199 |
| 30 | Alienware m17 R5 AMD Advantage | Alienware | Gaming | Ryzen 9 6900HX | RX 6850M XT 12GB | 32 | 1TB | 17.3" QHD 240Hz | 2,499 |
| 29 | Alienware m16 R1 | Alienware | Gaming | i7-13700HX | RTX 4060 8GB | 16 | 1TB | 16" QHD+ 240Hz | 1,799 |
| 28 | Alienware x15 R2 Lunar Silver | Alienware | Gaming | i7-12700H | RTX 3070 Ti 8GB | 16 | 512GB | 15.6" QHD 240Hz | 2,199 |
| 27 | Alienware x16 R2 | Alienware | Gaming | Core Ultra 9 185H | RTX 4070 8GB | 32 | 1TB | 16" QHD+ 240Hz | 2,599 |
| 26 | Alienware x14 R2 | Alienware | Gaming | i7-13620H | RTX 4060 8GB | 16 | 1TB | 14" QHD+ 165Hz | 1,749 |
| 25 | Alienware m18 R2 | Alienware | Gaming | i9-14900HX | RTX 4080 12GB | 32 | 2TB | 18" QHD+ 165Hz | 3,099 |
| 24 | Alienware m15 R7 | Alienware | Gaming | i7-12700H | RTX 3060 6GB | 16 | 512GB | 15.6" FHD 360Hz | 1,499 |
| 23 | Alienware 15 R4 (Certified Refurbished) | Alienware | Gaming | i7-8750H | GTX 1070 8GB | 16 | 512GB + 1TB HDD | 15.6" FHD | 899 |
| 22 | Alienware m15 R6 Lunar Light | Alienware | Gaming | i7-11800H | RTX 3070 8GB | 16 | 1TB | 15.6" QHD 240Hz | 1,699 |
| 21 | Dell XPS 13 9345 Snapdragon X Elite | Dell | Ultrabook | Snapdragon X Elite | Adreno | 16 | 512GB | 13.4" FHD+ 120Hz | 1,299 |
| 20 | Dell XPS 13 9315 | Dell | Ultrabook | i5-1230U | Iris Xe | 8 | 512GB | 13.4" FHD+ | 899 |
| 19 | Dell XPS 15 9530 | Dell | Creator | i7-13700H | RTX 4050 6GB | 16 | 1TB | 15.6" FHD+ | 1,899 |
| 18 | Dell XPS 17 9730 | Dell | Creator | i9-13900H | RTX 4070 8GB | 32 | 1TB | 17" UHD+ touch | 2,999 |
| 17 | Dell XPS 14 9440 | Dell | Creator | Core Ultra 7 155H | RTX 4050 6GB | 32 | 1TB | 14.5" 3.2K OLED | 2,199 |
| 16 | Dell XPS 15 9520 | Dell | Creator | i7-12700H | RTX 3050 Ti 4GB | 16 | 512GB | 15.6" FHD+ | 1,449 |
| 15 | Dell G16 7630 Gaming Laptop | Dell | Gaming | i7-13650HX | RTX 4060 8GB | 16 | 1TB | 16" QHD+ 165Hz | 1,499 |
| 14 | Dell G16 7630 Quantum White | Dell | Gaming | i9-13900HX | RTX 4070 8GB | 32 | 1TB | 16" QHD+ 240Hz | 1,899 |
| 13 | Dell G15 5530 Gaming Laptop | Dell | Gaming | i7-13650HX | RTX 4050 6GB | 16 | 1TB | 15.6" FHD 165Hz | 1,199 |
| 12 | Dell G15 5520 Gaming Laptop | Dell | Gaming | i7-12700H | RTX 3060 6GB | 16 | 512GB | 15.6" FHD 165Hz | 1,099 |
| 11 | Dell G15 5511 Gaming Laptop | Dell | Gaming | i5-11400H | RTX 3050 4GB | 8 | 512GB | 15.6" FHD 120Hz | 799 |
| 10 | Dell G15 5535 AMD Gaming Laptop | Dell | Gaming | Ryzen 7 7840HS | RTX 4060 8GB | 16 | 1TB | 15.6" FHD 165Hz | 1,299 |
| 9 | Dell Inspiron 14 7440 2-in-1 | Dell | Everyday | Core 5 120U | Intel Graphics | 8 | 512GB | 14" FHD+ touch | 699 |
| 8 | Dell Inspiron 16 5630 | Dell | Everyday | i7-1360P | Iris Xe | 16 | 1TB | 16" FHD+ | 849 |
| 7 | Dell Latitude 3140 Education Laptop | Dell | Business | Intel N200 | UHD | 8 | 256GB | 11.6" HD | 529 |
| 6 | Dell Latitude 7440 | Dell | Business | i7-1365U vPro | Iris Xe | 16 | 512GB | 14" FHD+ | 1,649 |
| 5 | Dell Chromebook 3110 | Dell | Chromebook | Celeron N4500 | UHD | 4 | 32GB eMMC | 11.6" HD | 279 |
| 4 | ASUS ROG Strix SCAR 17 G733 | ASUS ROG | Gaming | Ryzen 9 5900HX | RTX 3080 16GB | 32 | 1TB | 17.3" FHD 360Hz | 2,399 |
| 3 | ASUS ROG Zephyrus G14 GA402 | ASUS ROG | Gaming | Ryzen 9 6900HS | RX 6800S 8GB | 16 | 1TB | 14" QHD+ 120Hz | 1,599 |
| 2 | HP 17-cn3000 Laptop | HP | Everyday | i5-1335U | Iris Xe | 16 | 512GB | 17.3" FHD | 749 |
| 1 | HUAWEI MateBook X Pro | Huawei | Ultrabook | i7-1165G7 | Iris Xe | 16 | 1TB | 13.9" 3K touch | 1,499 |

The weight, full resolution string and a description of 500 characters or fewer are filled in for every product (see the script).

## Existing records preserved

- Users, password hashes, security stamps and role links: the SHA-256 fingerprint was identical before seeding and after all testing.
- No existing catalog rows were changed, because all those tables were empty before the seed. Nothing was updated or deleted.

## Duplicate prevention

- `NOT EXISTS` on the natural key for every table, matched regardless of `CurrentState`. A product that an admin soft-deletes is therefore not re-created.
- Gallery rows are added only when the product has none.
- Verified: the second run reported 0 inserts for every table.

## Not seeded, and why

- **Apple, Lenovo, Acer, MSI:** there are no matching laptop photos in `Uploads/Items`. The Apple and Lenovo images exist only as *category* images, and the brief says not to mix the two. To add these brands later, create the category in Admin, then create products with uploaded photos.
- **Stock quantity:** the schema has no such column.
