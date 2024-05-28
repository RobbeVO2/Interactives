document.addEventListener('DOMContentLoaded', function () {
    var table = document.querySelector('.table'); // Ensure your selector targets the specific table you want.
    if (table) {
        table.addEventListener('click', function (event) {
            var target = event.target;
            if (target.classList.contains('deleteQuestionButton') && target.tagName === 'BUTTON') {
                var questionId = target.getAttribute('data-question-id');
                if (questionId) {
                    removeQuestionFromProject(parseInt(questionId), target);
                }
            }
        });
    }
});

// Allow drop by preventing the default handling of the event
function allowDrop(ev) {
    ev.preventDefault();
}

// Initiate drag by setting the data type and the id of the dragged element
function drag(ev) {
    if (ev.dataTransfer && ev.target) {
        var target = ev.target; // Cast the target to the specific type
        ev.dataTransfer.setData("text/plain", target.id);
    }
}

// Handle the drop of the dragged element
function drop(ev) {
    var _a, _b;
    ev.preventDefault();
    var data = (_a = ev.dataTransfer) === null || _a === void 0 ? void 0 : _a.getData("text/plain");
    if (!data)
        return;
    var draggedElement = document.getElementById(data);
    var dropTarget = ev.target ? ev.target.closest("tr") : null;
    var tableBody = (_b = document.getElementById("questionsTable")) === null || _b === void 0 ? void 0 : _b.querySelector("tbody");
    if (dropTarget && draggedElement && dropTarget !== draggedElement && tableBody) {
        // Insert the dragged element before the drop target
        tableBody.insertBefore(draggedElement, dropTarget);
        // Optionally, you can handle reordering in the backend here
        updateQuestionOrderOnServer();
    }
}

console.log('QuestionsOrder.ts loaded');

// Update the server with the new order of questions
function updateQuestionOrderOnServer() {
    var rows = Array.from(document.querySelectorAll("#questionsTable tr"));
    var ids = rows.map(function (row) {
        return row.id.replace("question-", "");
    }).filter(function (id) {
        return id.trim() !== "";
    });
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
    }).then(function (response) {
        // Handle response here
        console.log('Order updated', response);
    }).catch(function (error) {
        console.error('Error updating order', error);
    });
}

function removeQuestionFromProject(questionId, button) {
    fetch("/api/Questions/".concat(questionId), {
        method: "DELETE",
        headers: {
            "Accept": "application/json",
            "Content-Type": "application/json"
        }
    })
        .then(function (response) {
            if (response.ok) {
                var row = button.closest('tr');
                if (row) {
                    row.remove(); // Removes the row from the table on successful deletion
                }
            } else {
                console.error("Failed to delete the question from the project");
            }
        })
        .catch(function (error) {
            console.error("Error deleting the question:", error);
        });
}
