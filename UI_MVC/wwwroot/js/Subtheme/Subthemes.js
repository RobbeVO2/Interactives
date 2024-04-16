async function RemoveFlowFromProject() {
    const subthemeIdField = document.getElementById("subthemeID");
    const subthemeId = parseInt(subthemeIdField.innerText);

    fetch(`/api/Subthemes/${subthemeId}`, {
        method: "DELETE",
        body: subthemeId,
        headers: {
            "Accept": "application/json",
            "Content-Type": "application/json"
        }
    })
        .then(response => {
            if (response.ok) return response.ok;
            else console.log("Could not delete the flow from the project")
        })

    await loadPage();
    location.reload();

}


const deleteButton = document.getElementById('deleteFlowButton');
if (deleteButton) {
    deleteButton.addEventListener("click", RemoveFlowFromProject)
}

function loadPage() {
    return new Promise(resolve => setTimeout(resolve, 500));
}