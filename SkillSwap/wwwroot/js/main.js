/* =========================================================
   SkillSwap - Main Script
   CNC111 Network and Web Programming - Phase 2
   ---------------------------------------------------------
   Small, page-independent features. Each function first
   checks that its elements exist, so this one file can be
   loaded on every page.
   1.  Mobile navigation menu
   2.  Tabs (Requests, Sessions, Admin)
   3.  AJAX helpers (JSON and XML)
   4.  Browse page: live search and filters   (JSON)
   5.  Skill name suggestions                 (XML)
   6.  Form validation
   7.  My Skills: add and remove              (JSON)
   8.  Requests: accept, decline, cancel      (JSON)
   9.  Messages: send and receive             (JSON)
   10. Admin: search, suspend, resolve        (JSON)
   ========================================================= */

document.addEventListener("DOMContentLoaded", function () {
    setupNavigation();
    setupTabs();
    setupBrowseFilters();
    setupSkillSuggestions();
    setupForms();
    setupMySkills();
    setupRequests();
    setupMessages();
    setupAdmin();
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


/* ---------- 3. AJAX helpers ---------- */

// Creates an element with safe text (textContent, so no HTML injection)
function createElement(tag, className, text) {
    var element = document.createElement(tag);
    if (className) element.className = className;
    if (text !== undefined) element.textContent = text;
    return element;
}

// Runs fetch() and turns an error status into an Error with a clear message
function request(url, options) {
    var settings = options || {};
    settings.headers = settings.headers || {};
    settings.headers["X-Requested-With"] = "fetch";

    return fetch(url, settings).catch(function (error) {
        if (error.name === "AbortError") throw error;
        throw new Error("The server cannot be reached. Please try again.");
    }).then(function (response) {
        if (response.ok) return response;

        // The login has ended: go to the login page and come back afterwards
        if (response.status === 401) {
            var here = window.location.pathname + window.location.search;
            window.location.href = "/Account/Login?returnUrl=" + encodeURIComponent(here);
        }
        return response.json().catch(function () {
            return {};
        }).then(function (data) {
            throw new Error(data.message || "Something went wrong. Reload the page and try again.");
        });
    });
}

function getJson(url, signal) {
    return request(url, { signal: signal }).then(function (response) { return response.json(); });
}

// Downloads XML and parses it into a document
function getXml(url) {
    return request(url).then(function (response) { return response.text(); }).then(function (text) {
        var xml = new DOMParser().parseFromString(text, "application/xml");
        if (xml.querySelector("parsererror")) throw new Error("The XML answer is not valid.");
        return xml;
    });
}

// Sends a POST with the anti-forgery token; the answer is JSON.
// body: FormData/URLSearchParams for a form, or a plain object sent as JSON
function postJson(url, body) {
    var token = document.querySelector("#ajax-token input").value;
    var options = { method: "POST", headers: { "RequestVerificationToken": token } };

    if (body instanceof FormData) {
        options.body = body;
    } else if (body) {
        options.headers["Content-Type"] = "application/json";
        options.body = JSON.stringify(body);
    }
    return request(url, options).then(function (response) { return response.json(); });
}


/* ---------- 4. Browse page: live search and filters ---------- */
function setupBrowseFilters() {
    var form = document.getElementById("filter-form");
    if (!form) return;

    var grid = document.getElementById("skill-grid");
    var countLabel = document.getElementById("result-count");
    var noResults = document.getElementById("no-results");
    var timer = null;
    var running = null;

    function showSkills(result) {
        grid.textContent = "";
        result.skills.forEach(function (skill) { grid.appendChild(createSkillCard(skill)); });
        countLabel.textContent = result.count + (result.count === 1 ? " skill found" : " skills found");
        noResults.classList.toggle("show", result.count === 0);
    }

    function loadSkills() {
        var query = new URLSearchParams(new FormData(form)).toString();

        // Stop the older request, so a slow answer cannot replace a newer one
        if (running) running.abort();
        running = new AbortController();

        getJson(form.dataset.searchUrl + "?" + query, running.signal).then(function (result) {
            showSkills(result);
            // Keep the filters in the address, for the Back button and for sharing
            history.replaceState(null, "", form.getAttribute("action") + "?" + query);
        }).catch(function (error) {
            if (error.name !== "AbortError") countLabel.textContent = error.message;
        });
    }

    // Wait until the user stops typing for a moment
    function loadSoon() {
        clearTimeout(timer);
        timer = setTimeout(loadSkills, 200);
    }

    form.addEventListener("input", loadSoon);
    form.addEventListener("submit", function (event) {
        event.preventDefault();
        loadSkills();
    });

    // Not a reset button: a reset would bring back the filters the page opened with
    document.getElementById("clear-filters").addEventListener("click", function () {
        form.querySelectorAll("input").forEach(function (input) { input.value = ""; });
        form.querySelectorAll("select").forEach(function (select) { select.selectedIndex = 0; });
        loadSkills();
    });
}

// Builds the same card as Views/Shared/_SkillCard.cshtml
function createSkillCard(skill) {
    var card = createElement("article", "card skill-card");

    var head = createElement("div", "skill-card-top");
    var avatar = createElement("span", "avatar", skill.initials);
    avatar.dataset.color = skill.color;
    var names = createElement("div");
    names.appendChild(createElement("h3", "", skill.name));
    names.appendChild(createElement("small", "", skill.teacher + " \u00B7 " + skill.city));
    head.appendChild(avatar);
    head.appendChild(names);

    var meta = createElement("div", "skill-meta");
    meta.appendChild(createElement("span", "badge", skill.level));
    meta.appendChild(createElement("span", "badge badge-muted", skill.mode));

    var wants = createElement("p", "wants", "Wants to learn: ");
    wants.appendChild(createElement("strong", "", skill.wants));

    var bottom = createElement("div", "skill-card-bottom");
    var rating = createElement("span");
    var stars = createElement("span", "stars", skill.stars);
    stars.setAttribute("role", "img");
    stars.setAttribute("aria-label", skill.ratingText + " out of 5");
    rating.appendChild(stars);
    rating.appendChild(document.createTextNode(" " + skill.ratingText + " (" + skill.reviewCount + ")"));
    var link = createElement("a", "btn btn-primary btn-small", "View");
    link.href = skill.url;
    bottom.appendChild(rating);
    bottom.appendChild(link);

    card.appendChild(head);
    card.appendChild(createElement("p", "", skill.summary));
    card.appendChild(meta);
    card.appendChild(wants);
    card.appendChild(bottom);
    return card;
}


/* ---------- 5. Skill name suggestions (XML) ---------- */

// Reads the skill catalogue as XML and fills the <datalist> of the page.
// On My Skills it also picks the category of a skill that already exists.
function setupSkillSuggestions() {
    var list = document.getElementById("skill-names");
    if (!list) return;

    getXml(list.dataset.catalogUrl).then(function (xml) {
        var categories = {};
        xml.querySelectorAll("skill").forEach(function (node) {
            var name = node.querySelector("name").textContent;
            var teachers = node.querySelector("teachers").textContent;
            categories[name.toLowerCase()] = node.getAttribute("category");

            var option = createElement("option", "", node.getAttribute("category") +
                ", " + teachers + (teachers === "1" ? " teacher" : " teachers"));
            option.value = name;
            list.appendChild(option);
        });

        var addForm = document.getElementById("add-skill-form");
        if (!addForm) return;
        addForm.elements.Name.addEventListener("input", function () {
            var category = categories[addForm.elements.Name.value.trim().toLowerCase()];
            if (category) addForm.elements.Category.value = category;
        });
    }).catch(function () {
        // The suggestions are only a help, the form also works without them
    });
}


/* ---------- 6. Form validation ---------- */

// The server repeats every check with data annotations in ViewModels/
var emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
var fullNamePattern = /^\p{L}[\p{L} .'\-]*$/u;
var skillNamePattern = /^[\p{L}\p{N}][\p{L}\p{N} .+#&'\/\-]*$/u;

// Shows a message box at the top of a form (or any box that contains one)
function showMessage(container, text, type) {
    var box = container.querySelector(".form-message");
    if (!box) return;
    box.textContent = text;
    box.className = "form-message " + type;
}

// Runs the check when a form is sent. The check returns an error text or "".
function validateOnSubmit(formId, check) {
    var form = document.getElementById(formId);
    if (!form) return;

    form.addEventListener("submit", function (event) {
        var error = check(form.elements);
        if (error) {
            event.preventDefault();
            showMessage(form, error, "error");
            form.querySelector(".form-message").scrollIntoView({ block: "center" });
        } else {
            // Correct: the browser sends the form, and a second click does nothing
            form.querySelector("button[type='submit']").disabled = true;
        }
    });

    // Make the button usable again when the user comes back with the Back button
    window.addEventListener("pageshow", function () {
        form.querySelector("button[type='submit']").disabled = false;
    });
}

function checkLogin(fields) {
    if (!emailPattern.test(fields.Email.value.trim())) return "Please enter a valid email address.";
    if (fields.Password.value.length < 8) return "Password must be at least 8 characters.";
    return "";
}

function checkRegister(fields) {
    var name = fields.FullName.value.trim();
    if (name.length < 3) return "Please enter your full name.";
    if (!fullNamePattern.test(name)) return "Your name can only contain letters, spaces and . ' -";
    if (!emailPattern.test(fields.Email.value.trim())) return "Please enter a valid email address.";
    if (fields.Password.value.length < 8) return "Password must be at least 8 characters.";
    if (fields.Password.value !== fields.Confirm.value) return "The two passwords do not match.";
    if (!fields.City.value) return "Please choose your city.";
    if (!document.getElementById("Terms").checked) return "Please accept the community guidelines.";
    return "";
}

function checkSwap(fields) {
    if (!fields.SkillOfferedId.value) return "Choose a skill you will teach in return.";
    if (!fields.Date.value || !fields.Time.value) return "Pick a proposed date and time.";
    if (new Date(fields.Date.value + "T" + fields.Time.value) <= new Date()) {
        return "Pick a date and time in the future.";
    }
    return "";
}

function checkRating(fields) {
    return fields.Stars.value ? "" : "Please choose a star rating.";
}

function checkProfile(fields) {
    var name = fields["EditForm.FullName"].value.trim();
    if (name.length < 3) return "Please enter your full name.";
    if (!fullNamePattern.test(name)) return "Your name can only contain letters, spaces and . ' -";
    return "";
}

function checkReport(fields) {
    if (!fields["ReportForm.Reason"].value) return "Choose a reason for the report.";
    if (fields["ReportForm.Details"].value.trim().length < 10) {
        return "Please describe what happened in at least 10 characters.";
    }
    return "";
}

function setupForms() {
    validateOnSubmit("login-form", checkLogin);
    validateOnSubmit("register-form", checkRegister);
    validateOnSubmit("swap-form", checkSwap);
    validateOnSubmit("rating-form", checkRating);
    validateOnSubmit("profile-form", checkProfile);
    validateOnSubmit("report-form", checkReport);
}


/* ---------- 7. My Skills: add and remove ---------- */
function setupMySkills() {
    var form = document.getElementById("add-skill-form");
    if (!form) return;

    var lists = document.getElementById("my-skills");
    var fields = form.elements;

    // The teaching details are not needed for a skill to learn
    function showOfferFields() {
        document.getElementById("offer-fields").hidden = fields.Type.value !== "Offer";
    }
    fields.Type.addEventListener("change", showOfferFields);
    showOfferFields();

    // Remove buttons (also works for skills added later)
    lists.addEventListener("click", function (event) {
        if (!event.target.classList.contains("remove-skill")) return;
        var button = event.target;
        var item = button.closest("li");
        button.disabled = true;

        postJson(lists.dataset.removeUrl + "/" + item.dataset.id).then(function (result) {
            item.remove();
            showMessage(form, result.message, "success");
        }).catch(function (error) {
            button.disabled = false;
            showMessage(form, error.message, "error");
        });
    });

    form.addEventListener("submit", function (event) {
        event.preventDefault();
        var name = fields.Name.value.trim();
        if (name === "") {
            showMessage(form, "Please type the name of the skill.", "error");
            return;
        }
        if (!skillNamePattern.test(name)) {
            showMessage(form, "Use only letters, numbers, spaces and . + # & ' / - in the skill name.", "error");
            return;
        }

        postJson(form.getAttribute("action"), new FormData(form)).then(function (skill) {
            var list = document.getElementById(skill.type === "Offer" ? "offer-list" : "want-list");
            list.appendChild(createSkillItem(skill));
            showMessage(form, skill.message, "success");
            form.reset();
            showOfferFields();
        }).catch(function (error) {
            showMessage(form, error.message, "error");
        });
    });
}

function createSkillItem(skill) {
    var item = createElement("li");
    item.dataset.id = skill.id;

    var label = createElement("span", "", skill.name + " ");
    label.appendChild(createElement("span", "badge", skill.level));
    var remove = createElement("button", "remove-skill", "Remove");
    remove.type = "button";

    item.appendChild(label);
    item.appendChild(remove);
    return item;
}


/* ---------- 8. Requests: accept, decline, cancel ---------- */
function setupRequests() {
    var box = document.getElementById("requests");
    if (!box) return;

    var badges = { Accepted: "badge-success", Declined: "badge-danger", Cancelled: "badge-muted" };

    box.querySelectorAll("[data-action-url]").forEach(function (button) {
        button.addEventListener("click", function () {
            var item = button.closest(".list-item");
            var status = item.querySelector(".status");
            var actions = item.querySelector(".list-actions");
            setDisabled(actions, true);

            postJson(button.dataset.actionUrl).then(function (result) {
                status.textContent = result.status;
                status.className = "badge status " + badges[result.status];
                // The request is answered, so its buttons disappear
                actions.remove();
                lowerPendingCount(item.closest(".tab-panel").id);
                showMessage(box, result.message, "success");
            }).catch(function (error) {
                setDisabled(actions, false);
                showMessage(box, error.message, "error");
            });
        });
    });

    function lowerPendingCount(panelId) {
        var count = box.querySelector("[data-target='" + panelId + "'] .pending-count");
        count.textContent = Number(count.textContent) - 1;
    }
}

function setDisabled(container, isDisabled) {
    container.querySelectorAll("button").forEach(function (button) { button.disabled = isDisabled; });
}


/* ---------- 9. Messages: send and receive ---------- */
function setupMessages() {
    var form = document.getElementById("chat-form");
    if (!form) return;

    var chatBody = document.getElementById("chat-body");
    var chat = form.closest(".chat");
    var preview = document.querySelector(".conversation.active p");
    var partnerId = Number(form.dataset.partnerId);
    var lastId = Number(form.dataset.lastId);
    var isLoading = false;
    scrollDown();

    function scrollDown() {
        chatBody.scrollTop = chatBody.scrollHeight;
    }

    function addMessage(text, time, isMine) {
        var bubble = createElement("div", isMine ? "message sent" : "message", text);
        bubble.appendChild(createElement("time", "", time));
        chatBody.appendChild(bubble);
        if (preview) preview.textContent = text;
        scrollDown();
        return bubble;
    }

    // Send: the message appears at once, then the server confirms it
    form.addEventListener("submit", function (event) {
        event.preventDefault();
        var input = form.elements.message;
        var text = input.value.trim();
        if (text === "") return;

        var bubble = addMessage(text, "Sending...", true);
        input.value = "";
        input.focus();

        postJson(form.getAttribute("action"), { partnerId: partnerId, body: text }).then(function (message) {
            bubble.querySelector("time").textContent = message.time;
            showMessage(chat, "", "");
        }).catch(function (error) {
            // Not saved: take the message back, so the user can try again
            bubble.remove();
            if (input.value === "") input.value = text;
            showMessage(chat, error.message, "error");
        });
    });

    // Receive: ask every 3 seconds for messages newer than the last one
    function loadNewMessages() {
        if (isLoading || document.hidden) return;
        isLoading = true;

        getJson(form.dataset.newUrl + "?partnerId=" + partnerId + "&afterId=" + lastId).then(function (messages) {
            messages.forEach(function (message) {
                addMessage(message.body, message.time, false);
                lastId = message.id;
            });
        }).catch(function () {
            // Try again at the next round
        }).then(function () {
            isLoading = false;
        });
    }
    setInterval(loadNewMessages, 3000);
}


/* ---------- 10. Admin panel ---------- */
function setupAdmin() {
    var panel = document.getElementById("admin-panel");
    if (!panel) return;

    var search = document.getElementById("user-search");
    var table = document.getElementById("users-table");
    var timer = null;
    var running = null;

    // Search the users in the database while typing
    search.addEventListener("input", function () {
        clearTimeout(timer);
        timer = setTimeout(function () {
            if (running) running.abort();
            running = new AbortController();

            var url = search.dataset.searchUrl + "?q=" + encodeURIComponent(search.value.trim());
            getJson(url, running.signal).then(function (users) {
                var body = table.querySelector("tbody");
                body.textContent = "";
                users.forEach(function (user) { body.appendChild(createUserRow(user)); });
            }).catch(function (error) {
                if (error.name !== "AbortError") showMessage(panel, error.message, "error");
            });
        }, 200);
    });

    // Suspend / restore a user (also works for rows built by the search)
    table.addEventListener("click", function (event) {
        if (!event.target.classList.contains("toggle-user")) return;
        var button = event.target;
        var row = button.closest("tr");
        button.disabled = true;

        postJson(table.dataset.toggleUrl + "/" + row.dataset.id).then(function (user) {
            showUserStatus(row, user.status);
        }).catch(function (error) {
            showMessage(panel, error.message, "error");
        }).then(function () {
            button.disabled = false;
        });
    });

    // Resolve a report
    panel.querySelectorAll(".resolve-report").forEach(function (button) {
        button.addEventListener("click", function () {
            button.disabled = true;
            postJson(button.dataset.actionUrl).then(function (result) {
                var report = button.closest(".report-item");
                var status = report.querySelector(".status");
                report.classList.add("resolved");
                status.textContent = result.status;
                status.className = "badge status badge-success";
                document.getElementById("open-reports").textContent = result.openReports;
                button.remove();
            }).catch(function (error) {
                button.disabled = false;
                showMessage(panel, error.message, "error");
            });
        });
    });
}

function showUserStatus(row, status) {
    var isActive = status === "Active";
    var badge = row.querySelector(".status");
    badge.textContent = status;
    badge.className = "badge status " + (isActive ? "badge-success" : "badge-danger");
    row.querySelector(".toggle-user").textContent = isActive ? "Suspend" : "Restore";
}

function createUserRow(user) {
    var row = createElement("tr");
    row.dataset.id = user.id;
    [user.name, user.email, user.joined, user.sessions].forEach(function (text) {
        row.appendChild(createElement("td", "", text));
    });

    var statusCell = createElement("td");
    statusCell.appendChild(createElement("span", "badge status"));
    var actionCell = createElement("td");
    var button = createElement("button", "btn btn-outline btn-small toggle-user");
    button.type = "button";
    actionCell.appendChild(button);

    row.appendChild(statusCell);
    row.appendChild(actionCell);
    showUserStatus(row, user.status);
    return row;
}
