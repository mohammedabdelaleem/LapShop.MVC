# LapShop Admin Panel: UI Analysis

Date: 2026-12-23. Written before any admin UI change, from reading the source in `LapShop.MVC/Areas/Admin`, `Views/Shared/_ShopLayout.cshtml`, `wwwroot/css/shop.css` and `wwwroot/js/shop/*`.

## 1. What exists today

### Admin panel

| Part | What is there |
|---|---|
| Layout | `Areas/Admin/Views/Shared/_Layout.cshtml`, built on the **"Purple Admin"** template. The page title is literally "Purple Admin". The template uses Bootstrap **4** (`vendor.bundle.base`) with Bootstrap 5 `data-bs-*` attributes mixed in, a horizontal top bar, and a second menu bar. |
| Assets | `wwwroot/Admin/` holds 2,014 tracked files (72 MB): 60+ vendor plugins, template demo CSS, demo images, `dashboard.js`, `todolist.js` and more. SweetAlert2 and toastr (`latest`) load from CDNs. |
| Controllers | `Home` (dashboard), `Item`, `ItemImages`, `Category`, `Order`, `User`, `Page`, `Slider`, `Settings`. All carry `[Authorize(Roles = "Admin")]`. |
| Views | 19 views. Most wrap their content in template scaffolding (`container-fluid page-body-wrapper > main-panel > content-wrapper`) inside a layout that already provides it, so the content is nested twice. |
| Theme | None. The admin panel is light only. |

### Public website (the reference identity)

