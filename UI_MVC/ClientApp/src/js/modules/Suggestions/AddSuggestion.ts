document.addEventListener("DOMContentLoaded", function () {
    let sendBtn = document.getElementById("suggestionSubmitBtn") as HTMLInputElement | null
    let textElement = document.getElementById("suggestionText") as HTMLTextAreaElement | null
    if (textElement && sendBtn) {
        sendBtn.addEventListener("click", function () {
            console.log("button clicked")
            let text = textElement.value
            HandleSuggestion(text)
        })
    }
})

function HandleSuggestion(text : string) {
    fetch("/api/Suggestions/CreateSuggestion", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(text)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
            return response.json();
        })
        .then(data => {
            console.log(data);
            // Handle success
            alert("succesfully created suggestion!")
        })
        .catch(error => {
            console.error('There was a problem with the fetch operation:', error);
        });
}