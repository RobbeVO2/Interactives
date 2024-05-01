import * as cocoSsd from '@tensorflow-models/coco-ssd';
import '@tensorflow/tfjs';

document.addEventListener('DOMContentLoaded', async () => {
    const video = document.getElementById('cameraVideo');
    const canvas = document.getElementById('canvas');
    const ctx = canvas.getContext('2d');
    const labelsContainer = document.querySelector('.range-labels');
    const answerInput = document.getElementById('answerText');
    const slidersContainer = document.getElementById('slidersContainer');
    const colors = ['#FF5733', '#33FF57', '#3357FF', '#FFFF33', '#FF33FF'];


    const optionIds = Array.from(document.querySelectorAll('.range-labels li'))
        .map(li => li.dataset.optionId);
    console.log(optionIds);

    async function setupCamera() {
        if (navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
            const stream = await navigator.mediaDevices.getUserMedia({video: true});
            video.srcObject = stream;
            return new Promise((resolve) => {
                video.onloadedmetadata = () => {
                    // Set the canvas dimensions to match the video
                    canvas.width = video.videoWidth;
                    canvas.height = video.videoHeight;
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
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            handlePredictions(predictions, ctx, video);
            requestAnimationFrame(() => {
                detectFrame(video, model);
            });
        });
    }

    function handlePredictions(predictions, ctx, video) {
        const persons = predictions.filter(pred => pred.class === 'person');
        const sectionWidth = video.videoWidth / optionIds.length;
        const answers = new Array(optionIds.length).fill(null).map(() => []);

        persons.forEach((person, index) => {
            const color = colors[index % colors.length];
            const [x, y, width, height] = person.bbox;
            const centerOfPerson = x + width / 2;
            const sectionIndex = Math.floor(centerOfPerson / sectionWidth);

            if (sectionIndex >= 0 && sectionIndex < optionIds.length) {
                answers[sectionIndex].push(color);
            }

            updateCanvas(person, x, y, width, height, color, ctx);
        });

        updateLabels(answers);
        updateAnswerInput(answers);
    }


    function updateLabels(answers) {
        labelsContainer.querySelectorAll('li').forEach((li, index) => {
            const colors = answers[index] || [];
            if (colors.length > 0) {
                let gradient = colors.map((color, idx, arr) => {
                    let size = 100 / arr.length;
                    return `${color} ${size * idx}%, ${color} ${size * (idx + 1)}%`;
                }).join(', ');

                li.style.background = `linear-gradient(to right, ${gradient})`;
            } else {
                // Stel de achtergrondkleur in op transparant als er geen kleuren zijn
                li.style.background = 'none';
            }
        });
    }



    function updateAnswerInput(answers) {
        const selectedOptions = answers.reduce((acc, colors, index) => {
            colors.forEach(color => {
                if (color) acc.push(optionIds[index]);
            });
            return acc;
        }, []);

        // Update het answerInput veld met de verzamelde IDs, gescheiden door komma's
        answerInput.value = selectedOptions.join(',');
    }

    function updateCanvas(person, x, y, width, height, color, ctx) {
        ctx.strokeStyle = color;
        ctx.lineWidth = 4;
        ctx.strokeRect(x, y, width, height);
        ctx.fillStyle = color;
        ctx.fillText(`Score: ${person.score.toFixed(3)} | Person`, x, y);
    }

    function updateAnswerText(personIndex, section) {
        const answerInput = document.getElementById('answerText');
        let currentValue = answerInput.value ? answerInput.value.split(',') : [];
        if (section >= 1 && section <= optionIds.length) {
            currentValue[personIndex] = optionIds[section - 1];
            answerInput.value = currentValue.join(',');
        } else {
            console.error('Section index out of bounds:', section);
        }
    }

    
    document.getElementById('QuestionForm').addEventListener('submit', (event) => {
        // Loop door alle sliders
        const sliders = document.querySelectorAll('.sliderContainer input[type="range"]');
        sliders.forEach((slider, index) => {
            // Update de verborgen inputvelden met de huidige waarde van de sliders
            updateAnswerText(index, slider.value);
        });
    });

    window.onresize = () => {
        canvas.width = video.clientWidth;
        canvas.height = video.clientHeight;
    };

    await setupCamera();
    video.play();
    await runDetection();
}); 