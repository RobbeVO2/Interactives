document.addEventListener('DOMContentLoaded', () => {
    let remainingTime = 30;
    const timerElement = document.getElementById('timer');
    const pauseButton = document.getElementById('TogglePauseButton');
    const questionForm = document.getElementById('QuestionForm');
    let isPaused = false;

    function updateTimer() {
        if (!isPaused) {
            remainingTime -= 1;
            timerElement.textContent = remainingTime + ' seconden over';

            if (remainingTime <= 0) {
                clearInterval(timerInterval);
                questionForm.submit(); // Trigger de form submission
            }
        }
    }

    const timerInterval = setInterval(updateTimer, 1000); // Update elke seconde

    pauseButton.addEventListener('click', () => {
        isPaused = !isPaused;
        pauseButton.textContent = isPaused ? 'Hervat' : 'Pauzeer';
    });
});