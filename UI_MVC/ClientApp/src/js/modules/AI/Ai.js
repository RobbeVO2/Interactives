import * as tf from '@tensorflow/tfjs';
import * as cocoSsd from '@tensorflow-models/coco-ssd';

let model;
let isPaused = false; // Status voor het pauzeren van de video

document.addEventListener("DOMContentLoaded", async function() {
    await loadModel();
    enableWebcam();
});

async function loadModel() {
    model = await cocoSsd.load();
    console.log('Model Loaded Successfully!');
}
// Functie om de webcam te activeren
function enableWebcam() {
    const video = document.getElementById('webcam');
    if (navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
        navigator.mediaDevices.getUserMedia({ video: true })
            .then(stream => {
                video.srcObject = stream;
                video.addEventListener('loadeddata', function() {
                    if (!isPaused && video.paused) {
                        video.play().catch(e => console.error('Error trying to play video:', e));
                    }
                });
            })
            .catch(error => {
                console.error('Error accessing the webcam.', error);
            });
    } else {
        alert('Webcam is not supported by your browser!');
    }
}

// Voorspellingen doen op de videostream
function predictWebcam() {
    if (!model || isPaused) return;
    model.detect(video).then(predictions => {
        // Verwerk hier je voorspellingen
        requestAnimationFrame(predictWebcam); // Blijf voorspellingen updaten
    });
}

// Pauzeknopfunctionaliteit
document.getElementById('TogglePauseButton').addEventListener('click', function() {
    isPaused = !isPaused;
    const video = document.getElementById('webcam');
    if (isPaused) {
        video.pause();
        this.textContent = 'Hervatten';
    } else {
        video.play();
        this.textContent = 'Pauzeer';
        predictWebcam(); // Hervat het voorspellen
    }
});
