# LapShop: .gitignore Configuration Report

Date: 23 December 2026. Branch: `feature/storefront-redesign`. Nothing was staged, committed or pushed.

> **Repository path.** The brief names `D:\Projects\Backend\LapShop`. That folder does not exist. The LapShop repository is `D:\Projects\Backend\LapShop.MVC` (git top level), and all work was done there.

## 1. Repository structure reviewed

| Path | What it is | Tracked |
|---|---|---|
| `LapShop.sln` | The only solution | yes |
| `LapShop.MVC/` | The only project: ASP.NET Core MVC on .NET 9 (Controllers, Areas/Admin, Views, Models, Services, Persistance, Migrations, ViewModels, Contracts) | yes |
| `LapShop.MVC/wwwroot/css`, `js`, `lib` | Required static assets (Bootstrap, Bootstrap Icons, jQuery, validation, Inter font, site CSS and JS) | yes |
| `LapShop.MVC/wwwroot/Uploads/` | Images the application displays **and** the folder the admin panel uploads into (section 4) | yes, 216 files |
| `LapShop.MVC/wwwroot/Frontend/` | Old storefront template, 3,448 files, 122 MB. No view references it any more | yes |
| `scripts/seed/LapShop_DemoSeed.sql` | Demo catalog seed script (section 5) | untracked |
| `docs/` | Architecture, testing, UI and repository documentation, screenshots | untracked |
| `lapshop-storefront-redesign.patch` | `git format-patch` export of 6 commits | untracked |
| `.vs/` | Visual Studio local state | ignored |

- There is only one `.gitignore`, at the root. No nested ignore files exist.
- There is no Node tooling (no `package.json`, `libman.json` or lock file). The only `package.json` files belonged to the deleted `wwwroot/Admin` vendor folder.
- Initial `git status --short`: **2,113 entries**. Most are earlier work in progress: 2,014 deleted files from `wwwroot/Admin` (removed by the admin redesign), 54 migration lines, and the admin and storefront changes.

## 2. Existing ignore rules

The root `.gitignore` (362 lines, CRLF) is GitHub's standard `VisualStudio.gitignore`, added in commit `94d228d`. It already covered most of the brief, so those rules were **kept unchanged and not duplicated**.

| Brief item | Already covered by |
|---|---|
| `bin/`, `obj/` | `[Bb]in/`, `[Oo]bj/` |
| `TestResults/` | `[Tt]est[Rr]esult*/` |
| `BenchmarkDotNet.Artifacts/`, `publish/` | same names |
| `*.cache`, `*.pdb` | `*.[Cc]ache`, `*.pdb` |
| `.vs/`, `*.user`, `*.suo`, `*.userosscache`, `*.sln.docstates` | same names |
| `logs/`, `*.log`, `*.tmp` | `[Ll]ogs/`, `*.log`, `*.tmp` |
| `node_modules/` | same |
| Database files | `*.mdf`, `*.ldf`, `Backup*/` |
| Certificates | `*.pfx`, `*.publishsettings` |

`*.pdb` comes from the template. The project's workflow does not need symbol files in git, so the rule was left as it is.

## 3. New rules added

A single block was appended at the end, marked "LapShop project-specific rules", in the file's CRLF line endings. Nothing above it was edited.

| Section | Rules | Why |
|---|---|---|
| IDE | `.idea/`, `*.sln.iml` | Rider, which the template does not cover |
| Backups and exports | `*.bak`, `*.old`, `*.orig`, `*.bacpac` | SQL Server backups and exports, merge leftovers |
| Patch exports | `/*.patch`, `/*.diff` (repository root only) | The root patch is a `format-patch` export of 6 commits that are all already in history (`e7b79f0` … `2579f6f`). Patches in sub-folders stay trackable |
| Secrets | `.env`, `.env.*`, `*.env`, `!.env.example`, `**/appsettings.Local.json`, `**/appsettings.*.Local.json`, `**/appsettings.*.local.json`, `**/secrets.json` | Local secret files. `*.env` also catches files named like the local demo-credentials file if one is ever copied into the repository |
| Keys | `*.pem`, `*.key`, `*.p12` | Private keys and certificate bundles (`*.pfx` already ignored) |
| Runtime uploads | `LapShop.MVC/wwwroot/Uploads/{Items,Categories,Pages,Sliders,Settings}/*`, `!LapShop.MVC/wwwroot/Uploads/*/.gitkeep` | Section 4 |

Rules for frontend build tools (`dist/`, `coverage/`, `npm-debug.log*` and similar) were **not** added, because the project uses no such tools.

## 4. Uploads and product images

### What was verified

