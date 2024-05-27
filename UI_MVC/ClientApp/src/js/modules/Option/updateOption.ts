document.addEventListener("DOMContentLoaded", async () => {
    const submitBtn = document.getElementById("updateOptionBtn") as HTMLButtonElement | null;
    const questionIdElement = document.getElementById("questionId") as HTMLInputElement | null;
    const newTextElement = document.getElementById("newText") as HTMLInputElement | null;
    const optionIdElement = document.getElementById("optionId") as HTMLInputElement | null;

    if (submitBtn) {
        submitBtn.addEventListener("click", updateOption);
    }    

    async function updateOption() {
        if (questionIdElement && newTextElement && optionIdElement) {
            const questionId = questionIdElement.value;
            const newText = newTextElement.value;
            const optionId = optionIdElement.value;

            if (newText.trim() === "" || optionId.trim() === "") {
                alert("Please fill in all the fields.");
                return;
            }

            try {
                const response = await fetch(`/Option/EditOption/${optionId}`, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify(newText)
                });

                if (response.ok) {
                    alert("Successfully updated option");
                    window.location.href = `/Option/` + encodeURIComponent(questionId);
                } else {
                    alert("Failed to update the option. Please try again.");
                }
            } catch (error) {
                console.error("Error updating option:", error);
                alert("An error occurred. Please try again.");
            }
        }
    }
});
