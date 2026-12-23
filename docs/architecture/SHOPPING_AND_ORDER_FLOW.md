# LapShop: Shopping and Order Flow

[← Back to README](../../README.md)

Sources: `Controllers/OrderController.cs`, `Services/CartService.cs`, `Services/SalesInvoiceService.cs`, `Services/SalesInvoiceItemsService.cs`, `Areas/Admin/Controllers/OrderController.cs`, `Views/Order/*` and `wwwroot/js/shop/cart.js`.

Every action on the storefront `OrderController` requires sign-in, through `[Authorize]` on the controller.

## 1. Cart lifecycle

```mermaid
stateDiagram-v2
    [*] --> Empty: first visit (no cookie)
    Empty --> HasItems: AddToCart
    HasItems --> HasItems: AddToCart (same item, qty+1)<br/>UpdateQty (qty above 0)<br/>Delete (other lines remain)
    HasItems --> Empty: Delete last line / UpdateQty(0)
    HasItems --> OrderSaved: PlaceOrder saves invoice
    OrderSaved --> Empty: cart cookie overwritten with empty cart (response succeeds)
    OrderSaved --> HasItems: Stripe call throws, 500 response, cookie update lost
    HasItems --> Expired: 10 days without update
    Expired --> [*]
```

| Step | Endpoint | Implementation |
|---|---|---|
| Read cart | `GET /Order/Cart` | `CartService.Get(userId)` reads cookie `Cart_<userId>` and deserialises it with Newtonsoft.Json. If there is no cookie, it returns an empty cart. |
| Add | `GET /Order/AddToCart?itemId=N` | Loads the active product with `ItemService.GetAsync`. If the line exists, quantity goes up by 1; otherwise a new line is added with the product's name, main image and **current `SalesPrice`**. Writes the cookie (HttpOnly, Secure, 10 days) and redirects to Home. If the product doesn't exist, the exception is caught and silently ignored. |
| Change quantity | `POST /Order/UpdateQty` (antiforgery) | Called from `cart.js` with `fetch`. If `quantity <= 0`, the line is deleted. Otherwise the quantity is set and the line total recalculated. Returns JSON. There is no upper bound on quantity. |
| Remove | `POST /Order/Delete` (antiforgery) | Removes the line and returns JSON with a redirect URL back to the cart. |
| Cart badge | `CartSummaryViewComponent` | `GetCartCount(userId)`: the number of lines. |

**Isolation:** the cookie name includes the user id, so two accounts in the same browser keep separate carts. This was verified with member1 and member2. Carts are not shared across browsers or devices, because nothing is stored on the server.

## 2. Checkout

`GET /Order/Checkout` loads the cart and the current `ApplicationUser`. It prefills an `OrderVm` with:

- `CustomerName` (first and last name)
- `Phone`
- `City`
- `Address`

The user can edit these values and add `Notes`.

## 3. Order creation, then payment

```mermaid
sequenceDiagram
    actor M as Member
    participant OC as OrderController.PlaceOrder
    participant CS as CartService
    participant SIS as SalesInvoiceService
    participant SIIS as SalesInvoiceItemsService
    participant DB as SQL Server
    participant ST as Stripe API

    M->>OC: POST /Order/PlaceOrder (OrderVm)
    OC->>CS: Get(userId)
    alt cart empty
        OC-->>M: Checkout view with "Your cart is empty!"
    end
    OC->>CS: SaveOrderAsync(cart, model, userId)
    CS->>CS: build lines: Qty, InvoicePrice = cart price, Total
    CS->>SIS: SaveAsync(invoice, lines, isNew=true, userId)
    SIS->>DB: BEGIN TRANSACTION
    SIS->>DB: INSERT TbSalesInvoices (OrderStatus=Pending, PaymentStatus=Pending, Total)
    SIS->>SIIS: SaveAsync(lines, invoiceId)
    SIIS->>DB: INSERT TbSalesInvoiceItems
    SIS->>DB: COMMIT
    CS->>CS: ClearCart(userId) (queues empty-cart cookie)
    CS-->>OC: invoiceId (or -1 if any exception)
    OC->>CS: ClearCart(userId) again
    OC->>ST: SessionService.Create(mode=payment, USD line items,<br/>success=https://localhost:7128/Order/OrderSuccess?id=N,<br/>cancel=https://localhost:7128/Order/Cart)
    ST-->>OC: Session (Id, Url)
    OC->>SIS: UpdateSalesInvoiceSessionAsync(N, sessionId)
    OC-->>M: 303 Location: Stripe Checkout URL
```

