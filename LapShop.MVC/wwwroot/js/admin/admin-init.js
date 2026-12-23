// Runs in <head> before first paint: restores the collapsed desktop sidebar without a layout jump.
(function () {
    try {
        if (localStorage.getItem("lapshop-admin-sidebar") === "collapsed") {
            document.documentElement.classList.add("admin-sidebar-collapsed");
        }
    } catch (e) { /* storage can be blocked */ }
})();
