var flowType = document.getElementById("flowtype").value;
var countdown = 30;
var timerId;

function startTimer() {
    timerId = setInterval(function() {
        countdown--;
        document.getElementById('timer').innerText = countdown + " seconden over";

        if (countdown <= 0) {
            clearInterval(timerId);
            document.getElementById('QuestionForm').submit();
        }
    }, 1000);
}

if (flowType === "Circular") {
    // Initieer de timer tekst
    document.getElementById('timer').innerText = "30 seconden over";
    startTimer();
    document.getElementById('TogglePauseButtonContainer').style.display = 'block';
}

//eventListener to pause the timer
document.getElementById('TogglePauseButton').addEventListener('click', function () {
    // Check if the timer is currently running (not paused)
    if (timerId) {
        clearInterval(timerId);
        timerId = null;
        this.classList.add("clicked");
    } else {
        startTimer();
        this.classList.remove("clicked");
    }
});

document.getElementById('QuestionForm').addEventListener('submit', function(event) {
    // Prevent the default form submission
    event.preventDefault();

    // Get the value of the range input
    var answerText = document.querySelector('input[type="range"]').value;

    // Set the value of the answerText input field
    document.getElementById('answerText').value = answerText;

    // Submit the form
    this.submit();
});
    