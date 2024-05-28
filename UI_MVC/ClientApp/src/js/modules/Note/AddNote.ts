document.addEventListener('DOMContentLoaded', function () {
    console.log("typescript found");

    const textElement: HTMLInputElement | null = document.getElementById("noteText") as HTMLInputElement;
    const submitButton = document.getElementById("noteSubmitBtn");

    if (submitButton) {
        console.log("submit button found!");
        submitButton.addEventListener('click', handleSubmit);
    }


    function handleSubmit() {
        const dateElement: HTMLInputElement | null = document.getElementById("noteDate") as HTMLInputElement;
        const questionIdElement: HTMLInputElement | null = document.getElementById("noteQuestionId") as HTMLInputElement;
        const managerIdElement: HTMLInputElement | null = document.getElementById("noteManagerId") as HTMLInputElement;
        const sessionIdElement: HTMLInputElement | null = document.getElementById("noteSessionId") as HTMLInputElement;

        if (!textElement || !dateElement || !questionIdElement || !managerIdElement || !sessionIdElement) {
            alert("One or more form elements are missing.");
            return;
        }

        const text: string = textElement.value;
        const createdOn: string = dateElement.value;
        const questionId: string = questionIdElement.value;
        const begeleiderId: string = managerIdElement.value;
        const sessionId: string = sessionIdElement.value;

        const formData = {
            text: text,
            createdOn: createdOn,
            questionId: questionId,
            begeleiderId: begeleiderId,
            sessionId: sessionId
        };

        fetch(`/api/Notes/${questionId}`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(formData)
        })
            .then(response => {
                if (!response.ok) {
                    throw new Error("Failed to add note! " + response.statusText);
                }
                return response.json();
            })
            .then(data => {
                handleResponse(data);
            })
            .catch(error => {
                alert(error.message);
            });
    }

    function handleResponse(response: { success: boolean; message: string }) {
        if (response.success) {
            if (textElement) {
                textElement.value = "";
                alert(response.message);
            }
        } else {
            alert(response.message);
        }
    }

}); // end of DOMContentLoaded event listener