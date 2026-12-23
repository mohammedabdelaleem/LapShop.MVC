# LapShop Admin Panel Redesign: Implementation Report

Date: 23 December 2026. Branch: `feature/storefront-redesign`. Nothing was committed or pushed.

The design analysis that came before this work is in [LapShop_Admin_UI_Analysis.md](LapShop_Admin_UI_Analysis.md).

## 1. Summary

The admin panel was a Bootstrap 4 "Purple Admin" template with fake dashboard widgets. It is now a custom panel on the same Bootstrap 5.3 base, theme tokens and light/dark system as the storefront.

- Every admin page was rewritten.
- The dashboard shows only figures counted from the database.
- The product edit form now includes the Description field. Before, saving a product erased its description.
- The Settings page no longer crashes when the settings table is empty.
- The template's 2,014 asset files (72 MB) were removed after a reference check.

All routes, form field names, hidden fields, anti-forgery tokens, server-side validation and `[Authorize(Roles = "Admin")]` attributes are unchanged. No backend behaviour changed. The one backend change is a read-only dashboard query (section 5).

## 2. Original problems

| Problem | Where | Resolution |
|---|---|---|
| Dashboard showed template numbers (fake revenue, visits, charts, "recent tickets") | `Home/Index.cshtml` | Replaced with real counts from the database |
| Top bar had dead search, messages, notifications and fullscreen controls | `_Layout.cshtml` | Removed. Kept the working items: theme toggle, account menu, log out |
| Every page was titled "Form elements" or similar template text | All views | Each page has its own title, subtitle and breadcrumb |
| Product edit form had no Description field, so every save cleared the description | `Item/Edit.cshtml` | Added the field. Verified preserved after a save (section 8) |
| Settings list threw a NullReferenceException when the table was empty | `Settings/List.cshtml` | Empty state instead of a crash. Edit view is null-safe too |
| Dead links: Slider "Details" (no action), Page "Back to List" pointing at a missing `Index`, Slider "Back" pointing at Categories, Settings "Cancel" pointing at a missing `Setting/Index`, User "Delete" button with no action | Several views | Removed or pointed at the right list page |
| Mixed Bootstrap 4 and 5 classes, inline styles, `onchange` handlers calling a script that no longer loaded | Several views | Bootstrap 5 classes only. Behaviour moved to `admin.js` through data attributes |
| No mobile navigation. Tables overflowed on small screens | Layout and lists | Off-canvas drawer below 992 px. Tables reflow on phones |
| 72 MB of template CSS, JS, fonts and images, plus SweetAlert2 and toastr from CDNs | `wwwroot/Admin`, layout | Removed. Bootstrap modal and toasts replace them |
| Two unrelated stylesheets for the store and the admin, with no shared theme | — | Shared `lapshop-base.css` and `theme.js` |

## 3. Design system and tokens

The storefront's tokens moved into a shared file, `wwwroot/css/lapshop-base.css`, so both sides read the same values.

| Token | Light | Dark |
|---|---|---|
| `--shop-bg` | page background | page background |
| `--shop-surface`, `--shop-surface-2` | cards, table headers | cards, table headers |
| `--shop-border` | borders | borders |
| `--shop-text`, `--shop-muted` | text | text |
| `--shop-primary` | `#1d4ed8` | `#2563eb` |
| `--shop-radius`, `--shop-radius-lg` | 10 px, 16 px | same |

These are mapped onto Bootstrap's `--bs-*` variables, so Bootstrap components follow the theme.

Admin-only tokens in `wwwroot/css/admin.css`: `--admin-sidebar-w` (264 px), `--admin-sidebar-w-collapsed` (76 px), `--admin-topbar-h` (64 px), `--admin-content-max` (1440 px), `--admin-accent-soft`, `--admin-row-hover` and `--admin-image-bg`.

- Typography: Inter, served locally from `wwwroot/lib/inter`, the same font as the store.
- Icons: Bootstrap Icons. Decorative icons have `aria-hidden="true"`, and icon-only buttons have an `aria-label`.
- Status colours use Bootstrap's subtle palette (`status-pending`, `-success`, `-info`, `-primary`, `-danger`, `-neutral`), so contrast holds in both themes.

## 4. Files

### Created

