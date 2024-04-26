document.addEventListener('DOMContentLoaded', () => {
    let remainingTime = 30; // Starttijd in seconden
    const timerElement = document.getElementById('timer');
    const pauseButton = document.getElementById('TogglePauseButton');
    const submitButton = document.querySelector('#QuestionForm button[type="submit"]');
    let isPaused = false;

    function updateTimer() {
        if (!isPaused) {
            remainingTime -= 1;
            timerElement.textContent = remainingTime + ' seconden over';

            if (remainingTime <= 0) {
                clearInterval(timerInterval);
                submitButton.click(); // Trigger de click event van de submit-knop
            }
        }
    }

    const timerInterval = setInterval(updateTimer, 1000); // Update elke seconde

    pauseButton.addEventListener('click', () => {
        isPaused = !isPaused;
        pauseButton.textContent = isPaused ? 'Hervat' : 'Pauzeer';
    });
});