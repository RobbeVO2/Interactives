import { NextQuestion } from "../Answer/NextQuestion";

document.addEventListener('DOMContentLoaded', () => {
    let remainingTime = 30;
    const timerElement = document.getElementById('timer') as HTMLElement;
    const pauseButton = document.getElementById('TogglePauseButton') as HTMLButtonElement;
    const questionForm = document.getElementById('QuestionForm') as HTMLFormElement;
    const questionIdInput = document.querySelector('input[name="questionId"]') as HTMLInputElement; // Get the hidden input with name "questionId"
    const questionType = document.getElementById('questionType') as HTMLInputElement;
    const questionId = questionIdInput.value;
    let isPaused = false;

    function updateTimer() {
        if (!isPaused) {
            remainingTime -= 1;
            timerElement.textContent = remainingTime + ' seconden over';

            if (remainingTime <= 0) {
                clearInterval(timerInterval);
                if (questionType.value === 'Range') {
                    questionForm.submit(); // Trigger the form submission
                } else {
                    NextQuestion(questionId); // Trigger the form submission
                }
            }
        }
    }

    const timerInterval = setInterval(updateTimer, 1000); // Update every second

    pauseButton.addEventListener('click', () => {
        isPaused = !isPaused;
        pauseButton.textContent = isPaused ? 'Hervat' : 'Pauzeer';
    });
});
