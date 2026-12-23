/* =========================================================
   SkillSwap - Main Script
   CNC111 Network and Web Programming - Phase 1
   ---------------------------------------------------------
   Small, page-independent features. Each function first
   checks that its elements exist, so this one file can be
   loaded on every page.
   1. Mobile navigation menu
   2. Tabs (Requests, Sessions, Admin)
   3. Browse page search and filters
   4. Form validation (login, register, request swap, rating)
   5. My Skills: add and remove skills
   6. Requests: accept and decline
   7. Messages: send a message
   8. Admin: search users, suspend users, resolve reports
   9. Footer year
   ========================================================= */

document.addEventListener("DOMContentLoaded", function () {
    setupNavigation();
    setupTabs();
    setupBrowseFilters();
    setupForms();
    setupMySkills();
    setupRequests();
    setupMessages();
    setupAdmin();
    setFooterYear();
});


/* ---------- 1. Mobile navigation menu ---------- */
function setupNavigation() {
    var toggle = document.querySelector(".nav-toggle");
    var nav = document.getElementById("site-nav");
    if (!toggle || !nav) return;

    toggle.addEventListener("click", function () {
        var isOpen = nav.classList.toggle("open");
        // Tell screen readers whether the menu is open
        toggle.setAttribute("aria-expanded", isOpen ? "true" : "false");
    });
}


/* ---------- 2. Tabs ---------- */
function setupTabs() {
    var tabGroups = document.querySelectorAll("[data-tabs]");

    tabGroups.forEach(function (group) {
        var buttons = group.querySelectorAll(".tab-button");
        var panels = group.querySelectorAll(".tab-panel");

        buttons.forEach(function (button) {
            button.addEventListener("click", function () {
                // Remove "active" from every button and panel in this group
                buttons.forEach(function (b) {
                    b.classList.remove("active");
                    b.setAttribute("aria-selected", "false");
                });
                panels.forEach(function (p) { p.classList.remove("active"); });

                // Activate the clicked button and its panel
                button.classList.add("active");
                button.setAttribute("aria-selected", "true");
                var panel = document.getElementById(button.dataset.target);
                if (panel) panel.classList.add("active");
            });
        });
    });
}


/* ---------- 3. Browse page search and filters ---------- */
function setupBrowseFilters() {
    var form = document.getElementById("filter-form");
    if (!form) return;

    var cards = document.querySelectorAll(".skill-card");
    var countLabel = document.getElementById("result-count");
    var noResults = document.getElementById("no-results");
    var searchInput = document.getElementById("search");

    // A search typed on the home page arrives as ?q=... in the address
    var params = new URLSearchParams(window.location.search);
    if (params.get("q")) searchInput.value = params.get("q");
    if (params.get("category")) {
        document.getElementById("category").value = params.get("category");
    }

    function applyFilters() {
        var text = searchInput.value.trim().toLowerCase();
        var category = document.getElementById("category").value;
        var level = document.getElementById("level").value;
        var mode = document.getElementById("mode").value;
        var minRating = parseFloat(document.getElementById("rating").value) || 0;
        var visible = 0;

        cards.forEach(function (card) {
            var matchesText = card.textContent.toLowerCase().indexOf(text) !== -1;
            var matchesCategory = !category || card.dataset.category === category;
            var matchesLevel = !level || card.dataset.level === level;
            var matchesMode = !mode || card.dataset.mode === mode || card.dataset.mode === "both";
            var matchesRating = parseFloat(card.dataset.rating) >= minRating;

            var show = matchesText && matchesCategory && matchesLevel && matchesMode && matchesRating;
            card.classList.toggle("hidden", !show);
            if (show) visible++;
        });

        countLabel.textContent = visible + (visible === 1 ? " skill found" : " skills found");
        noResults.classList.toggle("show", visible === 0);
    }

    // Filter while typing and whenever a drop-down changes
    form.addEventListener("input", applyFilters);
    form.addEventListener("change", applyFilters);
    form.addEventListener("submit", function (event) {
        event.preventDefault();
        applyFilters();
    });
    form.addEventListener("reset", function () {
        // Wait for the browser to clear the fields, then filter again
        setTimeout(applyFilters, 0);
    });

    applyFilters();
}


/* ---------- 4. Form validation ---------- */

// Shows a message box at the top of a form
function showMessage(form, text, type) {
    var box = form.querySelector(".form-message");
    if (!box) return;
    box.textContent = text;
    box.className = "form-message " + type;
}

function isValidEmail(email) {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
}

