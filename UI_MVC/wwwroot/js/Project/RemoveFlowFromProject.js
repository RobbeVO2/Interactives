document.addEventListener('DOMContentLoaded', function () {
    const table = document.querySelector('.table'); // Make sure this is a unique enough selector

    table.addEventListener('click', function (event) {
        if (event.target.classList.contains('deleteFlowButton')) {
            const button = event.target;
            const flowId = button.getAttribute('data-flow-id');
            removeFlowFromProject(flowId, button);
        }
    });
});

async function removeFlowFromProject(flowId, button) {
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
            row.remove();
        } else {
            console.error("Failed to delete the flow from the project");
        }
    } catch (error) {
        console.error("Error deleting the flow:", error);
    }
}