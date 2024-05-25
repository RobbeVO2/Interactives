import * as cocoSsd from '@tensorflow-models/coco-ssd';
import '@tensorflow/tfjs';

document.addEventListener('DOMContentLoaded', async () => {
    const video: HTMLVideoElement = document.getElementById('cameraVideo') as HTMLVideoElement;
    const canvas: HTMLCanvasElement = document.getElementById('canvas') as HTMLCanvasElement;
    const ctx: CanvasRenderingContext2D = canvas.getContext('2d')!;
    const labelsContainer: HTMLUListElement = document.querySelector('.range-labels') as HTMLUListElement;
    const answerInput: HTMLInputElement = document.getElementById('answerText') as HTMLInputElement;
    const slidersContainer: HTMLElement = document.getElementById('slidersContainer') as HTMLElement;
    const colors: string[] = ['#FF5733', '#33FF57', '#3357FF', '#FFFF33', '#FF33FF'];
    const rangeInput = document.getElementById('rangeInput') as HTMLInputElement;

    const optionIds: string[] = Array.from(document.querySelectorAll('.range-labels li'))
        .map(li => (li as HTMLElement).dataset.optionId!);
    console.log(optionIds);

    async function setupCamera(): Promise<HTMLVideoElement> {
        if (navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
            const stream = await navigator.mediaDevices.getUserMedia({ video: true });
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

    function detectFrame(video: HTMLVideoElement, model: cocoSsd.ObjectDetection) {
        model.detect(video).then(predictions => {
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            handlePredictions(predictions, ctx, video);
            requestAnimationFrame(() => {
                detectFrame(video, model);
            });
        });
    }

    function handlePredictions(predictions: cocoSsd.DetectedObject[], ctx: CanvasRenderingContext2D, video: HTMLVideoElement) {
        const persons = predictions.filter(pred => pred.class === 'person');
        const sectionWidth = video.videoWidth / optionIds.length;
        const answers: string[][] = new Array(optionIds.length).fill(null).map(() => []);

        persons.forEach((person, index) => {
            const color = colors[index % colors.length];
            const [x, y, width, height] = person.bbox;
            const centerOfPerson = x + width / 2;
            const maxIndex = optionIds.length - 1;
            const sectionIndex = maxIndex - Math.floor(centerOfPerson / sectionWidth);

            if (sectionIndex >= 0 && sectionIndex < optionIds.length) {
                answers[sectionIndex].push(color);
            }

            updateCanvas(person, x, y, width, height, color, ctx);
        });

        updateLabels(answers);
        updateAnswerInput(answers);
    }

    function updateLabels(answers: string[][]) {
        labelsContainer.querySelectorAll('li').forEach((li, index) => {
            const colors = answers[index] || [];
            if (colors.length > 0) {
                let gradient = colors.map((color, idx, arr) => {
                    let size = 100 / arr.length;
                    return `${color} ${size * idx}%, ${color} ${size * (idx + 1)}%`;
                }).join(', ');

                (li as HTMLElement).style.background = `linear-gradient(to right, ${gradient})`;
            } else {
                // Set the background color to transparent if there are no colors
                (li as HTMLElement).style.background = 'none';
            }
        });
    }

    function updateAnswerInput(answers: string[][]) {
        const selectedOptions = answers.reduce((acc, colors, index) => {
            colors.forEach(color => {
                if (color) acc.push(optionIds[index]);
            });
            return acc;
        }, [] as string[]);

        answerInput.value = selectedOptions.join(',');
    }

    function updateCanvas(person: cocoSsd.DetectedObject, x: number, y: number, width: number, height: number, color: string, ctx: CanvasRenderingContext2D) {
        ctx.strokeStyle = color;
        ctx.lineWidth = 4;
        ctx.strokeRect(x, y, width, height);
        ctx.fillStyle = color;
        ctx.fillText(`Score: ${person.score.toFixed(3)} | Person`, x, y);
    }

    function updateAnswerText(personIndex: number, section: number) {
        let currentValue = answerInput.value ? answerInput.value.split(',') : [];
        if (section >= 1 && section <= optionIds.length) {
            currentValue[personIndex] = optionIds[section - 1];
            answerInput.value = currentValue.join(',');
        } else {
            console.error('Section index out of bounds:', section);
        }
    }

    const sheet = document.createElement('style');
    const rangeInputs = document.querySelectorAll('.range input') as NodeListOf<HTMLInputElement>;
    const prefs = ['webkit-slider-runnable-track', 'moz-range-track', 'ms-track'];

    document.body.appendChild(sheet);

    const getTrackStyle = function (el: HTMLInputElement): string {
        const curVal = parseInt(el.value);
        const val = (curVal - 1) * 16.666666667;
        let style = '';

        const rangeLabels = document.querySelectorAll('.range-labels li');
        rangeLabels.forEach(label => {
            label.classList.remove('active', 'selected');
        });

        const curLabel = document.querySelector('.range-labels li:nth-child(' + curVal + ')');
        if (curLabel) {
            curLabel.classList.add('active', 'selected');
            let prevSibling = curLabel.previousElementSibling;
            while (prevSibling) {
                if (prevSibling instanceof HTMLElement) {
                    prevSibling.classList.add('selected');
                }
                prevSibling = prevSibling.previousElementSibling;
            }
        }

        prefs.forEach(pref => {
            style += `.range {background: linear-gradient(to right, #37adbf 0%, #37adbf ${val}%, #fff ${val}%, #fff 100%)}`;
            style += `.range input::-${pref} {background: linear-gradient(to right, #37adbf 0%, #37adbf ${val}%, #b2b2b2 ${val}%, #b2b2b2 100%)}`;
        });

        return style;
    }

    rangeInputs.forEach(input => {
        input.addEventListener('input', function () {
            sheet.textContent = getTrackStyle(this as HTMLInputElement);

            // Update hidden input value
            const curVal = parseInt(this.value);
            const selectedOption = document.querySelector(`.range-labels li:nth-child(${curVal})`);
            if (selectedOption && answerInput) {
                answerInput.value = selectedOption.getAttribute('data-option-id') || '';
                console.log(`Selected option ID: ${answerInput.value}`);
            }
        });
    });

    // Change input value on label click
    const rangeLabels = document.querySelectorAll('.range-labels li');
    rangeLabels.forEach((label, index) => {
        label.addEventListener('click', function () {
            const input = document.querySelector('.range input') as HTMLInputElement;
            if (input) {
                input.value = (index + 1).toString();
                input.dispatchEvent(new Event('input'));
            }
        });
    });

    document.getElementById('QuestionForm')!.addEventListener('submit', (event) => {
        const sliders = document.querySelectorAll('.sliderContainer input[type="range"]') as NodeListOf<HTMLInputElement>;
        sliders.forEach((slider, index) => {
            updateAnswerText(index, parseInt(slider.value));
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
