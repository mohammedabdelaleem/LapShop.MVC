// Runs in <head> before first paint. Saved choice wins; otherwise follow the operating system.
(function () {
    var saved = null;
    try { saved = localStorage.getItem("lapshop-theme"); } catch (e) { /* storage can be blocked */ }

    var prefersDark = window.matchMedia("(prefers-color-scheme: dark)").matches;
    var theme = saved === "dark" || saved === "light" ? saved : (prefersDark ? "dark" : "light");

    document.documentElement.setAttribute("data-bs-theme", theme);
})();
