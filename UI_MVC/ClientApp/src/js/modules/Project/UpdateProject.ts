document.addEventListener('DOMContentLoaded', () => {
    const updateButton = document.querySelector('.btn-outline-warning');

    if (updateButton) {
        updateButton.addEventListener('click', async () => {
            const projectIdElement = document.getElementById('projectId') as HTMLElement;
            const nameInput = document.getElementById('nameInput') as HTMLInputElement;
            const endDateInput = document.getElementById('endDateInput') as HTMLInputElement;
            const descriptionInput = document.getElementById('descriptionInput') as HTMLInputElement;

            if (!projectIdElement) {
                console.error("Project ID element not found");
                return;
            }

            const projectId = parseInt(projectIdElement.innerText.trim());
            const updateProjectDto = {
                Name: nameInput.value,
                EndDate: endDateInput.value || null,  
                Description: descriptionInput.value
            };

            try {
                await updateProject(projectId, updateProjectDto);
                window.location.href = `/Project`
            } catch (error) {
                console.error("An error occurred while updating the flow:", error);
            }
            
        });
    }
});

async function updateProject(projectId: number, updateProjectDto: { Name: string; EndDate: string | null; Description: string; }) {
    try {
        const response = await fetch(`/api/Projects/${projectId}`, {
            method: "PUT",
            headers: {
                "Accept": "application/json",
                "Content-Type": "application/json"
            },
            body: JSON.stringify(updateProjectDto)
        });

        if (response.ok) {
            alert("Project updated successfully");
            window.location.reload();
        } else {
            console.error("Failed to update project");
            const errorData = await response.json();
            console.error("Error details:", errorData);
        }
    } catch ( error) {
        console.error("Error updating project:", error);
    }
}
