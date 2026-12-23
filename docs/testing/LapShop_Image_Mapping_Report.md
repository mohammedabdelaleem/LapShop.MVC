# LapShop — Image Mapping Report (Phase 4)

The full per-file inventory (folder, name, extension, size, dimensions, short SHA-256, whether the file is also in the Downloads source) is in [`LapShop_Image_Inventory.csv`](LapShop_Image_Inventory.csv).

## 1. Directory structure

Source: `C:\Users\moham\Downloads\Uploads\LAPSHOP`. Served from: `LapShop.MVC\wwwroot\Uploads` (URL `/Uploads/<Folder>/<file>`).

| Folder | Files in wwwroot | Formats | Unique (by hash) | Also in Downloads | Used by |
|---|---|---|---|---|---|
| Items | 160 | jpeg 109, jpg 38, webp 10, png 3 | 127 | 153 (all source files present) | products (`TbItems`, `TbItemImages`) |
| Categories | 15 | jpeg 8, jpg 4, png 2, webp 1 | 14 | 15 | categories (`TbCategories`) |
| Settings | 14 | jpg 12, jpeg 1, png 1 | 7 | 14 | logo and banners (`TbSettings`), out of scope |
| Sliders | 10 | jpg 9, jpeg 1 | 7 | 10 | home slider (`TbSlider`), out of scope |
| Pages | 4 | webp 2, jpeg 1, png 1 | 4 | 4 | CMS pages (`TbPages`), out of scope |
| Test | 10 | jpg | 10 | 10 | not referenced by any code |
| Video | 1 | mp4 | – | 1 | not referenced by product or category code |
| website | 2 | svg | 2 | 2 | static assets |

**User images:** `ApplicationUser` has no image column and there is no profile-image feature, so no user images were mapped.

## 2. Laptop image inventory: what is in `Items`

There are 160 files, of which 127 are unique. 33 files are byte-identical duplicates spread across 24 groups; the largest group has 8 copies of one webp. The images were reviewed visually on contact sheets:

- **Dell / Alienware: about 110 unique images.** These cover Alienware x14/x15/x16/x17, m15/m16/m17/m18 and classic 15/17; Dell XPS 13/14/15/17; G15/G16; Inspiron; Latitude; Chromebook 3110. There are both product renders and owner photos.
- **Other brands: 4 images.** HP 17 (render, 225×225), ASUS ROG Strix SCAR (render), ASUS ROG Zephyrus G14 (render), Huawei MateBook X Pro (photo, 275×183).
- **Apple, Lenovo, Acer, MSI: none.**
- **Not suitable as laptop product images (not used):**
  - Dell all-in-one desktops: 4 jpgs plus the XPS 27 webp.
  - Alienware Alpha console.
  - Product boxes: 3.
  - A Snapdragon sticker close-up and a keyboard close-up. The Snapdragon sticker is used only as a gallery extra for the XPS 13 Snapdragon.
  - A projector screen, a QR-code screen, and photos where people are the subject.
  - A "Terms of Use" tablet stock photo.
  - A watermarked "CONTACT" stock photo (webp, ×8 copies).
  - An illustration with a `.jpg` name that is actually a webp.
  - A green check-mark icon, plus `x.png`/`y.png` placeholders.
- **Low resolution:** the HP image (225×225) and the Huawei image (275×183) are the only photos of those brands, so they are used but look soft at large sizes.

### Category images

The category images are brand pictures: Apple, ASUS, Chuwi, Dell, HP, Lenovo, Huawei, Alienware ×2 and ASUS ROG. Five more are unrelated (a red room ×2, a YouTube screenshot, a painting) plus `x.png`.

| Category | Image |
|---|---|
| Alienware | `01992e00-28f9-7ed1-b353-65dbc19fb776.jpeg` |
| Dell | `0198a017-cd58-705c-9bf7-09efe2a4c38d.jpeg` |
| ASUS ROG | `01992e00-4ee3-79cf-8bcc-7ddf56692ab8.jpeg` |
| HP | `0198d50f-e035-77bf-8def-b4860326f1e3.jpeg` |
| Huawei | `0198d513-223c-73ad-800a-59b2bfc445a9.jpeg` |

## 3. Product-to-image mapping

Each product is given only photos of the same model and colour. "Gallery" counts the `TbItemImages` rows (85 in total); the main image is also `TbItems.ImageName`. 90 distinct files are referenced across products and categories. The full list of gallery files is in `scripts/seed/LapShop_DemoSeed.sql`, section 5.