- **Upload lifecycle:** `Services/FileService.cs` saves every admin upload to `wwwroot/Uploads/<folder>/<GUID>.<ext>`. It is called from five admin controllers: Item → `Items`, Category → `Categories`, Page → `Pages`, Slider → `Sliders`, Settings → `Settings`.
- **Naming:** the demo catalog images and new uploads both use GUID file names. No file-name pattern can tell them apart, so a narrower name-based rule was not possible.
- **What the application needs** (read-only queries against the `LapShop` database):

| Folder | Files on disk | Tracked | Referenced by the database |
|---|---|---|---|
| `Uploads/Items` | 162 | 160 | 88 names. 87 are on disk, including 85 tracked demo images. The 2 untracked files are the temporary admin-test product's images. The 1 missing file belongs to soft-deleted QA item 32, whose images were removed by the soft delete |
| `Uploads/Categories` | 15 | 15 | 5, all present and tracked |
| `Uploads/Pages`, `Sliders`, `Settings` | 4, 10, 14 | all | 0 rows in their tables. Tracked files are left over from earlier development |
| `Uploads/Test`, `Video`, `website` | 10, 1, 2 | all | Not referenced by any view, controller, script or stylesheet |

### Decision

Ignore new files in the five folders FileService writes to. Do **not** ignore `wwwroot/` or `Uploads/` as a whole.

This keeps every demo image, because `.gitignore` never affects tracked files. All 160 item images and 15 category images are still tracked (checked with `git ls-files` after the change), and a change to one of them still shows in `git status`. New uploads made while testing or running the site locally no longer appear as untracked files.

**Consequence:** to add a new image to the repository on purpose, for example for an updated seed, use `git add -f <path>`. The `.gitignore` block and this report both say so.

- `.gitkeep`: none added. Every upload folder already contains tracked files, so the folders exist in every clone.
- `Uploads/Test`, `Video` and `website` have no ignore rule. They are not runtime upload targets.
- **No image was deleted, moved, renamed or modified, and no database image reference was changed.**

## 5. Demo and seed files

