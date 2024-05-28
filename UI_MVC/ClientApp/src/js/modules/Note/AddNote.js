var submitButton = document.getElementById("noteSubmitBtn");
if (submitButton) {
    submitButton.addEventListener('click', handleSubmit);
}

function handleSubmit(event) {
    var textElement = document.getElementById("noteText");
    var dateElement = document.getElementById("noteDate");
    var questionIdElement = document.getElementById("noteQuestionId");
    var managerIdElement = document.getElementById("noteManagerId");
    var sessionIdElement = document.getElementById("noteSessionId");
    if (!textElement || !dateElement || !questionIdElement || !managerIdElement || !sessionIdElement) {
        alert("One or more form elements are missing.");
        return;
    }
    var text = textElement.value;
    var createdOn = dateElement.value;
    var questionId = questionIdElement.value;
    var begeleiderId = managerIdElement.value;
    var sessionId = sessionIdElement.value;
    var formData = {
        text: text,
        createdOn: createdOn,
        questionId: questionId,
        begeleiderId: begeleiderId,
        sessionId: sessionId
    };
    fetch("api/Notes/".concat(questionId), {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(formData)
    })
        .then(function (response) {
            if (!response.ok) {
                throw new Error("Failed to add note! " + response.statusText);
            }
            return response.json();
        })
        .then(function (data) {
            handleResponse(data);
        })
        .catch(function (error) {
            alert(error.message);
        });
}

function handleResponse(response) {
    if (response.success) {
        alert(response.message);
    } else {
        alert(response.message);
    }
}
