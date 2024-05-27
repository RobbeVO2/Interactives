document.addEventListener('DOMContentLoaded', function () {
    const container = document.querySelector('.table') as HTMLElement;

    if (container) {
        container.addEventListener('click', async function (event) {
            const target = event.target as HTMLElement;
            if (target && target.classList.contains('deleteOptionButton')) {
                const button = target as HTMLButtonElement;
                const optionId = button.getAttribute('data-option-id');
                if (optionId) {
                    await removeOption(optionId, button);
                } else {
                    console.error('Option ID not found');
                }
            }
        });
    } else {
        console.error("Container element not found");
    }
});

async function removeOption(optionId: string, button: HTMLButtonElement): Promise<void> {
    try {
        const response = await fetch(`/api/Options/${optionId}`, {
            method: "DELETE",
            headers: {
                "Accept": "application/json",
                "Content-Type": "application/json"
            }
        });

        if (response.ok) {
            const row = button.closest('tr') as HTMLElement;
            if (row) {
                row.remove();
            } else {
                console.error('Row element not found');
            }
        } else {
            console.error("Failed to delete the option");
        }
    } catch (error) {
        console.error("Error deleting the option:", error);
    }
}