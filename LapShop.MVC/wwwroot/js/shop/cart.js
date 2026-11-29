(function () {
    "use strict";

    var cart = document.getElementById("cart");
    if (!cart) return;

    var token = document.querySelector('input[name="__RequestVerificationToken"]').value;
    var errorBox = document.getElementById("cart-error");
    var checkoutLink = document.getElementById("checkout-link");
    var money = new Intl.NumberFormat("en-US", { style: "currency", currency: "USD" });

    // The cart is stored in a cookie. Parallel requests would each start from the same old cookie
    // and the last response would overwrite the others, so requests are sent one at a time.
    var queue = Promise.resolve();
    var pending = 0;

    function setBusy(delta) {
        pending += delta;
        // Leaving the page before the response arrives would lose the updated cookie.
        checkoutLink.classList.toggle("is-disabled", pending > 0);
        checkoutLink.setAttribute("aria-disabled", String(pending > 0));
    }

    function post(url, data) {
        setBusy(1);
        var request = queue.then(function () {
            return fetch(url, {
                method: "POST",
                headers: { "RequestVerificationToken": token },
                body: new URLSearchParams(data)
            }).then(function (response) {
                if (!response.ok) throw new Error("HTTP " + response.status);
                return response.json();
            }).then(function (result) {
                if (!result.success) throw new Error(result.message || "Request failed");
                return result;
            });
        });
        queue = request.catch(function () { });
        return request.finally(function () { setBusy(-1); });
    }

    function showError() {
        errorBox.textContent = "We couldn't update your cart. Reload the page and try again.";
        errorBox.classList.remove("d-none");
    }

    function refreshTotals() {
        var total = 0;
        cart.querySelectorAll("[data-cart-line]").forEach(function (line) {
            var input = line.querySelector("[data-qty]");
            // Work in cents to avoid floating point rounding errors.
            var cents = Math.round(Number(line.dataset.price) * 100) * Number(input.dataset.saved);
            line.querySelector("[data-line-total]").textContent = money.format(cents / 100);
            total += cents;
        });
        document.getElementById("cart-total").textContent = money.format(total / 100);
    }

    cart.querySelectorAll("[data-cart-line]").forEach(function (line) {
        var input = line.querySelector("[data-qty]");
        input.dataset.saved = input.value;

        function save() {
            var quantity = Number(input.value);
            if (!Number.isInteger(quantity) || quantity < 1) {
                input.value = input.dataset.saved; // use "Remove" to delete a product
                return;
            }
            if (String(quantity) === input.dataset.saved) return;

            var previous = input.dataset.saved;
            input.dataset.saved = String(quantity);
            refreshTotals();

            post(cart.dataset.updateUrl, { itemId: line.dataset.id, quantity: quantity }).catch(function () {
                input.value = input.dataset.saved = previous;
                refreshTotals();
                showError();
            });
        }

        // "change" fires once the user finishes editing, not on every key press.
        input.addEventListener("change", save);

        line.querySelectorAll("[data-qty-step]").forEach(function (button) {
            button.addEventListener("click", function () {
                input.value = Math.max(1, Number(input.value) + Number(button.dataset.qtyStep));
                save();
            });
        });

        line.querySelector("[data-remove]").addEventListener("click", function (event) {
            event.currentTarget.disabled = true;
            var button = event.currentTarget;
            post(cart.dataset.deleteUrl, { itemId: line.dataset.id }).then(function (result) {
                window.location.assign(result.redirectUrl);
            }).catch(function () {
                button.disabled = false;
                showError();
            });
        });
    });
})();
