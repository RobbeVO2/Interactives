document.addEventListener('DOMContentLoaded', function () {
    const table = document.querySelector('.table'); // Make sure this is a unique enough selector

    if (table) {
        table.addEventListener('click', function (event) {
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
        console.error("Table element not found");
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
            const row = button.closest('tr');
            if (row) {
                row.remove();
            } else {
                console.error('Row element not found');
            }
        } else {
            console.error("Failed to delete the flow from the project");
        }
    } catch (error) {
        console.error("Error deleting the flow:", error);
    }
}
