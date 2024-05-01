document.addEventListener('DOMContentLoaded', () => {
    const updateButton = document.querySelector('.btn-outline-warning');

    if (updateButton) {
        updateButton.addEventListener('click', () => {
            const nameInput = document.querySelector('#nameInput') as HTMLInputElement;
            const typeInput = document.querySelector('#typeInput') as HTMLSelectElement;
            const flowIdElement = document.querySelector('#flowId') as HTMLElement;

            if (!flowIdElement) {
                console.error("Flow ID element not found");
                return;
            }

            const flowId = parseInt(flowIdElement.innerText.trim());

            const updateFlowDto = {
                name: nameInput.value,
                flowType: parseInt(typeInput.value) // Convert the value to integer
            };

            updateFlow(flowId, updateFlowDto);
        });
    }
});

async function updateFlow(flowId: number, updateFlowDto: {
        name: string; flowType: number; // Convert the value to integer
    }) {
    try {
        const response = await fetch(`/api/Flows/${flowId}`, {
            method: "PUT",
            headers: {
                "Accept": "application/json",
                "Content-Type": "application/json"
            },
            body: JSON.stringify(updateFlowDto)
        });

        if (response.ok) {
            alert("Flow updated successfully");
          
        } else {
            console.error("Failed to update Flow");
           
        }
    } catch (error) {
        console.error("Error updating Flow:", error);
    }
}
