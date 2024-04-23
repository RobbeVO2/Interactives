document.addEventListener("DOMContentLoaded", function() {
    const table = document.querySelector(".table");

    table.addEventListener("click", function(event) {
        if (event.target.classList.contains("deleteSubThemeButton")) {
            const subThemeId = event.target.getAttribute('data-sub-theme-id');
            removeSubThemeFromFlow(subThemeId, event.target);
        }
    });
});

async function removeSubThemeFromFlow(subThemeId, button) {
    try {
        const response = await fetch(`/api/SubThemes/${subThemeId}`, {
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
            console.error("Failed to delete the sub theme");
        }
    } catch (error) {
        console.error("Error deleting the sub theme:", error);
    }
}