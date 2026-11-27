// Chat thread page: sends new messages to the chat API and appends them to the thread.
// The listing id and current user id come from data attributes on #message-list.

/**
 * @typedef {Object} ChatMessageDto
 * @property {number} id
 * @property {number} listingId
 * @property {string} senderId
 * @property {string | null} senderName
 * @property {string} message
 * @property {string} sentAt
 */

(function () {
    "use strict";

    /** @type {HTMLElement | null} */
    var list = document.getElementById("message-list");
    /** @type {HTMLFormElement | null} */
    var form = document.getElementById("send-message-form");
    if (!list || !form) return;

    var listingId = list.getAttribute("data-listing-id") || "";
    var currentUserId = list.getAttribute("data-current-user-id") || "";

    /**
     * Appends one message bubble to the thread.
     * @param {ChatMessageDto} m
     */
    function appendMessage(m) {
        var empty = document.getElementById("empty-thread");
        if (empty) empty.remove();

        var own = m.senderId === currentUserId;
        var row = document.createElement("div");
        row.className = "d-flex mb-2 " + (own ? "justify-content-end" : "justify-content-start");

        var card = document.createElement("div");
        card.className = "card";
        card.style.maxWidth = "70%";

        var body = document.createElement("div");
        body.className = "card-body py-2";

        var who = document.createElement("div");
        who.className = "fw-bold";
        who.textContent = own ? "You" : (m.senderName || "Unknown");

        var text = document.createElement("div");
        text.textContent = m.message;

        var time = document.createElement("small");
        time.className = "text-muted";
        time.textContent = new Date(m.sentAt).toLocaleString();

        body.appendChild(who);
        body.appendChild(text);
        body.appendChild(time);
        card.appendChild(body);
        row.appendChild(card);
        list.appendChild(row);
        list.scrollTop = list.scrollHeight;
    }

    form.addEventListener("submit", function (e) {
        e.preventDefault();
        /** @type {HTMLInputElement | null} */
        var input = document.getElementById("message-input");
        if (!input) return;
        var text = input.value.trim();
        if (!text) return;

        fetch("/api/chat/" + listingId, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ message: text })
        }).then(function (response) {
            if (!response.ok) throw new Error("send failed");
            /** @type {Promise<ChatMessageDto>} */
            return response.json();
        }).then(function (sent) {
            appendMessage(sent);
            input.value = "";
        }).catch(function () {
            alert("Could not send the message.");
        });
    });
})();
