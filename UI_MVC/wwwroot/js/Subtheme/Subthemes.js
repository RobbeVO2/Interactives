document.addEventListener("DOMContentLoaded", function() {
    const table = document.querySelector(".table"); 

    table.addEventListener("click", function(event) {
        if (event.target.classList.contains("deleteSubthemeButton")) {
            const subthemeId = event.target.getAttribute('data-subtheme-id');
            removeSubthemeFromFlow(subthemeId, event.target);
        }
    });
});

async function removeSubthemeFromFlow(subthemeId, button) {
    try {
        const response = await fetch(`/api/Subthemes/${subthemeId}`, {
            method: "DELETE",
            headers: {
                "Accept": "application/json",
                "Content-Type": "application/json"
            }
        });

        if (response.ok) {
            const row = button.closest("tr");
            row.remove();
        } else {
            console.error("Failed to delete the subtheme");
        }
    } catch (error) {
        console.error("Error deleting the subtheme:", error);
    }
}
