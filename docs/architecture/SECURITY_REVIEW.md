# LapShop: Security Review

[← Back to README](../../README.md)

**Scope:** a source-code review of the `LapShop.MVC` project, done while writing the project documentation (2026-12-23).

**Method:** reading controllers, services, configuration, views and git history.

**Limits:**

- None of the findings below was exploited or tested against the running application, and no code was changed.
- Runtime results quoted here come from the earlier [feature verification](../testing/LapShop_Feature_Verification_Report.md).
- This is not a penetration test.

No secret values appear in this document. Where a secret was found, only its location and length are given.

## 1. Summary

| # | Finding | Severity | Status |
|---|---|---|---|
| S1 | `POST /api/Items` and `DELETE /api/Items/{id}` need no authentication | **Critical** | Open (code inspection) |
| S2 | Registration accepts a `Role` value from any visitor, including `Admin` | **Critical** | Open (code inspection) |
| S3 | Order prices are taken from the client-side cart cookie | **High** | Open (code inspection) |
| S4 | Admin role changes, account lock and category delete use GET, with no CSRF protection | **High** | Open (code inspection) |
| S5 | An SMTP password was committed to git history and pushed to `origin/master` | **High** | Open: the credential needs rotating |
| S6 | `OrderSuccess` loads any invoice by id with no ownership check | **Medium** | Open; only reachable once Stripe keys are configured |
| S7 | Several POST actions are missing `[ValidateAntiForgeryToken]` | Medium | Open |
| S8 | Uploaded files keep their client extension and are served from `wwwroot` without type checks | Medium | Open (admin-only) |
| S9 | Seeded accounts and their shared password hash are in source and migrations | Medium | Open |
| S10 | Open redirect through `returnUrl` on login and register | Low–Medium | Open |
| S11 | The validators are never registered; an empty password causes a 500 | Low | Confirmed at runtime |
| S12 | Smaller issues: user enumeration, `IsDisabled` not enforced, email confirmation, mass assignment and others | Low | Open |

## 2. Authentication

| Aspect | Implementation | Assessment |
|---|---|---|
| Identity setup | `AddIdentity<ApplicationUser, ApplicationRole>` with EF stores and default token providers | Standard |
| Password policy | No `PasswordOptions` override, so the Identity defaults apply: at least 6 characters, with digit, lowercase, uppercase and non-alphanumeric characters required | Acceptable; the stricter 8-character regex in `RegexPatterns` is not enforced (S11) |
| Lockout | `PasswordSignInAsync(..., lockoutOnFailure: true)`. The login action also turns `LockoutEnabled` on for the user. Identity defaults apply: 5 attempts, 5 minutes. | Good |
| Auth cookie | Name `Cookie`, `HttpOnly = true`, 800-minute **sliding** expiry, `isPersistent: true` on login | The long sliding lifetime and persistent cookie increase the risk if a device is shared. `SecurePolicy` is left at the default (`SameAsRequest`); the app redirects to HTTPS. |
| Email confirmation | `SignIn.RequireConfirmedEmail = true`, but there is no confirmation-email flow. `Register` signs the new user in directly with `SignInAsync`, which skips that check. | Functional gap: later password sign-ins by newly registered users will be refused (`IsNotAllowed`) |
| Password reset | `VerifyEmail` generates a reset token and emails a link; `ChangePassword` calls `ResetPasswordAsync` | The token is validated by Identity. The `ModelState` check in `ChangePassword` is commented out. `VerifyEmail` reveals whether an email is registered (S12). |
| Login failures | An unknown email and a wrong password both show "Invalid login attempt." | Good |

## 3. Authorization

| Area | Protection | Verified at runtime? |
|---|---|---|
| All 9 admin controllers | `[Authorize(Roles = "Admin")]` at class level | Yes: members get `/Auth/AccessDenied` |
| Storefront `OrderController` (cart, checkout, orders) | `[Authorize]` at class level | Yes |
| `AuthController`, `HomeController`, `ItemController`, `PageController`, `ReviewController` | Anonymous | n/a |
| `ApiControllers/ItemsController`, `SettingController` | **Anonymous** (no attribute) | No; see S1 |

### Ownership checks

