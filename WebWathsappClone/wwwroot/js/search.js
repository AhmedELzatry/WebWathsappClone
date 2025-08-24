// Handle search (only when pressing Enter)
$("#searchBox").on("keyup", async function (e) {
    if (e.key !== "Enter") return; // Only act when Enter is pressed

    let query = $(this).val().trim();
    if (query.length < 2) return; // wait until user types 2+ chars

    try {
        const response = await fetch(`/Search/Index?searchString=${encodeURIComponent(query)}`);
        if (!response.ok) throw new Error("Search request failed");

        const users = await response.json();

        let html = "";
        if (users.length === 0) {
            html = "<p>No users found</p>";
        } else {
            users.forEach(u => {
                html += `
            <div class="search-result-item-home" 
                 data-userid="${u.id}" 
                 data-username="${u.fullName}" 
                 data-userpic="/images/${u.profilePictureUrl}">
                <img src="/images/${u.profilePictureUrl}" class="contact-pic" />
                <span>${u.fullName} (@${u.userName})</span>
            </div>`;
            });
        }

        $("#searchResultsContainer").html(html);
        $("#searchResultsModal").modal("show");
    } catch (err) {
        console.error("Search error:", err);
    }
});

// Handle click on search result → open chat
$(document).on("click", ".search-result-item-home", function () {
    const userId = $(this).data("userid");
    const userName = $(this).data("username");
    const userPic = $(this).data("userpic");

    // Close modal
    $("#searchResultsModal").modal("hide");

    // Simulate contact click
    $("#messagesContainer").data("current-chat-user", userId).html("");
    $(".chat-user-name").text(userName);
    $(".chat-pic").attr("src", userPic).attr("data-userid", userId);

    fetch(`/Home/GetMessages?userId=${userId}`)
        .then(r => r.json())
        .then(messages => {
            messages.forEach(m => {
                appendMessage(
                    m.senderId,
                    m.content,
                    m.senderId === $("#appData").data("current-user-id") // logged-in userId from DOM
                );
            });
        })
        .catch(err => console.error("Failed to load messages:", err));
});
