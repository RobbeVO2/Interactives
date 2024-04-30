import * as cocoSsd from '@tensorflow-models/coco-ssd';
import '@tensorflow/tfjs';

document.addEventListener('DOMContentLoaded', async () => {
    const video = document.getElementById('cameraVideo');
    const canvas = document.getElementById('canvas');
    const ctx = canvas.getContext('2d');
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
            // Wis de canvas voordat u nieuwe frames tekent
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

        persons.forEach((person, index) => {
            const color = colors[index % colors.length];
            const [x, y, width, height] = person.bbox;
            const section = calculateSection(x, video.videoWidth);
            if (person.class === 'person') {
                updateSliderThumb(person, colors[index % colors.length], index);
            }

            updateAnswerText(index, section);
            highlightSelectedOption(section);
            renderPerson(person, x, y, width, height, color, ctx);
        });
    }

    function highlightSelectedOption(section) {
        const options = document.querySelectorAll('.range-labels li');
        options.forEach((option, index) => {
            if (index === section - 1) {
                option.classList.add('selected');
            } else {
                option.classList.remove('selected');
            }
        });
    }

    function renderPerson(person, x, y, width, height, color, ctx) {
        ctx.strokeStyle = color;
        ctx.lineWidth = 4;
        ctx.strokeRect(x, y, width, height);
        ctx.fillStyle = color;
        ctx.fillText(`Score: ${person.score.toFixed(3)} | Person`, x, y);
    }

    function calculateSection(x, videoWidth) {
        const sectionWidth = videoWidth / optionIds.length;
        const section = Math.floor(x / sectionWidth);
        return Math.max(1, Math.min(section + 1, optionIds.length)); 
    }



    function createSliderForPerson(personIndex) {
        // Voegt een unieke slider toe voor elke persoon
        const sliderContainer = document.createElement('div');
        sliderContainer.classList.add('slider-container');
        sliderContainer.id = `slider-container-${personIndex}`;

        const slider = document.createElement('input');
        slider.type = 'range';
        slider.min = 1;
        slider.max = optionIds.length;
        slider.value = 1;
        slider.id = `rangeInput-${personIndex}`;

        const label = document.createElement('label');
        label.innerHTML = `Person ${personIndex + 1}`;
        label.htmlFor = `rangeInput-${personIndex}`;

        sliderContainer.appendChild(label);
        sliderContainer.appendChild(slider);
        slidersContainer.appendChild(sliderContainer);

        slider.addEventListener('input', () => {
            const section = parseInt(slider.value, 10);
            updateAnswerText(personIndex, section);
        });
    }

    function updateSliderThumb(person, color, index) {
        let slider = document.getElementById(`rangeInput-${index}`);
        if (!slider) {
            createSliderForPerson(index);
            slider = document.getElementById(`rangeInput-${index}`);
        }
        const sliderRect = slider.getBoundingClientRect();
        const positionPercent = ((person.bbox[0] + (person.bbox[2] / 2) - sliderRect.left) / sliderRect.width) * 100;

        let thumb = document.getElementById(`thumb-${index}`);
        if (!thumb) {
            thumb = document.createElement('div');
            thumb.id = `thumb-${index}`;
            thumb.className = 'slider-thumb';
            thumb.style.position = 'absolute';
            thumb.style.left = `${positionPercent}%`;
            thumb.style.top = '50%';
            thumb.style.transform = 'translateX(-50%) translateY(-50%)';
            thumb.style.width = '20px';
            thumb.style.height = '20px';
            thumb.style.backgroundColor = color;
            thumb.style.borderRadius = '50%';
            slider.appendChild(thumb);
        } else {
            thumb.style.left = `${positionPercent}%`;
        }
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

    window.addEventListener('resize', () => {
        canvas.width = video.videoWidth;
        canvas.height = video.videoHeight;
    });

    await setupCamera();
    video.play();
    await runDetection();
}); 