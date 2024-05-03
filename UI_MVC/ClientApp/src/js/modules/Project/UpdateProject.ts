document.addEventListener('DOMContentLoaded', () => {
    const updateButton = document.querySelector('.btn-outline-warning');

    if (updateButton) {
        updateButton.addEventListener('click', async () => {
            const projectIdElement = document.querySelector('#projectId') as HTMLElement;
            const nameInput = document.querySelector('#nameInput') as HTMLInputElement;
            const endDateInput = document.querySelector('#endDateInput') as HTMLInputElement;
            const descriptionInput = document.querySelector('#descriptionInput') as HTMLInputElement;

            if (!projectIdElement) {
                console.error("Project ID element not found");
                return;
            }

            const projectId = parseInt(projectIdElement.innerText.trim());
            var endDate = "";
            if (endDateInput.value != null && endDateInput.value != "") {
                endDate = parseDate(endDateInput.value);
            }
            const updateProjectDto = {
                Name: nameInput.value,
                EndDate: endDate,
                Description: descriptionInput.value
            };

            await updateProject(projectId, updateProjectDto);
        });
    }
});

async function updateProject(projectId: number, updateProjectDto: { Name: string; EndDate: string; Description: string; }) {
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
        }
    } catch (error) {
        console.error("Error updating project:", error);
    }
}

function parseDate(dateString: string) {
    // Split the input date string by '-', '/', or '.' to handle different formats
    const parts = dateString.split(/[-\/.]/);
    // Extract the year, month, and day
    const year = parts[2];
    const month = parts[1];
    const day = parts[0];
    // Format the date as 'yyyy-mm-dd' to ensure consistency
    return `${year}-${month.padStart(2, '0')}-${day.padStart(2, '0')}`;
}
