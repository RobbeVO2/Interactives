document.addEventListener('DOMContentLoaded', () => {
    const updateButton = document.querySelector('.btn-outline-warning');

    if (updateButton) {
        updateButton.addEventListener('click', async () => {
            const titleInput = document.querySelector('#titleInput') as HTMLInputElement;
            const descriptionInput = document.querySelector('#descriptionInput') as HTMLInputElement;
            const subThemeIdElement = document.querySelector('#subThemeId') as HTMLElement;
            const flowIdElement = document.querySelector('#flowId') as HTMLElement;
            
            if (!subThemeIdElement) {
                console.error("Subtheme ID element not found");
                return;
            }

            if (!flowIdElement) {
                console.error("Flow ID element not found");
                return;
            }

            const subThemeId = parseInt(subThemeIdElement.innerText.trim());
            const flowId = parseInt(flowIdElement.innerText.trim());

            const updateSubThemeDto = {
                title: titleInput.value,
                description: descriptionInput.value
            };

            try {
                await updateSubTheme(subThemeId, updateSubThemeDto);
                window.location.href = `/SubTheme/SubThemesOfFlow?flowId=${flowId}`
            } catch (error) {
                console.error("An error occurred while updating the flow:", error);
            }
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
        } else {
            console.error("Failed to update Subtheme");
            alert("Failed to update Subtheme")
        }
    } catch (error) {
        console.error("Error updating Subtheme:", error);
        alert("Error updating Subtheme")
    }
}
