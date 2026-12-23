(function () {
    "use strict";

    // The theme toggle lives in ../theme.js (shared with the admin panel).

    // Show/hide password buttons.
    document.querySelectorAll("[data-toggle-password]").forEach(function (button) {
        button.addEventListener("click", function () {
            var input = document.getElementById(button.getAttribute("data-toggle-password"));
            if (!input) return;
            var show = input.type === "password";
            input.type = show ? "text" : "password";
            button.setAttribute("aria-pressed", String(show));
            button.querySelector("i").className = show ? "bi bi-eye-slash" : "bi bi-eye";
        });
    });

    // Product gallery thumbnails.
    var mainImage = document.getElementById("gallery-main");
    document.querySelectorAll("[data-gallery-image]").forEach(function (thumb) {
        thumb.addEventListener("click", function () {
            mainImage.src = thumb.getAttribute("data-gallery-image");
            document.querySelectorAll("[data-gallery-image]").forEach(function (other) {
                other.setAttribute("aria-current", String(other === thumb));
            });
        });
    });
})();
