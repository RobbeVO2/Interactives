import * as cocoSsd from '@tensorflow-models/coco-ssd';
import '@tensorflow/tfjs';

document.addEventListener('DOMContentLoaded', async () => {
    const video = document.getElementById('cameraVideo');
    const canvas = document.getElementById('canvas');
    const ctx = canvas.getContext('2d');
    const rangeInput = document.getElementById('rangeInput');
    const labels = document.querySelectorAll('.range-labels li');

    const optionElements = document.querySelectorAll('.range input[type="hidden"]');
    const optionIds = Array.from(optionElements).map(el => el.value);

    rangeInput.addEventListener('input', () => {
       
        const selectedOptionId = optionIds[rangeInput.value - 1];
        document.getElementById('answerText').value = selectedOptionId;
    });
    // Update de waarde en het uiterlijk van de range labels
    function updateRange(value) {
        rangeInput.value = value;

        labels.forEach((label, index) => {
            if (index < value) {
                label.style.color = 'var(--active-color)';
            } else {
                label.style.color = 'var(--text-color)';
            }
        });

        // Trigger de input event om het verborgen veld bij te werken
        rangeInput.dispatchEvent(new Event('input'));
    }

    function updateRangeInput(section) {
        // Gebruik de array van IDs om de geselecteerde ID te krijgen
        const selectedOptionId = optionIds[section - 1]; // -1 omdat indices in JavaScript 0-gebaseerd zijn
        const answerInput = document.getElementById('answerText');

        if (answerInput) { // Controleer of het element bestaat voordat je er waarde aan toewijst
            answerInput.value = selectedOptionId; // Update de verborgen input
        }

        // Update de range input
        const rangeInput = document.getElementById('rangeInput');
        rangeInput.value = section; // Update de slider
        // Trigger de 'input' event zodat de event listener dit kan oppakken
        rangeInput.dispatchEvent(new Event('input'));
    }

    // Voeg een 'click' event toe aan de labels
    labels.forEach((label, index) => {
        label.addEventListener('click', () => {
            updateRange(index + 1);
        });
    });

    // Voeg een 'input' event toe aan de range input
    rangeInput.addEventListener('input', () => {
        const selectedOption = document.getElementById(`option${rangeInput.value}`);
        document.getElementById('answerText').value = selectedOption.value;
    });

    async function setupCamera() {
        if (navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
            const stream = await navigator.mediaDevices.getUserMedia({ video: true });
            video.srcObject = stream;
            return new Promise((resolve) => {
                video.onloadedmetadata = () => {
                    resolve(video);
                };
            });
        }
        throw new Error('Webcam not available');
    }

    async function runDetection() {
        const model = await cocoSsd.load();
        detectFrame(video, model);
    }

    function detectFrame(video, model) {
        model.detect(video).then(predictions => {
            renderPredictions(predictions, ctx, video);
            requestAnimationFrame(() => {
                detectFrame(video, model);
            });
        });
    }

    // Aangepaste versie van je functie renderPredictions
    function renderPredictions(predictions, ctx, video) {
        ctx.clearRect(0, 0, ctx.canvas.width, ctx.canvas.height);
        ctx.canvas.width = video.videoWidth;
        ctx.canvas.height = video.videoHeight;

        const numOptions = rangeInput.max; // Aantal opties
        const sectionWidth = video.videoWidth / numOptions;

        predictions.forEach(prediction => {
            if (prediction.class === 'person') {
                const x = prediction.bbox[0];
                const section = Math.floor(x / sectionWidth) + 1;

                if (section > 0 && section <= numOptions) { // Zorg dat de sectie binnen geldige grenzen valt
                    updateRangeInput(section);
                }

                ctx.strokeStyle = '#00FFFF';
                ctx.lineWidth = 4;
                ctx.strokeRect(prediction.bbox[0], prediction.bbox[1], prediction.bbox[2], prediction.bbox[3]);
                ctx.fillStyle = '#00FFFF';
                ctx.fillText(`${prediction.score.toFixed(3)} | ${prediction.class}`, prediction.bbox[0], prediction.bbox[1]);
            }
        });
    }



    await setupCamera();
    video.play();
    await runDetection();
});