Important points:

1. **The order is created before any payment.** After the commit, a `Pending / Pending` order exists regardless of what happens next. Order creation and successful payment are separate events.
2. **The invoice line prices come from the cart cookie** (`cartItem.Price`), not from `TbItems`. The Stripe line items use the same values.
3. `SaveOrderAsync` catches every exception and returns `-1`. `PlaceOrder` does not check for `-1`, so after a failed save it would still try to create a Stripe session for invoice `-1`.
4. `PlaceOrder` has no `[ValidateAntiForgeryToken]`. Other cart actions do.
5. The success and cancel URLs are hardcoded to `https://localhost:7128/`.

## 4. Returning from Stripe

```mermaid
sequenceDiagram
    actor M as Member
    participant ST as Stripe Checkout
    participant OC as OrderController.OrderSuccess
    participant SIS as SalesInvoiceService
    participant DB as SQL Server

    M->>ST: pays (or cancels)
    alt cancel
        ST-->>M: redirect /Order/Cart
    else success
        ST-->>M: redirect /Order/OrderSuccess?id=N
        M->>OC: GET /Order/OrderSuccess?id=N
        OC->>DB: load invoice N with lines and user
        OC->>ST: SessionService.Get(invoice.SessionId)
        alt PaymentStatus == "paid"
            OC->>SIS: UpdateSalesInvoiceStatusAsync(N, Approved, Approved)
            OC->>SIS: UpdateSalesInvoiceSessionAsync(N, paymentIntentId)
        end
        OC-->>M: OrderSuccess view
    end
```

- Payment confirmation depends on the user's browser reaching `OrderSuccess`. There is **no Stripe webhook**, so a payment completed on Stripe whose redirect never arrives leaves the order `Pending`.
- `OrderSuccess` loads the invoice by id only. It does not check that the invoice belongs to the current user.

## 5. Current Stripe limitation

`StripeKeys:SecretKey` is an empty string in `appsettings.json`, and no user-secrets are configured. As a result:

| Effect | Observed in verification |
|---|---|
| `SessionService.Create` throws `StripeException` ("API key is invalid, as it is an empty string") | Yes: HTTP 500 for members 1–5 |
| The order and its lines are already committed, as `Pending / Pending` | Yes: orders #1–#5, totals 3,797 / 5,397 / 5,897 / 4,897 / 6,997 |
| `SessionId` stays NULL | Yes |
| The cart is not emptied: the exception discards the response, including the empty-cart `Set-Cookie` | Yes |
| Submitting again creates another order | Expected from the code; not repeated during testing |
| No payment attempted, no money moved | Correct: no key was ever configured |

To enable test payments, add Stripe **test-mode** keys through user-secrets or the environment variables `StripeKeys__SecretKey` and `StripeKeys__PublishableKey`; see the [README](../../README.md#configure-stripe-test-keys-optional). This has not been tested.

## 6. Viewing orders

| Page | Who | Query |
|---|---|---|
| `GET /Order/MyOrders` | Signed-in user | `VwSalesInvoices WHERE UserId = currentUser ORDER BY InvoiceDate DESC` |
| `GET /Order/Details/{id}` | Owner or Admin | `TbSalesInvoices` with lines and items. Returns 404 if neither owner nor Admin. |
| `GET /Admin/Order/List` | Admin | All rows of `VwSalesInvoices` |
| `GET /Admin/Order/Details/{id}` | Admin | Full invoice |

## 7. Admin order handling (implemented, not tested)

```mermaid
stateDiagram-v2
    [*] --> Pending: PlaceOrder
    Pending --> Approved: OrderSuccess sees Stripe status paid
    Pending --> Proccessing: Admin StartProcessing
    Approved --> Proccessing: Admin StartProcessing
    Proccessing --> Shipped: Admin StartShipping (tracking no., delivery man)
    Pending --> Cancelled: Admin CancelOrder (unpaid)
    Approved --> Cancelled: Admin CancelOrder (Stripe refund, PaymentStatus=Refund)
    Proccessing --> Cancelled: Admin CancelOrder
    Shipped --> [*]
    Cancelled --> [*]
```

The diagram shows the transitions the code allows. The admin actions do not check the current status before changing it. `UpdatePickupDetails` maps the posted invoice onto the stored one with Mapster, so it can change the delivery details and payment status. `Rejected` is defined in `SharedData.Status`, but no action sets it.