| File | Purpose |
|---|---|
| `wwwroot/css/lapshop-base.css` | Shared tokens, font, base elements, buttons, forms, tables and empty states (moved out of `shop.css`) |
| `wwwroot/css/admin.css` | Admin layout and components |
| `wwwroot/js/theme.js` | Shared theme toggle for every `[data-theme-toggle]` button: persists the choice, follows the OS when none is saved, syncs across tabs |
| `wwwroot/js/admin/admin-init.js` | Head script that restores the collapsed sidebar before first paint |
| `wwwroot/js/admin/admin.js` | Sidebar collapse, confirm dialog, AJAX product delete, toasts, table filter, auto-submitting filters, image previews, required-field guard |
| `Areas/Admin/Views/Shared/_AdminSidebar.cshtml` | Sidebar navigation with active state |
| `Areas/Admin/Views/Shared/_ConfirmModal.cshtml` | Shared confirmation dialog |
| `Areas/Admin/Views/Shared/_StatusBadge.cshtml` | Order and payment status badge |
| `ViewModels/AdminDashboardVm.cs` | Dashboard figures |
| `docs/ui/LapShop_Admin_UI_Analysis.md`, this report, `docs/ui/screenshots/` | Documentation |

### Modified

- **Admin layout and partials:** `Areas/Admin/Views/Shared/_Layout.cshtml`, `_Toaster.cshtml`, `Error.cshtml`, `_ViewImports.cshtml` (added `using`s for Contracts, ViewModels and Consts).
- **Admin views:**
  - `Home/Index`
  - `Item/List`, `Item/Edit`
  - `ItemImages/List`
  - `Category/List`, `Category/Edit`
  - `Order/List`, `Order/Details`
  - `User/List`
  - `Page/List`, `Page/Edit`, `Page/Details`
  - `Slider/List`, `Slider/Edit`
  - `Settings/List`, `Settings/Edit`
- `Areas/Admin/Controllers/HomeController.cs`: read-only dashboard data (section 5).
- **Storefront theme sharing:**
  - `wwwroot/css/shop.css`: shared rules moved to `lapshop-base.css`. A rule-by-rule comparison found no rule lost. The only differences are 7 radius values that now use the radius tokens with the same values.
  - `wwwroot/js/shop/shop.js`: theme toggle moved to `theme.js`.
  - `Views/Shared/_ShopLayout.cshtml`: links `lapshop-base.css` and `theme.js`, and adds `data-theme-toggle` to the existing button.
- **Docs:** `README.md` (the Admin UI row in the tech stack) and `docs/architecture/SECURITY_REVIEW.md` (the CDN note no longer mentions SweetAlert2 or toastr).

### Removed

All of these were confirmed unreferenced by searching every `.cshtml`, `.cs`, `.js`, `.css`, `.json` and `.csproj` file in the project:

| Removed | Why |
|---|---|
| `wwwroot/Admin/` (2,014 tracked files, 72 MB) | Purple Admin template assets. Only the old admin layout and views used them |
| `Areas/Admin/Views/Item/ItemImages.cshtml` | No action returns this view. The gallery is `ItemImages/List` |
| `Areas/Admin/Views/Shared/_Layout.cshtml.css` | Its CSS-isolation bundle was never linked |
| `wwwroot/js/lottiefiles.js` | Used only by the old admin error page |
| `wwwroot/js/product.js` | Old SweetAlert delete code. No page referenced it |

Everything removed is tracked in git, so `git restore` brings any of it back.

**Left in place:** `wwwroot/css/site.css`, `wwwroot/js/site.js`, `wwwroot/css/notFound.css` and `wwwroot/js/ckeditor/` are also unreferenced. They belong to the storefront, not the admin, so they are outside this task. Both CKEditor pages load CKEditor from the CDN, not from the local copy.

## 5. The one backend change: dashboard data

`HomeController.Index()` used to return a view with no model, so the dashboard had no real data to show. The smallest change that gives it real figures:

- Inject four services that already exist: `IItemService`, `ICategoryService`, `ISalesInvoiceService` and `UserManager<ApplicationUser>`.
- Call only their existing read methods, and fill `AdminDashboardVm`.

There is no new query code, no new service method, no schema change and no write.

| Figure | Source |
|---|---|
| Active products | `GetAllItemsDataAsync` (the `VwItems` view the store uses; active items only) |
| Categories | `ICategoryService.GetAllAsync` |
| Orders, pending orders, recent five, orders by status | `ISalesInvoiceService.GetAllAsync` (`VwSalesInvoices`) |
| Members | `UserManager.GetUsersInRoleAsync("Member")` |
| Products by category, products still on the placeholder image | Computed in memory from the product list |