| Element | What is there |
|---|---|
| Theme system | `data-bs-theme` on `<html>`, set before first paint by `js/shop/theme-init.js`. The choice is saved in `localStorage["lapshop-theme"]`, and the operating-system setting is followed until the user picks. The toggle lives in `js/shop/shop.js`. |
| Tokens | Two token blocks in `css/shop.css`, light and dark: `--shop-bg`, `--shop-surface`, `--shop-surface-2`, `--shop-border`, `--shop-text`, `--shop-muted`, `--shop-link`, `--shop-primary` (#1d4ed8 in light, #2563eb in dark), `--shop-primary-hover`, `--shop-shadow`. These are mapped onto Bootstrap 5.3's `--bs-*` variables. |
| Type | Inter, self-hosted as a variable font. Headings are bold with slight negative letter-spacing. |
| Shape | 10 px radius on buttons and inputs, 16 px on cards (`.surface`), and one soft shadow token. |
| Components | Bootstrap 5.3.3, Bootstrap Icons, `.btn-icon`, `.surface`, `.data-table`, `.empty-state`, and styling for form controls and validation messages. |
| Brand | `SiteBrand` view component: the `TbSettings` logo if there is one, otherwise a blue rounded square with a laptop icon and the name "LapShop". |

## 2. What is wrong with the current admin panel

1. **It looks like a different product.** It has purple gradients, Material Design Icons and Font Awesome, a different font, and no dark mode. Nothing ties it to the blue, Inter-based storefront.
2. **The dashboard is fake.** It shows "Weekly Sales $15,0000", "Weekly Orders 45,6334", "Visitors Online", a "Recent Updates" card about a "School Website", stock photos, a calendar widget and two demo charts, all hardcoded. None of it is LapShop data.
3. **The top bar is full of dead controls.**
   - A search box ("Search projects") that does nothing.
   - Fake message and notification dropdowns with stock faces.
   - "Activity Log", fullscreen, power and settings icons.
   - Logo links pointing to `index.html`.
4. **Pages are generic and broken in places.**
   - Most pages are titled "Data table" or "Form elements", with "Default form / Basic form layout" captions and breadcrumbs pointing to `#`.
   - Product and category tables render images at full size.
   - The products page uses an id called `order-listing` and is headed "Items".
5. **There are dead links.**
   - The user list has a Delete button, but `UserController` has no such action.
   - The slider list links to a `Details` action that doesn't exist.
   - "Back to List" on Page Details points to `Index` (which doesn't exist), and Cancel on Settings Edit points to `Setting/Index`.
   - The slider form's "Back To List" goes to Categories.
6. **Behaviour and markup are inconsistent.**
   - Bootstrap 4 and 5 classes are mixed (`form-group`, `font-weight-bold`, `thead-dark`, `float-sm-right`).
   - There are three different delete-confirmation styles: SweetAlert, `confirm()`, and none at all.
   - Form layouts differ between pages, inline `style=""` is everywhere, and the image-preview script is copied into four views.
7. **Data can be lost.** The product edit form has **no Description field**, so every save erases the description. This is the known limitation recorded in the verification report.
8. **Settings with no data crash.** `Settings/List` dereferences `Model` while `TbSettings` is empty, which throws a 500.
9. **It doesn't work on mobile.** The template's mobile menu toggle relies on template JavaScript, and wide tables overflow.
10. **It is heavy.** Every admin page loads about 15 CSS/JS files (Chart.js, a datepicker, todolist and others) that the pages don't use.

## 3. Unnecessary template parts (to remove)

- The fake dashboard: the statistic cards, the "Recent Updates" card, the datepicker, the charts, `dashboard.js` and the `circle.svg` decorations.
- The top bar search, the message and notification dropdowns, the activity log, fullscreen, power and settings icons, and the stock face images.
- The Purple Admin CSS (`demo_3/style.css`, `vendor.bundle.base.*`), MDI, Font Awesome 4/6, the bootstrap-datepicker, Chart.js, DataTables (BS4 build and CDN 2.3.3), and the template scripts (`off-canvas`, `hoverable-collapse`, `misc`, `settings`, `todolist`, `jquery.cookie`, `data-table.js`).
- The SweetAlert2 and toastr CDN dependencies, replaced by Bootstrap modals and toasts that follow the theme.
- `Areas/Admin/Views/Item/ItemImages.cshtml`: no action renders it.
- `Areas/Admin/Views/Shared/_Layout.cshtml.css`: a scoped CSS file whose bundle is never linked.
- The whole `wwwroot/Admin/` folder, once no view references it. It must be checked for references first.

## 4. What should be shared with the public website

- **One theme engine.** Reuse `theme-init.js` without changes (same storage key, no flash on load) and move the toggle logic into a shared script, so a theme chosen on the storefront carries over to the admin panel and back.
- **One token set.** Move the font, the light and dark tokens, and the base components (buttons, `.btn-icon`, form controls, validation, `.surface`, `.data-table`, `.empty-state`, dropdowns) from `shop.css` into a shared stylesheet that both layouts load. The storefront must look the same after the move.
- **Brand.** The same blue brand mark and "LapShop" wordmark, the same Inter type, and the same 10/16 px radii.
- **Libraries.** Bootstrap 5.3.3, Bootstrap Icons and jQuery, already in `wwwroot/lib`. No new dependencies.

## 5. What stays admin-specific

- The application shell: a fixed sidebar that collapses to an icon rail on desktop and becomes an off-canvas drawer on mobile, plus a top bar with breadcrumb, theme toggle and account menu.
- Admin tokens for the sidebar surface and the status-badge colours.
- Dashboard statistic cards, filter toolbars, a denser data-table variant with thumbnails, status badges, the image-upload drop zone with preview, the gallery grid, a confirmation modal and toasts.

## 6. Files to redesign

| Area | Files |
|---|---|
| Shell | `Areas/Admin/Views/Shared/_Layout.cshtml`, a new `_AdminSidebar.cshtml`, a new `_ConfirmModal.cshtml`, and `_Toaster.cshtml` (Bootstrap toasts) |
| Dashboard | `Home/Index.cshtml`, plus a small, read-only change to `Areas/Admin/Controllers/HomeController.cs` and a new `ViewModels/AdminDashboardVm.cs`. The controller currently passes no data, so there is nothing real to show without this. It uses only the existing services' read methods. |
| Products | `Item/List.cshtml`, `Item/Edit.cshtml` (adding the missing Description field to stop the data loss), `ItemImages/List.cshtml` |
| Categories | `Category/List.cshtml`, `Category/Edit.cshtml` |
| Other existing sections | `Order/List`, `Order/Details`, `User/List`, `Page/List`, `Page/Edit`, `Page/Details`, `Slider/List`, `Slider/Edit`, `Settings/List`, `Settings/Edit`, `Shared/Error` |
| Shared assets | New `wwwroot/css/lapshop-base.css`, `wwwroot/css/admin.css`, `wwwroot/js/theme.js`, `wwwroot/js/admin/admin.js`; edits to `wwwroot/css/shop.css`, `wwwroot/js/shop/shop.js` and `Views/Shared/_ShopLayout.cshtml` to use the shared files |

## 7. Constraints carried into the implementation

- Keep every route, form field name, HTTP method and antiforgery token as it is. That includes GET links the security review flagged, such as category delete and the role toggle: changing the verb would be a backend change.
- Make no schema, data, account, role, checkout or payment changes.
- Show only real metrics. There is no revenue figure, because no order has been paid, and no visitor analytics, because the app doesn't track visitors.
- Product edit still has backend issues: a duplicate gallery row on each save, and orphaned gallery rows after an image is replaced. These stay documented, not hidden.