| Product | Main image | Gallery |
|---|---|---|
| Alienware x17 R2 | `019847d5-e5d1-702b-96d4-fed339ff5a73.jpg` | 5 |
| Alienware m17 R5 AMD Advantage | `01992dfe-2f86-7c95-aaff-b1cf3f864bdc.jpg` | 4 |
| Alienware m16 R1 | `019928f4-9bd0-7620-9e0f-cefd4d0ed69b.jpg` | 3 |
| Alienware x15 R2 Lunar Silver | `019928f4-0386-7e6a-ba49-0ac5f4c7cc48.jpg` | 4 |
| Alienware x16 R2 | `019953c8-911d-7f77-913a-977c12829467.jpg` | 2 |
| Alienware x14 R2 | `0198d566-fb08-71c9-a2df-6538f547668d.jpeg` | 5 |
| Alienware m18 R2 | `01988f51-06d5-7046-85a2-2717d4933967.jpeg` | 3 |
| Alienware m15 R7 | `01988f51-7535-7162-a401-0e05f4c30f75.jpeg` | 2 |
| Alienware 15 R4 (Certified Refurbished) | `01992dff-642d-7746-82a4-5dc10dd7a472.jpg` | 2 |
| Alienware m15 R6 Lunar Light | `01992dfd-26bc-7ece-b1c4-c62dadc083a3.jpeg` | 4 |
| Dell XPS 13 9345 Snapdragon X Elite | `0198dab0-5fb4-7f59-8f33-56b2c20e9369.jpg` | 4 |
| Dell XPS 13 9315 | `01992dfd-26ba-72fd-881c-ca1e34f7e39d.jpeg` | 4 |
| Dell XPS 15 9530 | `0199412a-19a6-786e-b4b1-1d44eb12f373.jpeg` | 3 |
| Dell XPS 17 9730 | `01995cff-b2a2-73bf-acd6-5a61ad374c07.jpeg` | 3 |
| Dell XPS 14 9440 | `01992dff-88bd-7c8b-b9e7-90d4302dde24.jpeg` | 4 |
| Dell XPS 15 9520 | `01994e26-b5ca-77ad-a476-b11c7cd02fff.jpeg` | 2 |
| Dell G16 7630 Gaming Laptop | `0198dab0-5fb6-7e8f-bf7c-97dc13098dfc.jpg` | 3 |
| Dell G16 7630 Quantum White | `019847ae-ac7c-739e-bf49-c9bef177ece9.jpeg` | 3 |
| Dell G15 5530 Gaming Laptop | `019953cb-ae68-7b65-8801-264361f41621.jpg` | 4 |
| Dell G15 5520 Gaming Laptop | `01992866-4db7-7798-bdd7-2b1ee358f68e.jpeg` | 4 |
| Dell G15 5511 Gaming Laptop | `019928f4-f50d-7884-ada3-f4a7ec5fe691.jpeg` | 4 |
| Dell G15 5535 AMD Gaming Laptop | `01995cff-b2a4-7d43-9f6d-ef8ed6637e3a.jpeg` | 1 |
| Dell Inspiron 14 7440 2-in-1 | `01995cff-b29a-71e2-bf24-20080b5e6c6b.jpeg` | 1 |
| Dell Inspiron 16 5630 | `01992dff-88bf-70e4-bd60-408208ac5b4b.jpeg` | 2 |
| Dell Latitude 3140 Education Laptop | `0198daa4-a377-7e8e-8ac1-61b9d63dad77.jpeg` | 1 |
| Dell Latitude 7440 | `01992e01-cdc2-7ea4-9280-4d28e1028ecc.jpeg` | 1 |
| Dell Chromebook 3110 | `0198dab0-5fb9-7214-ae74-4f4e61dc4ede.jpg` | 3 |
| ASUS ROG Strix SCAR 17 G733 | `01988f56-d9ba-79e6-a00a-f719973d62c4.png` | 1 |
| ASUS ROG Zephyrus G14 GA402 | `019953c6-6a61-7f47-99db-d7c5b5e12bcb.jpg` | 1 |
| HP 17-cn3000 Laptop | `0198aefa-000e-7395-ad78-548584934c1c.jpeg` | 1 |
| HUAWEI MateBook X Pro | `0198d560-cab8-7256-9da1-e17029f6f04d.jpeg` | 1 |

The model names come from visual identification of the photos (chassis, colour, logo and lighting). They suit a demo, but they are not a guarantee of the exact SKU in each photo.

Only one file from each duplicate group is used, so no product shows the same picture twice.

## 4. Path issues found

- **No base-path, relative-path, extension or URL-convention issue was found.** The database stores bare file names and the views prefix `~/Uploads/<Folder>/`, which matches `FileService`. All source files were already in `wwwroot/Uploads`.
- `0198b4f1-2439-….jpg` is really a WebP file (RIFF/WEBP header) with a `.jpg` name. Browsers sniff the content, but the file is unsuitable anyway and was not used.
- Existing bug (not changed): `CartService` copies `ImageName` into the cart cookie when an item is added. If an admin later replaces that product's image, the cart shows a broken thumbnail. The code itself has a TODO noting this.
- Existing bug (not changed): the admin "edit item with new image" path deletes the old file but leaves its `TbItemImages` rows, which then point at a missing file.

## 5. Fixes applied

No code fix was needed for image paths. The only change is data: the database rows now reference the existing files.

## 6. Verification

- Before seeding, the script's 90 referenced file names were checked against disk: 0 missing.
- All 90 URLs (`/Uploads/Items/*` and `/Uploads/Categories/*`) were fetched over HTTPS from the running app. Every one returned `200` with an `image/*` content type.
- The home page, `/Item/List`, all 31 `/Item/Details/{id}` pages and all 5 category pages were fetched. That is 89 distinct `<img>`/gallery URLs, and **0 are broken**.
- Rendered with headless Microsoft Edge: [home](screenshots/shot_home.png), [list](screenshots/shot_list.png), [details](screenshots/shot_details.png). All images display.
- **Broken images: none.**