| File | Purpose | Assessment |
|---|---|---|
| `scripts/seed/LapShop_DemoSeed.sql` (28 KB, untracked) | Idempotent, insert-only seed: adds the brand categories, item types and operating systems, 31 laptops and their gallery rows. Its image names match the tracked files in `Uploads/Items` | **Not ignored.** Useful for anyone who wants the demo catalog, and it pairs with the tracked images. Your decision: commit it (recommended, alongside the README's demo section), or keep it local and add it to `.git/info/exclude` |
| `docs/testing/LapShop_Image_Inventory.csv` | Inventory of the source images and their mapping to products | Not ignored. It documents the seed |
| `docs/testing/*.md` (7 reports) | Seeding analysis, image mapping, seeding report, feature verification, demo guide, README documentation report | Not ignored. **4 of them contain local Windows paths** (section 6) |
| `docs/testing/screenshots/` (3 PNGs) | Original QA screenshots; the README copies are in `docs/screenshots/` | Not ignored. Small and referenced by the reports |
| `docs/ui/screenshots/` (47 PNGs) | Admin redesign screenshots, referenced by the UI report | Not ignored |
| `*.bak` and `.bacpac` backups | None exist in the repository | Now ignored |

## 6. Sensitive files

- **Ignored from now on:** `.env` files, local `appsettings` overrides, `secrets.json`, private keys and certificates (section 3).
- **Tracked configuration, checked with values hidden:**
  - `appsettings.json`: `StripeKeys:SecretKey`, `StripeKeys:PublishableKey` and `EmailSettings:Password` are **empty**. `ConnectionStrings:constr` uses Windows authentication and contains no password. The working copy has an uncommitted change to the connection string from before this task; it was not touched.
  - `appsettings.Development.json` and `Properties/launchSettings.json` contain no secrets.
  - The project uses user-secrets (`UserSecretsId` in the csproj). That store lives in the user profile, outside the repository.
- **Requires action outside this task:** the security review (`docs/architecture/SECURITY_REVIEW.md`, finding S5) found a real SMTP password in **already-pushed** history (commit `505d16b`). `.gitignore` cannot fix history. **Rotate that password.** Rewriting history is optional and only worthwhile after rotation.
- **Local paths in documentation:** `LapShop_Demo_Guide.md` and `LapShop_Feature_Verification_Report.md` name the local path of the demo-credentials file. `LapShop_Image_Mapping_Report.md` and `LapShop_Seeding_Analysis.md` name a local Downloads folder. None contain passwords. Consider replacing these with generic placeholders before publishing. Not changed here, because the task allows editing only `.gitignore`.

## 7. Already tracked files that need a separate decision

`.gitignore` does not affect these. No `git rm --cached`, staging, restoring or deleting was done.

| Files | Situation | Safe next step |
|---|---|---|
| 203 upload images in `Uploads/{Items,Categories,Pages,Sliders,Settings}` | Tracked and now matched by the new rules (`git ls-files -ci --exclude-standard`). **Intended:** they are the demo assets and stay tracked | None. To stop tracking an obsolete one later: `git rm --cached <file>`, then commit |
| ~110 tracked images in those folders that the database does not reference (75 in Items, 10 in Categories, plus Pages, Sliders and Settings) | Older uploads from earlier development | Decide whether to keep them. If not: `git rm` in a dedicated commit after confirming no seed or page needs them |
| `Uploads/Test` (10), `Uploads/Video` (1), `Uploads/website` (2) | Not referenced by any code | Same as above |
| `wwwroot/Frontend/` (3,448 files, 122 MB) | Old storefront template. No view references it | Remove with `git rm -r` in a dedicated commit after one more reference check. This is the largest weight in the repository |
| `wwwroot/Admin/` (2,014 files) | Already deleted in the working tree by the admin redesign, not yet staged | Stage the deletion when committing the redesign |
| 54 migration lines | Old migrations deleted and two new ones (`20261129…_startAgain`, `_addViews`) untracked, from before this task | Commit them together so the migration history stays consistent |

## 8. Verification commands and actual results

```
git check-ignore -v --no-index <path>      # each sample path below
git ls-files -ci --exclude-standard        # tracked files matched by ignore rules
git ls-files LapShop.MVC/wwwroot/Uploads/Items | wc -l
git status --short                          # before and after, diffed
git status --short --ignored
git diff --cached --name-only
```

**Ignored as expected:**
- Build and IDE: `LapShop.MVC/bin/...` (`[Bb]in/`), `obj/...`, `.vs/...`, `*.csproj.user`, `logs/app.log`, `*.pdb`, `TestResults/...`, `publish/...`, `.idea/...`, `node_modules/...`.
- Secrets: `.env`, `.env.local`, `LapShop.MVC/.lapshop-demo.env`, `appsettings.Local.json`, `appsettings.Development.local.json`, `secrets.json`, `cert.pem`, `private.key`.
- Database and exports: `LapShop.bak`, `backup/LapShop.bak`, `LapShop.bacpac`, `data/LapShop.mdf`, `lapshop-storefront-redesign.patch`.
- Uploads: new files in `Uploads/Items`, `Categories` and `Sliders`, including the two test-product images.

**Still trackable as expected:**
- Source and configuration: `.env.example` (negated), `appsettings.json`, `appsettings.Development.json`, `launchSettings.json`, `Program.cs`, a controller, an admin controller, a view, a model, a service, `AppDBContext.cs`, a migration.
- Static assets: `wwwroot/css/admin.css`, `wwwroot/js/admin/admin.js`, `wwwroot/lib/bootstrap/.../bootstrap.min.css`, the Inter font, `Uploads/Items/.gitkeep` (negated), `Uploads/Test/1.jpg`, `Uploads/website/boat.svg`.
- Docs and scripts: `scripts/seed/LapShop_DemoSeed.sql`, `docs/ui/...md`, `docs/testing/LapShop_Image_Inventory.csv`, `docs/screenshots/storefront-home.png`, `docs/patches/example.patch` (sub-folder patch not ignored), `README.md`, `LapShop.sln`.

**Other checks:**
- Tracked files matching ignore rules: only the 203 intended upload images. No source, library or documentation file matches.
- Item and category images still tracked after the change: 160 and 15.
- Staged files: 0.

## 9. Final Git status

The only differences between the initial and final status:

```
+  M .gitignore
-  ?? LapShop.MVC/wwwroot/Uploads/Items/01a2a02e-2353-7fba-a431-311d8afd81dc.jpg   (now ignored)
-  ?? LapShop.MVC/wwwroot/Uploads/Items/01a2a02e-97e8-7357-99a2-7dd1cc9c5f53.jpg   (now ignored)
-  ?? lapshop-storefront-redesign.patch                                          (now ignored)
```

- Entries: 2,113 before, 2,111 after. This report then adds `docs/repository/` inside the already-untracked `docs/` folder.
- Nothing staged, nothing committed, nothing pushed.
- No file deleted, moved or modified apart from `.gitignore` and this new report.

## 10. Remaining recommendations

1. **Rotate the SMTP password** found in pushed commit `505d16b` (security finding S5).
2. Decide on `scripts/seed/LapShop_DemoSeed.sql`. Committing it is recommended.
3. Replace the local Windows paths in the four testing reports before the docs are pushed.
4. Remove the unreferenced `wwwroot/Frontend/` template (122 MB) in a dedicated commit.
5. Review the unreferenced tracked uploads (section 7) and remove the ones no longer needed.
6. Delete the temporary admin-test product (Id 33) through the admin panel. Its two images are now ignored, and a soft delete also removes them from disk.
7. Optionally add a `.env.example` or an `appsettings.Local.json` template if you want a documented local-secrets file. The ignore rules already allow `.env.example`.
