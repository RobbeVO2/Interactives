document.addEventListener('DOMContentLoaded', function () {
    const container = document.querySelector('.row');

    if (container) {
        container.addEventListener('click', function (event) {
            const target = event.target as HTMLElement;
            if (target && target.classList.contains('deleteFlowButton')) {
                const button = target as HTMLButtonElement;
                const flowId = button.getAttribute('data-flow-id');
                if (flowId) {
                    removeFlowFromProject(flowId, button);
                } else {
                    console.error('Flow ID not found');
                }
            }
        });
    } else {
        console.error("Container element not found");
    }
});

async function removeFlowFromProject(flowId: string, button: HTMLElement): Promise<void> {
    try {
        const response = await fetch(`/api/Flows/${flowId}`, {
            method: "DELETE",
            headers: {
                "Accept": "application/json",
                "Content-Type": "application/json"
            }
        });

        if (response.ok) {
            const card = button.closest('.col-md-4');
            if (card) {
                card.remove();
            } else {
                console.error('Card element not found');
            }
        } else {
            console.error("Failed to delete the flow from the project");
        }
    } catch (error) {
        console.error("Error deleting the flow:", error);
    }
}