(function () {
    "use strict";

    var root = document.documentElement;
    var toggle = document.getElementById("theme-toggle");
    var systemDark = window.matchMedia("(prefers-color-scheme: dark)");

    function readSavedTheme() {
        try { return localStorage.getItem("lapshop-theme"); } catch (e) { return null; }
    }

    function applyTheme(theme) {
        root.setAttribute("data-bs-theme", theme);
        if (toggle) {
            var label = theme === "dark" ? "Switch to light mode" : "Switch to dark mode";
            toggle.setAttribute("aria-label", label);
            toggle.setAttribute("title", label);
        }
    }

    applyTheme(root.getAttribute("data-bs-theme"));

    if (toggle) {
        toggle.addEventListener("click", function () {
            var next = root.getAttribute("data-bs-theme") === "dark" ? "light" : "dark";
            try { localStorage.setItem("lapshop-theme", next); } catch (e) { /* still works for this page */ }
            applyTheme(next);
        });
    }

    // Follow operating system changes only while the user has not chosen a theme.
    systemDark.addEventListener("change", function (event) {
        if (!readSavedTheme()) applyTheme(event.matches ? "dark" : "light");
    });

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
