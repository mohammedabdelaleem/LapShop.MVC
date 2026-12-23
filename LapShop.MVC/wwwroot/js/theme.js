// LapShop theme toggle, shared by the storefront and the admin panel.
// theme-init.js (in <head>) applies the saved or system theme before first paint;
// this file wires up every [data-theme-toggle] button and keeps their labels in sync.
(function () {
    "use strict";

    var STORAGE_KEY = "lapshop-theme";
    var root = document.documentElement;
    var systemDark = window.matchMedia("(prefers-color-scheme: dark)");
    var toggles = document.querySelectorAll("[data-theme-toggle]");

    function readSavedTheme() {
        try { return localStorage.getItem(STORAGE_KEY); } catch (e) { return null; }
    }

    function applyTheme(theme) {
        root.setAttribute("data-bs-theme", theme);
        var label = theme === "dark" ? "Switch to light mode" : "Switch to dark mode";
        toggles.forEach(function (toggle) {
            toggle.setAttribute("aria-label", label);
            toggle.setAttribute("title", label);
        });
        document.dispatchEvent(new CustomEvent("lapshop:themechange", { detail: { theme: theme } }));
    }

    applyTheme(root.getAttribute("data-bs-theme") || "light");

    toggles.forEach(function (toggle) {
        toggle.addEventListener("click", function () {
            var next = root.getAttribute("data-bs-theme") === "dark" ? "light" : "dark";
            try { localStorage.setItem(STORAGE_KEY, next); } catch (e) { /* still works for this page */ }
            applyTheme(next);
        });
    });

    // Follow operating-system changes only while the user has not chosen a theme.
    systemDark.addEventListener("change", function (event) {
        if (!readSavedTheme()) applyTheme(event.matches ? "dark" : "light");
    });

    // Another tab changed the theme: follow it.
    window.addEventListener("storage", function (event) {
        if (event.key === STORAGE_KEY && (event.newValue === "dark" || event.newValue === "light")) applyTheme(event.newValue);
    });
})();
