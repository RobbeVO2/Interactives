const submitButton = document.getElementById("submitNote");
submitButton.addEventListener('click', handleSubmit)

function handleSubmit() {
    var text = document.getElementById("text").value;
    var createdOn = document.getElementById("createdOn").value;
    var questionId = document.getElementById("questionId").value;

    var formData = JSON.stringify({
        text: text,
        createdOn: createdOn,
        questionId: questionId
    })

    fetch(`/api/Notes/${questionId}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: formData
    })
        .then(response => {
            if (!response.ok) {
                throw new Error("Failed to add note! " + response.message);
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

function handleResponse(response) {
    if (response.success) {
        alert(response.message);
    } else {
        alert(response.message);
    }
}