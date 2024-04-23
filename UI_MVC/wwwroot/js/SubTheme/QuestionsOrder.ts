document.addEventListener('DOMContentLoaded', () => {
    const table = document.querySelector('.table'); // Ensure your selector targets the specific table you want.

    if (table) {
        table.addEventListener('click', event => {
            const target = event.target as HTMLElement;
            if (target.classList.contains('deleteQuestionButton') && target.tagName === 'BUTTON') {
                const questionId = target.getAttribute('data-question-id');
                if (questionId) {
                    removeQuestionFromProject(parseInt(questionId), target);
                }
            }
        });
    }
});



// Helper type to enhance the specificity of the element type
type DraggableTableRow = HTMLTableRowElement & {
    id: string;  // Ensuring 'id' is always expected as a string
};

// Allow drop by preventing the default handling of the event
function allowDrop(ev: DragEvent): void {
    ev.preventDefault();
}

// Initiate drag by setting the data type and the id of the dragged element
function drag(ev: DragEvent): void {
    if (ev.dataTransfer && ev.target) {
        const target = ev.target as DraggableTableRow;  // Cast the target to the specific type
        ev.dataTransfer.setData("text/plain", target.id);
    }
}

// Handle the drop of the dragged element
function drop(ev: DragEvent): void {
    ev.preventDefault();
    const data = ev.dataTransfer?.getData("text/plain");
    if (!data) return;

    const draggedElement = document.getElementById(data) as DraggableTableRow | null;
    const dropTarget = ev.target ? (ev.target as Element).closest("tr") as DraggableTableRow | null : null;
    const tableBody = document.getElementById("questionsTable")?.querySelector("tbody");

    if (dropTarget && draggedElement && dropTarget !== draggedElement && tableBody) {
        // Insert the dragged element before the drop target
        tableBody.insertBefore(draggedElement, dropTarget);

        // Optionally, you can handle reordering in the backend here
        updateQuestionOrderOnServer();
    }
}
console.log('QuestionsOrder.ts loaded');

// Update the server with the new order of questions
function updateQuestionOrderOnServer(): void {
    const rows = Array.from(document.querySelectorAll<DraggableTableRow>("#questionsTable tr"));
    const ids = rows.map(row => row.id.replace("question-", "")).filter(id => id.trim() !== "");

    console.log("Filtered IDs before sending:", ids);

    if (ids.length === 0) {
        console.error("No valid IDs found, not updating the order.");
        return;
    }

    // Send the new order to the server
    fetch("/api/Subthemes/UpdateQuestionOrder", {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(ids)
    }).then(response => {
        // Handle response here
        console.log('Order updated', response);
    }).catch(error => {
        console.error('Error updating order', error);
    });
}



function removeQuestionFromProject(questionId: number, button: HTMLElement): void {
    fetch(`/api/Questions/${questionId}`, {
        method: "DELETE",
        headers: {
            "Accept": "application/json",
            "Content-Type": "application/json"
        }
    })
        .then(response => {
            if (response.ok) {
                const row = button.closest('tr');
                if (row) {
                    row.remove(); // Removes the row from the table on successful deletion
                }
            } else {
                console.error("Failed to delete the question from the project");
            }
        })
        .catch(error => {
            console.error("Error deleting the question:", error);
        });
}
