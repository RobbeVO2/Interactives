document.addEventListener("DOMContentLoaded", () => {
    const checkboxes = document.querySelectorAll('.switch input[type="checkbox"]') as NodeListOf<HTMLInputElement>;

    checkboxes.forEach((checkbox) => {
        checkbox.addEventListener('change', async function (this: HTMLInputElement) {
            const card = this.closest('.card') as HTMLElement;
            const flowId = card.dataset.flowId;
            const selectButton = card.querySelector('.select-button') as HTMLInputElement;
            const statusElement = card.querySelector('.contact-status') as HTMLElement;

            if (this.checked) {
                selectButton.classList.remove('inactive');
                statusElement.textContent = "Contact collection status: Active";
            } else {
                selectButton.classList.add('inactive');
                statusElement.textContent = "Contact collection status: Inactive";
            }

            if (flowId) {
                await togglecontactCollectionStatus(flowId);
            } else {
                console.error('Flow ID not found');
            }
        });
    });
});


async function togglecontactCollectionStatus(flowId: string): Promise<void> {
    try {
        const response = await fetch(`/api/Flows/ToggleContactStatus/${flowId}`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            }
        });

        if (!response.ok) {
            throw new Error('Network response was not ok');
        }

        console.log('contact collection status toggled successfully');
    } catch (error) {
        console.error('There was a problem with the request:', error);
    }
}
