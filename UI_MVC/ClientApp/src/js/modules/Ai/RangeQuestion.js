import * as cocoSsd from '@tensorflow-models/coco-ssd';
import '@tensorflow/tfjs';

document.addEventListener('DOMContentLoaded', async () => {
    const video = document.getElementById('cameraVideo');
    const canvas = document.getElementById('canvas');
    const ctx = canvas.getContext('2d');
    const slidersContainer = document.getElementById('slidersContainer');
    const colors = ['#FF5733', '#33FF57', '#3357FF', '#FFFF33', '#FF33FF'];


    // Zorg ervoor dat deze correct wordt geïnitialiseerd
    const optionIds = ['1', '2', '3', '4', '5']; // Voorbeeld IDs van je opties

    async function setupCamera() {
        if (navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
            const stream = await navigator.mediaDevices.getUserMedia({video: true});
            video.srcObject = stream;
            return new Promise((resolve) => {
                video.onloadedmetadata = () => {
                    resolve(video);
                };
            });
        }
        throw new Error('Webcam not available');
    }
    function updateAnswerText(personIndex, section) {
        const answerInput = document.getElementById(`answerText-${personIndex}`);
        const selectedOptionId = optionIds[section - 1];
        if (answerInput) {
            answerInput.value = selectedOptionId;
        }
    }

    async function runDetection() {
        const model = await cocoSsd.load();
        detectFrame(video, model);
    }

    function detectFrame(video, model) {
        model.detect(video).then(predictions => {
            handlePredictions(predictions, ctx, video);
            requestAnimationFrame(() => {
                detectFrame(video, model);
            });
        });
    }

    function handlePredictions(predictions, ctx, video) {
        const persons = predictions.filter(pred => pred.class === 'person');
        updateSliders(persons, video);
        renderPredictions(predictions, ctx, video);
    }

    function updateSliders(persons, video) {
        const numOptions = optionIds.length;
        const sectionWidth = video.videoWidth / numOptions;

        persons.forEach((person, index) => {
            let slider = document.getElementById(`rangeInput-${index}`);
            if (!slider) {
                createSliderForPerson(index);
                slider = document.getElementById(`rangeInput-${index}`);
            }

            // Bepaal sectie gebaseerd op de x positie van de persoon
            const section = Math.floor(person.bbox[0] / sectionWidth) + 1;
            slider.value = section;
        });

        // Verwijder overbodige sliders
        while (slidersContainer.children.length > persons.length) {
            slidersContainer.removeChild(slidersContainer.lastChild);
        }
    }

    function createSliderForPerson(personIndex) {
        const sliderContainer = document.createElement('div');
        sliderContainer.classList.add('sliderContainer');

        const slider = document.createElement('input');
        slider.type = 'range';
        slider.min = 1;
        slider.max = optionIds.length;
        slider.value = 1;
        slider.id = `rangeInput-${personIndex}`;

        const label = document.createElement('label');
        label.innerHTML = `Person ${personIndex + 1}`;
        label.htmlFor = slider.id;

        sliderContainer.appendChild(label);
        sliderContainer.appendChild(slider);
        slidersContainer.appendChild(sliderContainer);

        // Voeg event listeners toe voor deze slider
        slider.addEventListener('input', () => {
            updatePersonAnswer(personIndex, slider.value);
            updateAnswerText(personIndex, slider.value);
        });
    }

    function updateSliderThumb(x, width, videoWidth, color, index) {
        const positionPercent = ((x + width / 2) / videoWidth) * 100;
        const sliderThumb = document.getElementById(`thumb-${index}`);

        if (!sliderThumb) {
            const newThumb = document.createElement('div');
            newThumb.id = `thumb-${index}`;
            newThumb.style.position = 'absolute';
            newThumb.style.left = `${positionPercent}%`;
            newThumb.style.top = '50%';
            newThumb.style.transform = 'translateX(-50%) translateY(-50%)';
            newThumb.style.width = '20px';
            newThumb.style.height = '20px';
            newThumb.style.backgroundColor = color;
            newThumb.style.borderRadius = '50%';
            rangeInput.parentElement.appendChild(newThumb);
        } else {
            sliderThumb.style.left = `${positionPercent}%`;
        }
    }

    function renderPredictions(predictions, ctx, video) {
        const numOptions = rangeInput.max;
        const sectionWidth = video.videoWidth / numOptions;
        const people = predictions.filter(pred => pred.class === 'person');

        // Update canvas dimensions to match video
        if (canvas.width !== video.videoWidth || canvas.height !== video.videoHeight) {
            canvas.width = video.videoWidth;
            canvas.height = video.videoHeight;
        }

        ctx.clearRect(0, 0, canvas.width, canvas.height);

        people.forEach((person, index) => {
            const [x, y, width, height] = person.bbox;
            const color = colors[index % colors.length]; // Loop through colors

            // Draw the bounding box
            ctx.strokeStyle = color;
            ctx.lineWidth = 4;
            ctx.strokeRect(x, y, width, height);

            // Draw the label background
            ctx.fillStyle = color;
            ctx.fillText(`${person.score.toFixed(3)} | ${person.class}`, x, y);

            // Update slider thumb for each person
            updateSliderThumb(x, width, video.videoWidth, color, index);
        });
    }


    await setupCamera();
    video.play();
    await runDetection();
});