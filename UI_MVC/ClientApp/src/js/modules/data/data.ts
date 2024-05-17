import Chart from 'chart.js/auto';
import ChartDataLabels from 'chartjs-plugin-datalabels';

Chart.register(ChartDataLabels);

interface SummaryDataItem {
    response: string;
}

interface Option {
    id: string;
    text: string;
}

interface Question {
    id: string;
    content: string;
    type: number;
    options: Option[];
}

interface Subtheme {
    subtheme: string;
    questions: Question[];
}

let charts: { [key: string]: Chart<"pie", number[], string> | Chart<"bar", number[], string> } = {};

async function loadAndDisplaySummary(question: Question): Promise<void> {
    const { id: questionId, content: questionText, options } = question;
    const canvasIds = createCanvasElements(questionId, questionText, options);

    try {
        const response = await fetch(`/api/Data/${questionId}`);
        if (!response.ok) {
            throw new Error(`Failed to fetch data: ${response.status}`);
        }

        const summaryData: SummaryDataItem[] = await response.json();
        if (summaryData.length === 0) {
            console.log('No data available for this question.');
            return;
        }

        let counts: { [key: string]: number } = {};
        summaryData.forEach(item => {
            let responses = item.response ? item.response.split(',') : [];
            responses.forEach(response => {
                if (response.trim()) {
                    counts[response] = (counts[response] || 0) + 1;
                }
            });
        });

        const hasValidResponses = Object.keys(counts).length > 0;

        if (!hasValidResponses) {
            console.log('Only null or empty responses are present. Chart will not be shown.');
            return;
        }

        const labels = Object.keys(counts);
        const data = Object.values(counts);

        const pieCtx = (document.getElementById(canvasIds.pie) as HTMLCanvasElement).getContext('2d');
        if (!pieCtx) {
            throw new Error('Failed to get pie canvas context');
        }

        const barCtx = (document.getElementById(canvasIds.bar) as HTMLCanvasElement).getContext('2d');
        if (!barCtx) {
            throw new Error('Failed to get bar canvas context');
        }

        if (charts[canvasIds.pie]) {
            charts[canvasIds.pie].destroy();
        }

        if (charts[canvasIds.bar]) {
            charts[canvasIds.bar].destroy();
        }

        charts[canvasIds.pie] = new Chart(pieCtx, {
            type: 'pie',
            data: {
                labels: labels,
                datasets: [{
                    label: 'Aantal Antwoorden',
                    data: data,
                    backgroundColor: [
                        'rgba(255, 99, 132, 0.2)',
                        'rgba(54, 162, 235, 0.2)',
                        'rgba(255, 206, 86, 0.2)',
                        'rgba(75, 192, 192, 0.2)',
                        'rgba(153, 102, 255, 0.2)',
                        'rgba(255, 159, 64, 0.2)'
                    ],
                    borderColor: [
                        'rgba(255, 99, 132, 1)',
                        'rgba(54, 162, 235, 1)',
                        'rgba(255, 206, 86, 1)',
                        'rgba(75, 192, 192, 1)',
                        'rgba(153, 102, 255, 1)',
                        'rgba(255, 159, 64, 1)'
                    ],
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: {
                        position: 'top',
                    },
                    datalabels: {
                        formatter: (value, ctx) => {
                            let sum = (ctx.dataset.data as number[]).reduce((a, b) => (a || 0) + (b || 0), 0);
                            return (value * 100 / (sum || 1)).toFixed(1) + "%";
                        },
                        color: '#fff',
                    }
                }
            }
        });

        charts[canvasIds.bar] = new Chart(barCtx, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [{
                    label: 'Aantal Antwoorden',
                    data: data,
                    backgroundColor: 'rgba(75, 192, 192, 0.2)',
                    borderColor: 'rgba(75, 192, 192, 1)',
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true,
                scales: {
                    y: {
                        beginAtZero: true
                    }
                }
            }
        });

    } catch (error) {
        console.error('Error loading the data:', error);
    }
}

let loadedQuestions = new Set<string>();

export async function loadAndDisplayAllQuestions(): Promise<void> {
    try {
        const response = await fetch(`/api/Data/questions`);
        if (!response.ok) {
            throw new Error(`Failed to fetch data: ${response.status}`);
        }
        const subthemes: Subtheme[] = await response.json();

        subthemes.forEach(subtheme => {
            const subthemeContainer = createSubthemeContainer(subtheme.subtheme);

            subtheme.questions.forEach(question => {
                if (!loadedQuestions.has(question.id) && (question.type === 0 || question.type === 2 || question.type === 3)) {
                    loadedQuestions.add(question.id);
                    console.log('Loading question:', question.id, question.content);
                    loadAndDisplaySummary(question).then(() => {
                        const row = document.createElement('div');
                        row.className = 'row mb-4';
                        const pieColumn = document.getElementById(`pieColumn-${question.id}`);
                        const barColumn = document.getElementById(`barColumn-${question.id}`);
                        if (pieColumn && barColumn) {
                            row.appendChild(pieColumn);
                            row.appendChild(barColumn);
                        }
                        subthemeContainer.appendChild(row);
                    });
                }
            });
        });
    } catch (error) {
        console.error('Error loading the questions:', error);
    }
}

function createCanvasElements(questionId: string, questionText: string, options: { id: string; text: string }[]): { pie: string, bar: string } {
    const pieCanvasId = `answersChart-pie-${questionId}`;
    const barCanvasId = `answersChart-bar-${questionId}`;

    const pieColumnDiv = document.createElement('div');
    pieColumnDiv.className = 'col-md-6';
    pieColumnDiv.id = `pieColumn-${questionId}`;

    const pieCanvas = document.createElement('canvas');
    pieCanvas.id = pieCanvasId;
    pieCanvas.width = 400;
    pieCanvas.height = 400;
    pieColumnDiv.appendChild(pieCanvas);

    const textColumnDiv = document.createElement('div');
    textColumnDiv.className = 'col-md-6';
    textColumnDiv.id = `barColumn-${questionId}`;

    const questionParagraph = document.createElement('p');
    questionParagraph.textContent = questionText;
    textColumnDiv.appendChild(questionParagraph);

    const optionsList = document.createElement('ul');
    options.forEach(option => {
        const optionItem = document.createElement('li');
        optionItem.textContent = `${option.id}: ${option.text}`;
        optionsList.appendChild(optionItem);
    });
    textColumnDiv.appendChild(optionsList);

    const barCanvas = document.createElement('canvas');
    barCanvas.id = barCanvasId;
    barCanvas.width = 400;
    barCanvas.height = 200;
    textColumnDiv.appendChild(barCanvas);

    // Append the column divs to the charts container
    const chartsContainer = document.getElementById('chartsContainer');
    if (chartsContainer) {
        chartsContainer.appendChild(pieColumnDiv);
        chartsContainer.appendChild(textColumnDiv);
    } else {
        console.error('chartsContainer not found');
    }

    return { pie: pieCanvasId, bar: barCanvasId };
}

function createSubthemeContainer(subtheme: string): HTMLDivElement {
    const container = document.createElement('div');
    container.className = 'subtheme-container';

    const title = document.createElement('h2');
    title.textContent = subtheme;
    container.appendChild(title);

    const chartsContainer = document.getElementById('chartsContainer');
    if (chartsContainer) {
        chartsContainer.appendChild(container);
    } else {
        console.error('chartsContainer not found');
    }

    return container;
}

document.addEventListener('DOMContentLoaded', loadAndDisplayAllQuestions);

