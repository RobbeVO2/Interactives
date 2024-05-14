document.addEventListener("DOMContentLoaded", function () {
    const table = document.querySelector(".table");

    if (table) {
        table.addEventListener("click", function (event) {
            const target = event.target as HTMLElement;
            if (target.classList.contains("deleteSubthemeButton")) {
                const subthemeId = target.getAttribute('data-subtheme-id');
                if (subthemeId) {
                    removeSubthemeFromFlow(subthemeId, target);
                } else {
                    console.error('Subtheme ID not found');
                }
            }
        });
    } else {
        console.error('Table element not found');
    }
});

async function removeSubthemeFromFlow(subthemeId: string, button: HTMLElement): Promise<void> {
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
            if (row) {
                row.remove();
            } else {
                console.error('Row element not found');
            }
        } else {
            console.error("Failed to delete the subtheme");
        }
    } catch (error) {
        console.error("Error deleting the subtheme:", error);
    }
}
