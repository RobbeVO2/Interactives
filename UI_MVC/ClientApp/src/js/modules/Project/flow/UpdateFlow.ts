document.addEventListener('DOMContentLoaded', () => {
    const updateButton = document.querySelector('.btn-outline-warning');

    if (updateButton) {
        updateButton.addEventListener('click', async function(event) {
            event.preventDefault();  // Prevent the default action (navigation)

            const nameInput = document.querySelector('#nameInput') as HTMLInputElement;
            const typeInput = document.querySelector('#typeInput') as HTMLSelectElement;
            const flowIdElement = document.querySelector('#flowId') as HTMLElement;
            const projectIdElement = document.getElementById("projectId") as HTMLElement;
            
            if (!flowIdElement) {
                console.error("Flow ID element not found");
                return;
            }

            const flowId = parseInt(flowIdElement.innerText.trim());
            const updateFlowDto = {
                name: nameInput.value,
                flowType: parseInt(typeInput.value)
            };

            try {
                await updateFlow(flowId, updateFlowDto);
                if (projectIdElement) {
                    const projectId : number = parseInt(projectIdElement.innerText.trim())
                    window.location.href = `/Project/ProjectDetails/${projectId}`
                }
            } catch (error) {
                console.error("An error occurred while updating the flow:", error);
            }
        });
    }
});

async function updateFlow(flowId: number, updateFlowDto: {
        name: string; flowType: number; 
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
