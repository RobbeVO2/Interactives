import * as cocoSsd from '@tensorflow-models/coco-ssd';
import '@tensorflow/tfjs';

document.addEventListener('DOMContentLoaded', async () => {
    const video = document.getElementById('cameraVideo');
    const canvas = document.getElementById('canvas');
    const ctx = canvas.getContext('2d');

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

    function renderPredictions(predictions, ctx, video) {
        ctx.clearRect(0, 0, ctx.canvas.width, ctx.canvas.height);
        ctx.canvas.width = video.videoWidth;
        ctx.canvas.height = video.videoHeight;

        predictions.forEach(prediction => {
            if (prediction.class === 'person') {
                const [x, y, width, height] = prediction.bbox;

                // Tekenen van de voorspellingen
                ctx.strokeStyle = '#00FFFF';
                ctx.lineWidth = 4;
                ctx.strokeRect(x, y, width, height);
                ctx.fillStyle = '#00FFFF';
                ctx.fillText(prediction.score.toFixed(3) + ' | ' + prediction.class, x, y);
            }
        });
    }

    await setupCamera();
    video.play();
    runDetection();
});
