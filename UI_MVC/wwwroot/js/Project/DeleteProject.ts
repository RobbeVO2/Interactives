document.addEventListener('DOMContentLoaded', () => {
    const deleteButtons = document.querySelectorAll('.btn-outline-danger');

    deleteButtons.forEach(button => {
        button.addEventListener('click', () => {
            const projectId = button.getAttribute('data-project-id');

            if (projectId) {
                deleteProject(parseInt(projectId));
            }
        });
    });
});

async function deleteProject(projectId: number): Promise<void> {
    try {
        const response = await fetch(`/api/Projects/${projectId}`, {
            method: "DELETE",
            headers: {
                "Accept": "application/json",
                "Content-Type": "application/json"
            }
        });

        if (response.ok) {
            window.location.reload();
            alert("Project deleted successfully");
        } else {
            console.error("Failed to delete project");
        }
    } catch (error) {
        console.error("Error deleting project:", error);
    }
}