| Resource | Check | Result |
|---|---|---|
| Cart | The cookie name includes the authenticated user id (`Cart_<userId>`), and the server reads only that user's cookie | Verified: carts were isolated between members, including in the same browser |
| My orders | `WHERE UserId = currentUserId` | Verified |
| Order details | 404 unless `order.UserId == currentUserId` or the user is an Admin | Verified: 404 for every cross-member pair |
| Order success page | **None** (S6) | Not tested |
| Order creation | `UserId` comes from the claim, not the form | Verified (orders #1–#5 belong to the right members) |

## 4. Findings and remediation

### S1: Anonymous write operations on `api/Items` (Critical)

`ApiControllers/ItemsController.cs` has no `[Authorize]`:

- `POST /api/Items` binds a full `TbItem` from JSON and saves it, which can also update an existing product if `Id` is set.
- `DELETE /api/Items/{id}` soft-deletes any product and **deletes its image files from disk** (`ItemService.DeleteAsync` calls `DeleteAllImagesForItemIdAsync`).

`[ApiController]` endpoints do not check antiforgery tokens, so these can be called directly by anyone who can reach the site.

**Remediation:** add `[Authorize(Roles = DefaultRoles.Admin)]` to the write actions, or to the whole controller, keeping `[AllowAnonymous]` on the GETs if public reads are wanted. Better still, remove the write endpoints if nothing uses them. Bind a request DTO instead of the entity.

### S2: Role escalation through registration (Critical)

`RegisterRequest.Role` is `[ValidateNever]` and bound from the form. The Register view shows the role picker only to admins, but `AuthController.Register` (POST) uses `model.RegisterReq.Role` for **any** caller. If the role doesn't exist, it is even created with `RoleManager.CreateAsync`. An anonymous visitor who posts `RegisterReq.Role=Admin` would get an admin account.

**Remediation:** ignore `Role` unless `User.IsInRole(DefaultRoles.Admin)`, allow only the existing roles, and never create roles from user input. Consider moving admin user creation into the admin area.

### S3: Price tampering through the cart cookie (High)

The cart is plain JSON in the `Cart_<userId>` cookie. `HttpOnly` stops page scripts from reading it, but **the user can still edit their own cookie**. The cookie is neither signed nor encrypted. `CartService.SaveOrderAsync` copies `cartItem.Price` into `TbSalesInvoiceItems.InvoicePrice` and the invoice `Total`, and `PlaceOrder` sends the same prices to Stripe as `UnitAmount`. A user could pay any price they choose.

**Remediation:** keep only `ItemId` and `Quantity` client-side, or protect the cookie with ASP.NET Core Data Protection. At checkout, always reload prices and names from `TbItems`, and validate quantities, for example 1–N, product active.

### S4: State-changing GET actions in the admin area (High)

| Action | Verb | Effect |
|---|---|---|
| `Admin/User/UpdateUserRole?UserId=…&RoleName=…` | GET (`[HttpPost]` commented out) | Adds the role, or removes it if already present |
| `Admin/User/LockUnlock/{id}` | GET | Locks an account for 100 years, or unlocks it |
| `Admin/Category/Delete/{id}` | GET | Soft-deletes a category |

Browsers send the admin's authentication cookie on cross-site top-level GET navigation, because the cookie uses the default `SameSite=Lax`. A malicious link or page opened by a signed-in admin could therefore make the attacker's account an Admin. The links in `Admin/Views/Slider/List` and `Page/List` also point to Delete actions; review those controllers the same way.

**Remediation:** make these `[HttpPost]` with `[ValidateAntiForgeryToken]`, submitted from forms. Also consider a global `AutoValidateAntiforgeryTokenAttribute` filter.

### S5: Credential in git history (High)

Commit `505d16b` (2025-09-19) has non-empty `EmailSettings.Username`, `From` and a 19-character `EmailSettings.Password` in `LapShop.MVC/appsettings.json`. That commit is on `origin/master`, so it has been pushed to GitHub. The current file has these values empty.

**Remediation:**

1. Revoke or rotate that SMTP or app password now. Removing it from the file does not revoke it.
2. If the repository is or was public, treat the credential as exposed. Rewriting history (for example with `git filter-repo`) is optional once the credential is revoked, and it needs coordination with collaborators.
3. Keep secrets in user-secrets, environment variables or a vault. Add a secret scanner, such as GitHub secret scanning or gitleaks, to CI.

### S6: Missing ownership check on `OrderSuccess` (Medium)

`OrderController.OrderSuccess(int id)` loads `TbSalesInvoices` by id with `User` and line items, and renders it for any signed-in user. With Stripe configured, user A could open `/Order/OrderSuccess?id=<B's order>` and see B's order details. Today the call to `SessionService.Get` throws first, because the keys are empty and `SessionId` is NULL. That is an accident of configuration, not a control.

**Remediation:** apply the same check as `Details` (`invoice.UserId == userId || IsInRole(Admin)`). Ideally, confirm payment with a Stripe webhook rather than on this GET.

### S7: Missing antiforgery validation (Medium)

These POST actions have no `[ValidateAntiForgeryToken]`, and there is no global filter:

- `Order/PlaceOrder`
- `Admin/ItemImages/Upload`
- `Admin/ItemImages/SetDefault`
- `Admin/ItemImages/Delete`

The forms do render tokens, through the form tag helper, but the server never checks them. `Order/AddToCart` is a GET that changes state; the impact is low.

**Remediation:** add the attribute, or register `AutoValidateAntiforgeryTokenAttribute` globally.

### S8: Unrestricted upload type (Medium, admin-only)

`FileService.UploadImageAsync` keeps `Path.GetExtension(image.FileName)` and writes to `wwwroot/Uploads/<Folder>`, which static files serve directly. There is no content-type, extension or size check. An admin account, or an attacker who has one (see S2 and S4), could upload `.html` or `.svg` files that run script on the site's origin.

**Remediation:** allow only image extensions and MIME types (`.jpg`, `.jpeg`, `.png`, `.webp`), check magic bytes, cap the size, and consider serving uploads with `X-Content-Type-Options: nosniff`.

### S9: Seeded accounts and password hashes in source (Medium)

`Abstractions/Consts/DefaultUsers.cs` and the migration seed data contain fixed ids, security stamps and **password hashes** for the admin and ten members. All eleven hashes are identical, so every seeded account has the same password. Anyone with the repository can run offline guessing against the hash, and any database built from these migrations, including a production one, starts with these accounts.

**Remediation:** for anything beyond local demos, do not seed users with passwords in migrations. Create the first admin from configuration or a one-time setup step, and force a password change. Do not reuse the demo password anywhere else.

### S10: Open redirect (Low–Medium)

`AuthController.Login` and `Register` call `Redirect(returnUrl)` without `Url.IsLocalUrl`. A crafted link such as `/Auth/Login?returnUrl=https://evil.example` sends the user to an external site after a real login.

**Remediation:** use `LocalRedirect` or check `Url.IsLocalUrl(returnUrl)`.

### S11: Validators not registered; null-password crash (Low, confirmed)

`LoginRequestValidator` and `RegisterRequestValidator` exist, but FluentValidation is never added to DI, and `LoginRequest` has no data annotations. Posting the login form with an empty password reaches `PasswordSignInAsync(user, null, …)`, which throws `ArgumentNullException` (HTTP 500). This was seen during verification.

**Remediation:** register the validators and validate them in the actions, for example with `AddValidatorsFromAssembly` plus manual or auto validation, or add `[Required]` to `LoginRequest`.

### S12: Smaller issues (Low)

- **User enumeration:** `VerifyEmail` answers "User Not Found" for unknown emails.
- **`ApplicationUser.IsDisabled` is never checked** at sign-in; locking is done through `LockoutEnd` instead.
- **Mass assignment in admin actions:**
  - `Admin/ItemController.Save` binds the whole `TbItem` entity.
  - `Admin/OrderController.UpdatePickupDetails` maps the whole posted `TbSalesInvoice` onto the stored row with Mapster. Fields missing from the form can overwrite stored values, such as `UserId` or `Total`, with defaults.

  Bind explicit view models instead.
- **Stored HTML:** `Views/Page/Index.cshtml` renders admin-authored page content with `@Html.Raw`. This is acceptable for trusted admins, but combined with S2 or S4 it becomes stored XSS.
- **Error handling:** `CartService.SaveOrderAsync` swallows exceptions and returns `-1`, and `PlaceOrder` continues regardless. Several services catch and ignore exceptions, so failures leave no trace in logs.
- **Configuration:** `AllowedHosts` is `*`. The Stripe success and cancel URLs are hardcoded to `https://localhost:7128/`. CKEditor 4 is loaded from a CDN without Subresource Integrity (the admin redesign removed the SweetAlert2 and toastr CDN scripts).

## 5. Configuration and secret management

| Setting | Location | Current state |
|---|---|---|
| `ConnectionStrings:constr` | `appsettings.json` | Local default instance, Windows authentication, so no password is in the file. `TrustServerCertificate=True` is fine locally but not in production. |
| `StripeKeys:SecretKey`, `PublishableKey` | `appsettings.json` | Empty strings. No user-secrets are configured. |
| `EmailSettings:*` | `appsettings.json` | Server and port set; user, sender and password empty. A previous value is in git history (S5). |
| User-secrets | `UserSecretsId` in the csproj | Supported; loaded automatically in the Development environment |
| Demo account passwords | Not in the repository | Kept in a local file outside the repository, never printed or committed during testing |

**Recommendations:**

- Keep `appsettings.json` free of real values, and supply secrets through user-secrets in development and environment variables or a secret store when deployed (for example `StripeKeys__SecretKey`).
- Add `appsettings.*.local.json` and any `.env` files to `.gitignore` if such files are introduced.
- Rotate the credential from S5.

## 6. Suggested order of fixes

1. S1 and S2: one-line authorization fixes that close the critical holes.
2. S5: revoke the leaked SMTP credential.
3. S3: recompute prices on the server at checkout.
4. S4 and S7: POST plus antiforgery everywhere; consider the global filter.
5. S6: ownership check on `OrderSuccess`, plus a Stripe webhook.
6. S8–S12.
