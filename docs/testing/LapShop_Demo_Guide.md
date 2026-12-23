# LapShop — Demo Guide

## Before the demo

1. Make sure SQL Server (`.`) is running and the `LapShop` database exists.
2. Optional, and safe to repeat: `sqlcmd -S . -E -C -d LapShop -b -i scripts/seed/LapShop_DemoSeed.sql`. It adds only what is missing.
3. Start the app from `LapShop.MVC`: `dotnet run --launch-profile https`, then open **https://localhost:7128**.
4. The demo accounts' passwords are in `C:\Users\moham\.lapshop-demo.env`. Type them in yourself; don't put them on screen.
5. Have a laptop photo (jpg or png) ready on your desktop for the upload step.

> **Checkout note:** the Stripe keys are not configured, so clicking **Continue to payment** (Place Order) saves the order and then shows an error page. Stop the demo at the checkout page, or explain this first. See part 2, step 7.

## Part 1 — Admin

1. **Login.** Click the person icon, then sign in as `admin@lap-shop.com`. You land on the storefront.
2. **Dashboard.** Open **https://localhost:7128/Admin** and show the admin menu.
3. **View products.** Go to **Items** (`/Admin/Item/List`). It lists 31 laptops with thumbnails. Use the Category and Item Type filters, for example *Alienware* + *Gaming*.
4. **Create a product.** Click **New**. Fill in the name (for example "Demo Laptop"), Category (*HP*), Item Type (*Everyday*), OS (*Windows 11 Home*), Sales price, Purchase price, RAM, Processor, and so on. Choose your photo under Image and click **Save**. The product appears in the list with its picture.
5. **Image upload and gallery.** Open the new product's images page (`/Admin/ItemImages/List?itemId=<id>`). Upload another photo, then click **Set as Default** on it. The main image changes on the storefront.
6. **Edit.** Edit the *new demo product* only (change the price) and save.
   - ⚠️ Don't edit a seeded product. The edit form has no Description field, so saving clears the description (an existing bug).
7. **Categories and brands.** Open **Categories** (`/Admin/Category/List`). It shows Alienware, Dell, ASUS ROG, HP and Huawei with images. The app has no separate Brand table; categories act as brands.
8. **Orders.** Open **Orders** (`/Admin/Order/List`) to show the members' orders.
9. **Clean up.** Delete the demo product from the Items list. Deleting also removes its uploaded image files.
10. Log out.

## Part 2 — Customer

1. **Login.** Sign in as one of `member1@lap-shop.com` to `member5@lap-shop.com`.
2. **Browse.** On the home page, show **Shop by category** (Alienware, ASUS ROG, Dell, HP), **Latest arrivals** and **Recommended**. Click **Laptops** in the header for all 31 products.
3. **Category.** Click the **Alienware** tile on the home page to see its 10 products.
   - The Dell category page shows 10 of its 17 products (an existing page-size limit). Use **Laptops** to show them all.
4. **Product details.** Open *Alienware x17 R2*, *Dell XPS 13 9345* or *Alienware m15 R6 Lunar Light*. Click through the gallery thumbnails, then show the description and the specifications table (CPU, RAM, storage, screen, OS, type, brand).
5. **Add to cart.** Click **Add to cart** on two or three products, then open the cart icon.
6. **Update quantities.** Change a quantity to 2; the line total and cart total update. Remove one item.
7. **Checkout.** In the cart, click **Proceed to checkout**. Name, city and address are prefilled from the account; add a phone number and a note.
   - **Safe stopping point:** show the order summary on this page.
   - If you click **Continue to payment**, the order is saved as *Pending* and then an error page appears, because Stripe isn't configured. Open **My orders** (`/Order/MyOrders`) to show that the order was recorded.
   - The cart is not emptied afterwards. Don't submit it twice, or you'll create two orders.
8. **Separate accounts.** Log out and sign in as a different member. Their cart and **My orders** are separate.

## Optional: enable a full test payment

Put Stripe **test-mode** keys in user-secrets (never in `appsettings.json` or git):

```
dotnet user-secrets set "StripeKeys:SecretKey" "sk_test_..." --project LapShop.MVC
dotnet user-secrets set "StripeKeys:PublishableKey" "pk_test_..." --project LapShop.MVC
```

Then pay on Stripe's hosted page with Stripe's published test card `4242 4242 4242 4242`. No real money is involved in test mode.