There is no revenue figure. No order has been paid (payment isn't configured), and showing order totals as revenue would mislead. There is also no chart library: the bars are plain CSS widths taken from the counts.

## 6. Shared components and patterns

- **Page header:** the layout reads `ViewData["Title"]`, `["Subtitle"]`, `["ParentTitle"]` and `["ParentUrl"]` to build the `<title>`, `<h1>` and breadcrumb. Page buttons go in an optional `PageActions` section.
- **Cards:** `.admin-card` with `-header`, `-body` and `-footer`.
- **Tables:** `.admin-table` with a toolbar. `data-table-filter` filters the rows on the current page, shows a live count and an empty row. It does not query the server.
- **Confirm dialog:** add `data-confirm="…"` to a link, a submit button or a handler button. Links still navigate and forms still post exactly as before; the dialog only asks first.
- **Product delete:** keeps the existing AJAX POST to `/Admin/Item/Delete`, with the anti-forgery token and the JSON response, now sent with `fetch`. The row is removed and a toast confirms.
- **Toasts:** `TempData["success"]` and `["error"]` (the same keys the controllers already set) become Bootstrap toasts.
- **Image upload:** a drop zone around the real `<input type="file">`, with the original field name unchanged, plus a live preview.
- **Status badge:** `_StatusBadge` maps the `SharedData.Status` strings to colours and shows "Proccessing" as "Processing" (display only).

## 7. Theme and responsive behaviour

**Theme:**
- `theme-init.js` runs in `<head>` before any stylesheet and sets `data-bs-theme` from `localStorage["lapshop-theme"]`, falling back to the OS setting. Verified: the script comes before the first stylesheet, so there is no flash on load.
- The store and the admin share the same key, so the choice carries between them.
- The toggle button's `aria-label` always names the action ("Switch to dark mode").

**Layout by screen width:**

| Width | Layout |
|---|---|
| ≥ 992 px | Fixed sidebar (264 px). The collapse button narrows it to a 76 px icon rail, persisted in `localStorage["lapshop-admin-sidebar"]` and restored before paint. Labels stay readable by screen readers |
| < 992 px | Sidebar becomes a Bootstrap off-canvas drawer opened from the top bar |
| < 768 px | Lower-priority table columns hide (type, dates, phone) |
| < 576 px | Lists reflow so nothing scrolls sideways (details below). Page buttons go full width |

**Phone list details:**
- Products: price moves under the name. The image-gallery and view-in-store icons hide; both are also on the edit page.
- Categories: the home-page status moves under the name.
- Orders: the total moves under the status. The order number is the link to the details page.
- Users: status and the Lock button move under the name.

**Accessibility:**
- Skip link, landmarks (`aside`, `nav`, `header`, `main`, `footer`), `aria-current="page"` on the active nav item.
- Visible focus rings, labelled form fields, `aria-live` on counts and file names.
- `prefers-reduced-motion` is respected.

## 8. Functional test results

Tested against the running app at `https://localhost:7128`, with scripted HTTP requests and headless Microsoft Edge (DevTools protocol). Credentials were read from the local env file and never printed or written anywhere.

| Test | Result |
|---|---|
| Build | **0 errors.** 97 warnings, the same count as before. No warning comes from a new or changed file; the four admin warnings are `CS8632` in controllers this task did not edit |
| Anonymous request to `/Admin/Home/Index` | 302 to `/Auth/Login?ReturnUrl=…` ✔ |
| Admin login | 302 to `/` ✔ |
| All 17 admin pages (dashboard, product list, search, new and edit; gallery; category list, new and edit; order list; user list; page list and new; slider list and new; settings list and edit) | 200, rendered in the new layout ✔ |
| Order details `/Admin/Order/Details/5` | 200. All 20 posted field names present, form actions `UpdatePickupDetails` and `CancelOrder` present ✔. **No order action was submitted** |
| Member account on admin pages (4 tried) | 302 to `/Auth/AccessDenied` ✔ |
| Dashboard figures against the database | 31 active products, 5 categories, 5 orders, 5 pending, 10 members, all matching (taken before the test product existed) ✔ |
| **Create product** with image and description (temporary "ZZ UI Test Laptop", Id 33) | Saved with description and image, one default gallery row ✔ |
| **Edit product** (form fields submitted exactly as rendered, price changed) | Price updated. **Description, created date and image kept** ✔. Before this change the form had no Description field, so this save would have cleared it |
| Gallery: upload 2 images, set default, delete one | All three worked. The product's main image follows the new default ✔ |
| Client-side validation | Empty product name blocks submit with "Item name is required." ✔ |
| Theme toggle | Switches theme, saves it, updates the label, survives a reload ✔ |
| Sidebar collapse | 264 → 76 px, `aria-pressed` updated, survives a reload ✔ |
| Table filter | "huawei" leaves 1 row and the count reads "1 product". No match shows the empty row ✔ |
| Confirm dialog | Opens with the right title for product delete; closed without confirming ✔ |
| Image preview | Choosing a file shows it at once and shows the file name ✔ |
| Settings with an empty table | List shows the empty state (it crashed before) ✔ |
| Server log during all tests | No errors or exceptions ✔ |
| Log out | Link unchanged (`/Auth/Logout`, GET, as before). Not clicked in the scripted run; the cookie jar was discarded instead |

### Not tested, and why

| Item | Reason |
|---|---|
| **Soft delete of the test product** | The delete request was blocked by this session's safety check because it was bundled with a probe against a real product. **Product 33 ("ZZ UI Test Laptop") is still active and appears in the store.** Delete it from Admin → Products → trash icon, or run the delete again. The endpoint and dialog themselves are unchanged |
| Category create, edit and delete | Not submitted, to avoid adding more records. Category list and edit forms render, keep every original field name and hidden field, and the delete link keeps its original GET URL. **Category CRUD itself is untested in this session** |
| Page, slider and settings saves | Not submitted. Settings save would fail with no settings row: `SettingsService.UpdateAsync` maps the form onto a null entity. This comes from reading the code, not from running it |
| Order actions (processing, shipping, cancel) and the carrier/tracking guard | No order actions were submitted (as the brief required). No order is in "Processing", so the shipping button and its guard never appeared |
| User role toggle and lock | Not clicked, to leave accounts unchanged. Links keep their original URLs |
| Anti-forgery rejection | Not probed |
| Screen-reader pass with real assistive technology | Not done. The structure follows the patterns in section 7 |

## 9. Known limitations (unchanged backend behaviour)

These existed before the redesign and still exist. The UI states some of them where they matter.

1. **Each product save adds the main image to the gallery again.** Reproduced: editing product 33 created a second gallery row with the same file. The edit form shows a note about it.
2. Replacing the main image deletes the old file but keeps its gallery row, which then points at a missing file.
3. Product filters (`Item/Search`) return at most 10 products, while the unfiltered list returns up to 100. The list says so when a filter is active.
4. Category delete, user role toggle and lock/unlock are GET requests without anti-forgery protection (security review finding S4). The confirm dialog adds a prompt, not protection.
5. Gallery POST actions have no `[ValidateAntiForgeryToken]` on the server. The forms send a token, but the server doesn't check it (finding S7).
6. Settings cannot be saved until a settings row exists (section 8).
7. Deleting a category hides it from admin lists and the home page, but its products stay visible in the store. The dialog says so.
8. The table filter searches only the rows on the current page.

## 10. Screenshots

All are in [`docs/ui/screenshots/`](screenshots/), captured from the running app in headless Edge. File names follow `<page>-<theme>-<size>.png`. Sizes: desktop 1440×900, tablet 834×1112, mobile 390×844; full-page captures are taller.

| Page | Light | Dark | Sizes |
|---|---|---|---|
| Dashboard | ✔ | ✔ | desktop, tablet, mobile (full page) |
| Products | ✔ | ✔ | desktop, tablet, mobile |
| Product edit | ✔ | ✔ | desktop, mobile (full page) |
| Product gallery | ✔ | ✔ | desktop |
| Categories | ✔ | ✔ | desktop, mobile |
| Category edit | ✔ | ✔ | desktop |
| Orders | ✔ | ✔ | desktop, mobile |
| Order details | ✔ | ✔ | desktop (full page); dark mobile |
| Users | ✔ | ✔ | desktop, mobile |
| Pages | ✔ | | desktop |
| Sliders | | ✔ | desktop |
| Settings (empty state) | ✔ | ✔ | desktop |
| Collapsed sidebar | ✔ | ✔ | desktop |
| Mobile drawer open | ✔ | ✔ | mobile |
| Delete confirmation | ✔ | ✔ | desktop |
| Storefront home (theme sharing check) | ✔ | ✔ | desktop |

Every capture was checked for the intended theme and for horizontal overflow (none found).

The screenshots taken while product 33 existed show it in the product list and the dashboard count (32 instead of 31). The first light dashboard capture also shows a leftover "Item Has Deleted Successfuly" toast. That was the queued TempData message from the earlier gallery-image delete, and it shows the server-toast path working.

## 11. Data, accounts and safety

- **Database schema, migrations and seed scripts:** untouched. No migration was created or run, and no seed script was run.
- **Accounts:** no user, password hash, role or role assignment was changed. After testing: 11 users, 2 roles, Admin 1, Member 10, the same as before.
- **Orders:** no order changed (0 orders updated, still 5 orders with 10 lines). No payment was attempted.
- **Categories:** no category record changed (0 updated).
- **Products:** existing products were not changed. The only product records written are the temporary test product (Id 33) and its gallery rows (90, 91, 92; row 93 was created and deleted during the test). Item 32's last change is the soft delete from the earlier QA task, before this work.
- **Files:** the test product's two uploaded images are in `wwwroot/Uploads/Items/` and appear as untracked files in git (`01a2a02e-2353-….jpg`, `01a2a02e-97e8-….jpg`).
- **Secrets:** a scan of every file this task created or changed found no passwords, keys, tokens, connection strings or local user paths. The only match is the existing author credit link in the admin footer.
- **Git:** nothing committed or pushed. Changes already in the working tree before this task were left as they were: `LapShop.MVC.csproj`, `Persistance/AppDBContext.cs`, `appsettings.json`, the deleted migrations, `lapshop-storefront-redesign.patch` and `scripts/`.
