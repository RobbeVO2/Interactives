import {NextQuestion} from "../Answer/NextQuestion";

document.addEventListener('DOMContentLoaded', () => {
    let remainingTime = 30;
    const timerElement = document.getElementById('timer');
    const pauseButton = document.getElementById('TogglePauseButton');
    const questionForm = document.getElementById('QuestionForm');
    const questionIdInput = document.querySelector('input[name="questionId"]'); // Get the hidden input with name "questionId"
    const questionType = document.getElementById('questionType')
    const questionId = questionIdInput.value;
    let isPaused = false;

    function updateTimer() {
        if (!isPaused) {
            remainingTime -= 1;
            timerElement.textContent = remainingTime + ' seconden over';

            if (remainingTime <= 0) {
                clearInterval(timerInterval);
                if (questionType.value === 'Range'){
                    questionForm.submit(questionId); // Trigger de form submission
                } else{
                    NextQuestion(questionId); // Trigger de form submission

                }
                
            }
        }
    }

    const timerInterval = setInterval(updateTimer, 1000); // Update elke seconde

    pauseButton.addEventListener('click', () => {
        isPaused = !isPaused;
        pauseButton.textContent = isPaused ? 'Hervat' : 'Pauzeer';
    });
});