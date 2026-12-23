# LapShop — Feature Verification Report (Phases 5–7)

Date: 2026-12-22. The app ran with `dotnet run --launch-profile https` on `https://localhost:7128`.

Method: scripted HTTP sessions (curl with one cookie jar per account and real antiforgery tokens), SQL checks against `LapShop`, and headless Microsoft Edge screenshots. Passwords were read from `C:\Users\moham\.lapshop-demo.env` at run time and piped to curl on stdin. They were never printed, stored in the repo or written to these docs.

The Claude-in-Chrome extension was not connected, so there was no interactive browser session. The admin and member flows were run over HTTP against the same endpoints and forms that the browser uses.

Legend: ✅ Verified · ❌ Failed · ⛔ Blocked by existing limitation · ➖ Not tested

## 1. Accounts and roles

| Check | Result |
|---|---|
| `admin@lap-shop.com` logs in | ✅ 302 to `/` |
| Admin opens `/Admin`, `/Admin/Item/List`, `/Admin/Category/List`, `/Admin/Order/List`, `/Admin/User/List` | ✅ all 200 |
| `member1`–`member5@lap-shop.com` log in | ✅ all five |
| Members are refused from the admin area | ✅ 302 to `/Auth/AccessDenied` for all five |
| Users, password hashes, security stamps and role links unchanged (SHA-256 before vs. after all tests) | ✅ identical |
| No account created and no role changed | ✅ |

## 2. Admin workflow

The create, edit, upload and delete tests were run on a temporary product named **"QA Test Laptop (temporary)"** (Id 32). Running them on seeded products would have triggered the existing edit bugs listed in section 6.

| Step | Result |
|---|---|
| A1 View products: the admin list shows all 31 seeded products with images | ✅ |
| A1b View categories: 5 categories with images | ✅ |
| A2 Create a product with an image upload | ✅ The file is saved as `Uploads/Items/<guid>.jpeg`, the URL returns 200, 1 gallery row is created, and the product appears in the admin list and on the storefront details page |
| A3 Edit price and RAM without a new image | ✅ The values are saved. ⚠️ A duplicate gallery row is added (existing bug) |
| A4 Edit with a new image | ✅ The new file is saved and served. ⚠️ The old file is deleted from disk but its gallery rows remain (existing bug) |
| A5 Upload an extra gallery image (`/Admin/ItemImages/Upload`) | ✅ |
| A6 Set the default image | ✅ Exactly one default, and `TbItems.ImageName` is updated to match |
| A7 Delete the product (`/Admin/Item/Delete`) | ✅ JSON `success:true`, `CurrentState = 0`, gallery rows and image files removed, product gone from the storefront |
| Restoration: seeded products and all gallery rows are byte-identical before and after the admin tests (SHA-256) | ✅ |
| Restoration: every seeded image file is still on disk | ✅ 0 missing |
| Create, edit or delete a category | ➖ Not tested, so no extra category appears on the demo home page. The list page was verified. |
| Manage brands | ➖ Not applicable: the app has no Brand entity, and categories act as brands |

The temporary product stays in `TbItems` as a soft-deleted row (`CurrentState = 0`). That is how the app's own delete works. It was not hard-deleted, because destructive SQL is out of scope. It is invisible everywhere in the UI.

## 3. Member workflow (members 1–5)

Each member used a separate session.

| Member | Browse (home, list, details, category) | Add 3 items | Set qty to 2 | Remove 1 | Cart thumbnails | Checkout page | Order saved | Order owner | Lines and total |
|---|---|---|---|---|---|---|---|---|---|
| member1 | ✅ | ✅ | ✅ | ✅ | ✅ 3/3 then 2/2 | ✅ prefilled | #1 | member1 ✅ | 1×2@1,499 + 11×1@799 = **3,797** ✅ |
| member2 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | #2 | member2 ✅ | 3×2@1,599 + 17×1@2,199 = **5,397** ✅ |
| member3 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | #3 | member3 ✅ | 6×2@1,649 + 27×1@2,599 = **5,897** ✅ |
| member4 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | #4 | member4 ✅ | 13×2@1,199 + 30×1@2,499 = **4,897** ✅ |
| member5 | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ | #5 | member5 ✅ | 19×2@1,899 + 31×1@3,199 = **6,997** ✅ |

| Check | Result |
|---|---|
| Each member's **My Orders** lists only their own order | ✅ |
| A member opening another member's `/Order/Details/{id}` | ✅ 404 for every pair tested |
| Separate carts in the **same browser**: member1 adds an item, logs out; member2 sees an empty cart and adds a different item; member1 logs back in and sees only their own item | ✅ (the cookie is `Cart_<userId>`) |
| Admin order list shows all five orders | ✅ |
| Order status after placing | `Pending / Pending` |
| **Payment (Stripe)** | ⛔ Blocked, see below |

### Checkout limitation (⛔)

`OrderController.PlaceOrder` saves the order and then calls Stripe. `StripeKeys:SecretKey` in `appsettings.json` is an empty string, so Stripe throws `StripeException: Your API key is invalid, as it is an empty string` and the user sees **HTTP 500**.

The order row and its lines are saved before the exception, which is why orders #1–#5 exist. But:

- `SessionId` stays NULL and payment status stays `Pending`.
- The cart is **not cleared**, because the 500 response discards the cookie update. Clicking Place Order again creates another order.
- No payment provider was contacted with a key and no money moved. No real or test Stripe key was added; that stays your decision.

To demo a full payment, add Stripe **test-mode** keys (`sk_test_…`/`pk_test_…`) to user-secrets and pay with Stripe's test card.

## 4. Persistence and idempotency

| Check | Result |
|---|---|
| App stopped and restarted: 31 active products, 85 gallery rows, 5 categories, 5 orders, and `/Item/List` renders 31 cards | ✅ |
| Seed script run a second time: 0 rows added everywhere | ✅ |
| No duplicate product names | ✅ |

## 5. Build and tests

- `dotnet build LapShop.sln`: ✅ 0 errors. The 97 warnings were all there before this work (nullable warnings, ASP0019 in `OrderController`).
- Automated tests: ➖ none exist. `LapShop.sln` contains no test project.

## 6. Known issues and limitations

None of these were changed: they are existing code, outside the seeding and image scope.

1. **Stripe keys are empty**, so Place Order returns 500 after saving the order, and the cart is not cleared (section 3).
2. **The admin item edit form has no Description field.** Saving any edit sets `Description` to NULL, because Mapster copies the empty value. Avoid editing seeded products during a demo. Re-running the seed will not restore a cleared description, because the seed never updates existing rows.
3. **Admin item save** adds a duplicate `TbItemImages` row on each edit. Replacing the image deletes the old file but keeps its gallery rows, which then show as broken thumbnails.
4. **Category pages show at most 10 products.** `ItemController.GetItemsByCategory` uses the default `size = 10`, so the Dell category shows 10 of its 17 products. All of them are visible on `/Item/List`. The fix is one line (pass `size: 300`, as the recent commit `2579f6f` did for `/Item/List`). It was left alone to avoid changing behaviour.
5. **The login action throws** `ArgumentNullException` (500) if the password field is posted empty. The FluentValidation rule is not enforced before `PasswordSignInAsync`. This was seen while developing the test script.
6. **The home slider and site settings are empty**: `TbSlider` and `TbSettings` have 0 rows. This is out of scope, and the home page still renders.
7. **No Apple, Lenovo, Acer or MSI products**, because there are no product photos for them.
8. **Two low-resolution main images** (HP 225×225, Huawei 275×183).
