document.addEventListener("DOMContentLoaded", function () {
    const checkboxes = document.querySelectorAll('.switch input[type="checkbox"]') as NodeListOf<HTMLInputElement>;

    checkboxes.forEach(function (checkbox) {
        checkbox.addEventListener('change', function (this: HTMLInputElement) {
            const card = this.closest('.card') as HTMLElement;
            const projectId = card.dataset.projectData;
            const selectButton = card.querySelector('.select-button') as HTMLElement;
            const statuselement = card.querySelector('.card-text') as HTMLElement;

            if (this.checked) {
                card.classList.remove('inactive');
                selectButton.classList.remove('inactive');
                statuselement.textContent = "Status: Active";
            } else {
                card.classList.add('inactive');
                selectButton.classList.add('inactive');
                statuselement.textContent = "Status: Inactive";
            }

            if (projectId) {
                toggleProjectStatus(projectId);
            } else {
                console.error('Project ID not found');
            }
        });
    });
});

async function toggleProjectStatus(projectId: string): Promise<void> {
    try {
        const response = await fetch(`/api/Projects/ToggleStatus/${projectId}`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json'
            }
        });

        if (!response.ok) {
            throw new Error('Network response was not ok');
        }

        // Handle success response
        console.log('Project status toggled successfully');
    } catch (error) {
        // Handle error
        console.error('There was a problem with the request:', error);
    }
}
