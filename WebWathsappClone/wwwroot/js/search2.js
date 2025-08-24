// Handle search (only when pressing Enter)
$("#searchBox2").on("keyup", async function (e) {
    if (e.key !== "Enter") return; // Only act when Enter is pressed

    let query = $(this).val().trim();
    if (query.length < 2) return; // wait until user types 2+ chars

    try {
        const response = await fetch(`/Search/AddContact?searchString=${encodeURIComponent(query)}`);
        if (!response.ok) throw new Error("Search request failed");

        const users = await response.json();

        let html = "";
        if (users.length === 0) {
            html = "<p>No users found</p>";
        } else {
            users.forEach(u => {
                html += `
            <div class="search-result-item-layout" 
                 data-userid="${u.id}" 
                 data-username="${u.fullName}" 
                 data-userpic="/images/${u.profilePictureUrl}">
                <img src="/images/${u.profilePictureUrl}" class="contact-pic" />
                <span>${u.fullName} (@${u.userName})</span>
            </div>`;
            });
        }

        $("#searchResultsContainer2").html(html);
        $("#searchResultsModal2").modal("show");
    } catch (err) {
        console.error("Search error:", err);
    }
});

// Handle click on search result → open chat
$(document).on("click", ".search-result-item-layout", function () {

    console.log("Clicked element:", this);
    console.log("Data attributes:", $(this).data());
    const userId = $(this).data("userid");
    console.log("User ID:", userId);


    // Close the search modal
    $("#searchResultsModal2").modal("hide");

    // Redirect to the user profile 
    window.location.href = `/Profile/Index?userId=${userId}`;
});


