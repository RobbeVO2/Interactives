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
            const sectionIndex = Math.floor(centerOfPerson / sectionWidth);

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

        // Update the answerInput field with the collected IDs, separated by commas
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

    document.getElementById('QuestionForm')!.addEventListener('submit', (event) => {
        // Loop through all sliders
        const sliders = document.querySelectorAll('.sliderContainer input[type="range"]') as NodeListOf<HTMLInputElement>;
        sliders.forEach((slider, index) => {
            // Update the hidden input fields with the current value of the sliders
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