function setupForms() {
    // Login form
    var login = document.getElementById("login-form");
    if (login) {
        login.addEventListener("submit", function (event) {
            event.preventDefault();
            var email = login.email.value.trim();
            var password = login.password.value;

            if (!isValidEmail(email)) {
                showMessage(login, "Please enter a valid email address.", "error");
            } else if (password.length < 8) {
                showMessage(login, "Password must be at least 8 characters.", "error");
            } else {
                showMessage(login, "Welcome back! Taking you to your dashboard...", "success");
                setTimeout(function () { window.location.href = "dashboard.html"; }, 1200);
            }
        });
    }

    // Register form
    var register = document.getElementById("register-form");
    if (register) {
        register.addEventListener("submit", function (event) {
            event.preventDefault();
            var name = register.fullname.value.trim();
            var email = register.email.value.trim();
            var password = register.password.value;
            var confirm = register.confirm.value;

            if (name.length < 3) {
                showMessage(register, "Please enter your full name.", "error");
            } else if (!isValidEmail(email)) {
                showMessage(register, "Please enter a valid email address.", "error");
            } else if (password.length < 8) {
                showMessage(register, "Password must be at least 8 characters.", "error");
            } else if (password !== confirm) {
                showMessage(register, "The two passwords do not match.", "error");
            } else if (!register.terms.checked) {
                showMessage(register, "Please accept the community guidelines.", "error");
            } else {
                showMessage(register, "Account created! Check your email to verify it.", "success");
                register.reset();
            }
        });
    }

    // Request swap form
    var swap = document.getElementById("swap-form");
    if (swap) {
        swap.addEventListener("submit", function (event) {
            event.preventDefault();
            if (!swap.offer.value) {
                showMessage(swap, "Choose a skill you will teach in return.", "error");
            } else if (!swap.date.value || !swap.time.value) {
                showMessage(swap, "Pick a proposed date and time.", "error");
            } else {
                showMessage(swap, "Request sent! You can follow it in Dashboard > Requests.", "success");
                swap.querySelector("button[type='submit']").disabled = true;
            }
        });
    }

    // Rating form on the sessions page
    var rating = document.getElementById("rating-form");
    if (rating) {
        rating.addEventListener("submit", function (event) {
            event.preventDefault();
            var chosen = rating.querySelector("input[name='stars']:checked");
            if (!chosen) {
                showMessage(rating, "Please choose a star rating.", "error");
            } else {
                showMessage(rating, "Thank you! You gave " + chosen.value + " stars.", "success");
            }
        });
    }
}


/* ---------- 5. My Skills: add and remove ---------- */
function setupMySkills() {
    var form = document.getElementById("add-skill-form");
    if (!form) return;

    // Remove buttons (also works for skills added later)
    document.addEventListener("click", function (event) {
        if (event.target.classList.contains("remove-skill")) {
            event.target.closest("li").remove();
        }
    });

    form.addEventListener("submit", function (event) {
        event.preventDefault();
        var name = form.skillname.value.trim();
        var type = form.skilltype.value;
        var level = form.skilllevel.value;

        if (name === "") {
            showMessage(form, "Please type the name of the skill.", "error");
            return;
        }

        // Build the new list item with safe text (no HTML injection)
        var item = document.createElement("li");
        var label = document.createElement("span");
        label.textContent = name + " ";
        var badge = document.createElement("span");
        badge.className = "badge";
        badge.textContent = level;
        label.appendChild(badge);

        var remove = document.createElement("button");
        remove.className = "remove-skill";
        remove.type = "button";
        remove.textContent = "Remove";

        item.appendChild(label);
        item.appendChild(remove);
        document.getElementById(type === "offer" ? "offer-list" : "want-list").appendChild(item);

        showMessage(form, "\"" + name + "\" was added.", "success");
        form.reset();
    });
}


/* ---------- 6. Requests: accept and decline ---------- */
function setupRequests() {
    var buttons = document.querySelectorAll("[data-action]");

    buttons.forEach(function (button) {
        button.addEventListener("click", function () {
            var item = button.closest(".list-item");
            var status = item.querySelector(".status");
            var actions = item.querySelector(".list-actions");
            var action = button.dataset.action;

            if (action === "accept") {
                status.textContent = "Accepted";
                status.className = "badge badge-success status";
            } else if (action === "decline") {
                status.textContent = "Declined";
                status.className = "badge badge-danger status";
            } else if (action === "cancel") {
                status.textContent = "Cancelled";
                status.className = "badge badge-muted status";
            }
            // The request is answered, so its buttons disappear
            actions.remove();
        });
    });
}


/* ---------- 7. Messages: send a message ---------- */
function setupMessages() {
    var form = document.getElementById("chat-form");
    if (!form) return;

    var chatBody = document.getElementById("chat-body");
    chatBody.scrollTop = chatBody.scrollHeight;

    form.addEventListener("submit", function (event) {
        event.preventDefault();
        var input = form.message;
        var text = input.value.trim();
        if (text === "") return;

        var bubble = document.createElement("div");
        bubble.className = "message sent";
        bubble.textContent = text;

        var time = document.createElement("time");
        var now = new Date();
        time.textContent = now.getHours() + ":" + String(now.getMinutes()).padStart(2, "0");
        bubble.appendChild(time);

        chatBody.appendChild(bubble);
        chatBody.scrollTop = chatBody.scrollHeight;
        input.value = "";
        input.focus();
    });
}


/* ---------- 8. Admin panel ---------- */
function setupAdmin() {
    // Search the users table
    var search = document.getElementById("user-search");
    if (search) {
        search.addEventListener("input", function () {
            var text = search.value.trim().toLowerCase();
            document.querySelectorAll("#users-table tbody tr").forEach(function (row) {
                row.style.display = row.textContent.toLowerCase().indexOf(text) !== -1 ? "" : "none";
            });
        });
    }

    // Suspend / restore a user
    document.querySelectorAll(".toggle-user").forEach(function (button) {
        button.addEventListener("click", function () {
            var row = button.closest("tr");
            var status = row.querySelector(".status");
            var isActive = status.textContent === "Active";

            status.textContent = isActive ? "Suspended" : "Active";
            status.className = "badge status " + (isActive ? "badge-danger" : "badge-success");
            button.textContent = isActive ? "Restore" : "Suspend";
        });
    });

    // Resolve a report
    document.querySelectorAll(".resolve-report").forEach(function (button) {
        button.addEventListener("click", function () {
            var report = button.closest(".report-item");
            report.classList.add("resolved");
            report.querySelector(".status").textContent = "Resolved";
            report.querySelector(".status").className = "badge badge-success status";
            button.remove();
        });
    });
}


/* ---------- 9. Footer year ---------- */
function setFooterYear() {
    var year = document.getElementById("year");
    if (year) year.textContent = new Date().getFullYear();
}
