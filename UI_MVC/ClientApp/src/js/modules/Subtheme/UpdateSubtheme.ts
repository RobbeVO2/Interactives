document.addEventListener('DOMContentLoaded', () => {
    const updateButton = document.querySelector('.btn-outline-warning');

    if (updateButton) {
        updateButton.addEventListener('click', () => {
            const titleInput = document.querySelector('#titleInput') as HTMLInputElement;
            const descriptionInput = document.querySelector('#descriptionInput') as HTMLInputElement;
            const subThemeIdElement = document.querySelector('#subThemeId') as HTMLElement;

            if (!subThemeIdElement) {
                console.error("Subtheme ID element not found");
                return;
            }

            const subThemeId = parseInt(subThemeIdElement.innerText.trim());

            const updateSubThemeDto = {
                title: titleInput.value,
                description: descriptionInput.value
            };

            updateSubTheme(subThemeId, updateSubThemeDto);
        });
    }
});

async function updateSubTheme(subThemeId: number, updateSubThemeDto: any): Promise<void> {
    try {
        const response = await fetch(`/api/Subthemes/${subThemeId}`, {
            method: "PUT",
            headers: {
                "Accept": "application/json",
                "Content-Type": "application/json"
            },
            body: JSON.stringify(updateSubThemeDto)
        });

        if (response.ok) {
            console.log("Subtheme updated successfully");
            alert("Subtheme updated successfully")
            // Optionally, you can perform any UI updates here if needed
        } else {
            console.error("Failed to update Subtheme");
            alert("Failed to update Subtheme")
            // Optionally, you can handle error responses here
        }
    } catch (error) {
        console.error("Error updating Subtheme:", error);
        alert("Error updating Subtheme")
    }
}
