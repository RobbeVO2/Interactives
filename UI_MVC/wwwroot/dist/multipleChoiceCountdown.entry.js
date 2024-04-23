/******/ (() => { // webpackBootstrap
var __webpack_exports__ = {};
/*!***********************************************************!*\
  !*** ../wwwroot/js/Countdowns/MultipleChoiceCountdown.js ***!
  \***********************************************************/
document.addEventListener('DOMContentLoaded', function() {
    var flowType = document.getElementById("flowtype").value;
    var countdown = 30;
    var timerId;

    function startTimer() {
        timerId = setInterval(function() {
            countdown--;
            document.getElementById('timer').innerText = countdown + " seconden over";

            if (countdown <= 0) {
                clearInterval(timerId);
                document.getElementById('MultipleChoiceForm').submit();
            }
        }, 1000);
    }

    if (flowType === "Circular") {
        // Initieer de timer tekst
        document.getElementById('timer').innerText = "30 seconden over";
        startTimer();
        document.getElementById('TogglePauseButtonContainer').style.display = '';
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

    document.getElementById('MultipleChoiceForm').addEventListener('submit', function(event) {
        event.preventDefault();

        var selectedCheckboxes = document.querySelectorAll('input[name="Answers"]:checked');
        var answerTexts = Array.from(selectedCheckboxes).map(function(checkbox) {
            var correspondingLabel = document.querySelector('label[for="' + checkbox.id + '"]');
            return correspondingLabel.textContent;
        });

        document.getElementById('answerText').value = document.querySelector('input[name="questionId"]').value;


        // Submit het formulier als de tijd om is
        if (countdown <= 0) {
            this.submit();
        }
        this.submit();
    });
});
/******/ })()
;
//# sourceMappingURL=multipleChoiceCountdown.entry.js.map