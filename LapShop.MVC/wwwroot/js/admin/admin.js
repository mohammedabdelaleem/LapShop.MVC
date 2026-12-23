// LapShop admin panel behaviour. Plain JavaScript on top of Bootstrap 5.3 (bundle loaded first).
// Every feature is opt-in through data attributes, so views stay free of inline scripts.
(function () {
    "use strict";

    var root = document.documentElement;

    /* ---------- Toasts ---------- */
    var TOAST_ICONS = { success: "bi-check-circle-fill", info: "bi-info-circle-fill", warning: "bi-exclamation-triangle-fill", error: "bi-x-circle-fill" };

    function toast(message, type) {
        type = TOAST_ICONS[type] ? type : "info";
        var container = document.getElementById("admin-toasts");
        if (!container || !window.bootstrap) return;

        var el = document.createElement("div");
        el.className = "toast is-" + type;
        el.setAttribute("role", type === "error" ? "alert" : "status");
        el.setAttribute("aria-live", type === "error" ? "assertive" : "polite");
        el.setAttribute("aria-atomic", "true");
        el.innerHTML =
            '<div class="d-flex"><div class="toast-body"><i class="bi ' + TOAST_ICONS[type] + '" aria-hidden="true"></i><span></span></div>' +
            '<button type="button" class="btn-close me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button></div>';
        el.querySelector(".toast-body span").textContent = message;
        container.appendChild(el);
        el.addEventListener("hidden.bs.toast", function () { el.remove(); });
        new bootstrap.Toast(el, { delay: 4500 }).show();
    }

    // Server-side messages (TempData) are rendered by _Toaster.cshtml as data attributes.
    document.querySelectorAll("[data-server-toast]").forEach(function (node) {
        toast(node.getAttribute("data-server-toast"), node.getAttribute("data-toast-type"));
    });

    /* ---------- Sidebar collapse (desktop) ---------- */
    var collapseBtn = document.querySelector("[data-sidebar-collapse]");
    function syncCollapseButton() {
        if (!collapseBtn) return;
        var collapsed = root.classList.contains("admin-sidebar-collapsed");
        collapseBtn.setAttribute("aria-pressed", String(collapsed));
        collapseBtn.setAttribute("aria-label", collapsed ? "Expand sidebar" : "Collapse sidebar");
        collapseBtn.setAttribute("title", collapsed ? "Expand sidebar" : "Collapse sidebar");
    }
    if (collapseBtn) {
        syncCollapseButton();
        collapseBtn.addEventListener("click", function () {
            var collapsed = root.classList.toggle("admin-sidebar-collapsed");
            try { localStorage.setItem("lapshop-admin-sidebar", collapsed ? "collapsed" : "expanded"); } catch (e) { /* ignore */ }
            syncCollapseButton();
        });
    }

    /* ---------- Confirmation modal ---------- */
    // Usage: data-confirm="Body text" [data-confirm-title] [data-confirm-button] [data-confirm-handler="name"]
    // on a link (navigates on confirm), a submit button (submits its form) or any button with a handler.
    var confirmHandlers = {};
    var modalEl = document.getElementById("confirm-modal");
    var modal = modalEl && window.bootstrap ? new bootstrap.Modal(modalEl) : null;
    var pending = null;

    function askConfirm(trigger) {
        if (!modal) return window.confirm(trigger.getAttribute("data-confirm"));
        pending = trigger;
        modalEl.querySelector("[data-confirm-title-slot]").textContent = trigger.getAttribute("data-confirm-title") || "Are you sure?";
        modalEl.querySelector("[data-confirm-body-slot]").textContent = trigger.getAttribute("data-confirm");
        modalEl.querySelector("[data-confirm-accept]").textContent = trigger.getAttribute("data-confirm-button") || "Delete";
        modal.show();
        return false;
    }

    function runConfirmed(trigger) {
        var handler = trigger.getAttribute("data-confirm-handler");
        if (handler && confirmHandlers[handler]) { confirmHandlers[handler](trigger); return; }
        if (trigger.tagName === "A") { window.location.href = trigger.href; return; }
        var form = trigger.form || trigger.closest("form");
        if (form) {
            if (form.requestSubmit) form.requestSubmit(trigger.type === "submit" ? trigger : undefined); else form.submit();
        }
    }

    document.addEventListener("click", function (event) {
        var trigger = event.target.closest("[data-confirm]");
        if (!trigger) return;
        event.preventDefault();
        if (askConfirm(trigger)) runConfirmed(trigger); // native confirm() fallback
    });

    if (modalEl) {
        modalEl.querySelector("[data-confirm-accept]").addEventListener("click", function () {
            var trigger = pending;
            pending = null;
            modal.hide();
            if (trigger) runConfirmed(trigger);
        });
    }

    // Product delete: the existing endpoint is an AJAX POST that returns JSON.
    confirmHandlers["delete-item"] = function (button) {
        var tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
        var body = new URLSearchParams();
        body.append("id", button.getAttribute("data-item-id"));
        if (tokenInput) body.append("__RequestVerificationToken", tokenInput.value);
        button.disabled = true;

        fetch(button.getAttribute("data-url"), {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8" },
            body: body.toString(),
            credentials: "same-origin"
        })
            .then(function (response) { if (!response.ok) throw new Error("HTTP " + response.status); return response.json(); })
            .then(function (result) {
                if (result.success) {
                    var row = button.closest("tr");
                    var table = row && row.closest("table");
                    if (row) row.remove();
                    if (table) refreshFilter(table);
                    toast(result.message || "Deleted.", "success");
                } else {
                    button.disabled = false;
                    toast(result.message || "The item could not be deleted.", "error");
                }
            })
            .catch(function (error) {
                button.disabled = false;
                toast("Something went wrong: " + error.message, "error");
            });
    };

    /* ---------- Client-side table filter ---------- */
    // <input data-table-filter="#table-id"> filters the rows currently on the page; it does not query the server.
    function refreshFilter(table) {
        var input = document.querySelector('[data-table-filter="#' + table.id + '"]');
        applyFilter(table, input ? input.value : "");
    }

    function applyFilter(table, term) {
        term = (term || "").trim().toLowerCase();
        var rows = table.tBodies[0] ? Array.prototype.slice.call(table.tBodies[0].rows) : [];
        var visible = 0;
        rows.forEach(function (row) {
            if (row.classList.contains("filter-empty")) return;
            var match = !term || row.textContent.toLowerCase().indexOf(term) !== -1;
            row.hidden = !match;
            if (match) visible++;
        });
        var empty = table.querySelector(".filter-empty");
        if (empty) empty.classList.toggle("is-visible", visible === 0);
        var counter = document.querySelector('[data-filter-count="#' + table.id + '"]');
        if (counter) {
            var noun = counter.getAttribute("data-noun") || "rows";
            counter.textContent = visible + " " + (visible === 1 ? noun.replace(/s$/, "") : noun);
        }
    }

    document.querySelectorAll("[data-table-filter]").forEach(function (input) {
        var table = document.querySelector(input.getAttribute("data-table-filter"));
        if (!table) return;
        input.addEventListener("input", function () { applyFilter(table, input.value); });
        applyFilter(table, input.value);
    });

    /* ---------- Auto-submitting filters ---------- */
    document.querySelectorAll("[data-auto-submit]").forEach(function (select) {
        select.addEventListener("change", function () { if (select.form) select.form.submit(); });
    });

    /* ---------- Image previews ---------- */
    // <input type="file" data-image-preview="#target"> shows the first selected image inside #target.
    // Add data-preview-multiple to show every selected image as a strip of thumbnails instead.
    function readImage(file, callback) {
        if (!file || !/^image\//.test(file.type)) return;
        var reader = new FileReader();
        reader.onload = function () { callback(reader.result); };
        reader.readAsDataURL(file);
    }

    document.querySelectorAll("input[type=file][data-image-preview]").forEach(function (input) {
        var target = document.querySelector(input.getAttribute("data-image-preview"));
        var nameSlot = input.getAttribute("data-file-name") ? document.querySelector(input.getAttribute("data-file-name")) : null;
        var multiple = input.hasAttribute("data-preview-multiple");
        if (!target) return;

        input.addEventListener("change", function () {
            var files = Array.prototype.slice.call(input.files || []);
            if (nameSlot) {
                nameSlot.textContent = files.length === 0 ? "" :
                    files.length === 1 ? files[0].name : files.length + " files selected";
            }
            if (multiple) {
                target.innerHTML = "";
                files.forEach(function (file) {
                    readImage(file, function (src) {
                        var figure = document.createElement("figure");
                        figure.innerHTML = '<div class="image-preview"><img alt=""></div><figcaption></figcaption>';
                        figure.querySelector("img").src = src;
                        figure.querySelector("figcaption").textContent = file.name;
                        target.appendChild(figure);
                    });
                });
                return;
            }
            readImage(files[0], function (src) {
                target.innerHTML = "";
                var img = document.createElement("img");
                img.src = src;
                img.alt = "Preview of the selected image";
                target.appendChild(img);
            });
        });

        // Drag-over highlight for the surrounding drop zone.
        var zone = input.closest(".upload-zone");
        if (zone) {
            ["dragenter", "dragover"].forEach(function (name) { input.addEventListener(name, function () { zone.classList.add("is-dragover"); }); });
            ["dragleave", "drop"].forEach(function (name) { input.addEventListener(name, function () { zone.classList.remove("is-dragover"); }); });
        }
    });

    /* ---------- Required-before-submit fields ---------- */
    // <button data-require-fields="#a,#b"> blocks the submit until those inputs have a value.
    document.addEventListener("click", function (event) {
        var button = event.target.closest("[data-require-fields]");
        if (!button) return;
        var missing = button.getAttribute("data-require-fields").split(",")
            .map(function (selector) { return document.querySelector(selector.trim()); })
            .filter(function (input) {
                var empty = input && !input.value.trim();
                if (input) input.classList.toggle("is-invalid", !!empty);
                return empty;
            });
        if (missing.length) {
            event.preventDefault();
            event.stopImmediatePropagation();
            missing[0].focus();
            toast("Fill in the highlighted fields first.", "warning");
        }
    }, true);

    window.LapShopAdmin = { toast: toast, confirmHandlers: confirmHandlers };
})();
