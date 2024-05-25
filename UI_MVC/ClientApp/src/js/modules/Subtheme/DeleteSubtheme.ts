document.addEventListener('DOMContentLoaded', function () {
    const container = document.querySelector('.row') as HTMLElement;

    if (container) {
        container.addEventListener('click', function (event) {
            const target = event.target as HTMLElement;
            if (target && target.classList.contains('deleteSubthemeButton')) {
                const button = target as HTMLButtonElement;
                const subthemeId = button.getAttribute('data-subtheme-id');
                if (subthemeId) {
                    removeSubtheme(subthemeId, button);
                } else {
                    console.error('Subtheme ID not found');
                }
            }
        });
    } else {
        console.error("Container element not found");
    }
});

async function removeSubtheme(subthemeId: string, button: HTMLButtonElement): Promise<void> {
    try {
        const response = await fetch(`/api/SubThemes/${subthemeId}`, {
            method: "DELETE",
            headers: {
                "Accept": "application/json",
                "Content-Type": "application/json"
            }
        });

        if (response.ok) {
            const card = button.closest('.col-md-4') as HTMLElement;
            if (card) {
                card.remove();
            } else {
                console.error('Card element not found');
            }
        } else {
            console.error("Failed to delete the subtheme");
        }
    } catch (error) {
        console.error("Error deleting the subtheme:", error);
    }
}