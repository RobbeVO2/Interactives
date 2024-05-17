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

let charts: { [key: string]: Chart<"bar", number[], string> } = {};

async function loadAndDisplaySummary(question: Question, subthemeContainer: HTMLDivElement): Promise<void> {
    const { id: questionId, content: questionText, options } = question;
    const canvasId = createCanvasElement(questionId, questionText, options);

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

        const canvasElement = document.getElementById(canvasId) as HTMLCanvasElement;
        if (!canvasElement) {
            throw new Error(`Canvas element with id ${canvasId} not found`);
        }

        const ctx = canvasElement.getContext('2d');
        if (!ctx) {
            throw new Error('Failed to get bar canvas context');
        }

        if (charts[canvasId]) {
            charts[canvasId].destroy();
        }

        charts[canvasId] = new Chart(ctx, {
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
                indexAxis: 'y', 
                responsive: true,
                scales: {
                    x: {
                        beginAtZero: true
                    }
                },
                plugins: {
                    legend: {
                        display: false,
                    },
                    datalabels: {
                        anchor: 'end',
                        align: 'end',
                        formatter: (value, ctx) => {
                            let sum = (ctx.dataset.data as number[]).reduce((a, b) => (a || 0) + (b || 0), 0);
                            return (value * 100 / (sum || 1)).toFixed(1) + "%";
                        },
                        color: '#000',
                    },
                    tooltip: {
                        callbacks: {
                            title: function(tooltipItems) {
                                const index = tooltipItems[0].dataIndex;
                                return options[index] ? options[index].text : '';
                            }
                        }
                    }
                }
            }
        });

        const barColumn = document.getElementById(`barColumn-${question.id}`);
        if (barColumn) {
            subthemeContainer.appendChild(barColumn);
        }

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
            const validQuestions = subtheme.questions.filter(question => question.type === 0 || question.type === 2 || question.type === 3);
            if (validQuestions.length > 0) {
                const subthemeContainer = createSubthemeContainer(subtheme.subtheme);

                validQuestions.forEach(question => {
                    if (!loadedQuestions.has(question.id)) {
                        loadedQuestions.add(question.id);
                        console.log('Loading question:', question.id, question.content);
                        loadAndDisplaySummary(question, subthemeContainer);
                    }
                });
            }
        });
    } catch (error) {
        console.error('Error loading the questions:', error);
    }
}

function createCanvasElement(questionId: string, questionText: string, options: { id: string; text: string }[]): string {
    const barCanvasId = `answersChart-bar-${questionId}`;

    const containerDiv = document.createElement('div');
    containerDiv.className = 'chart-container';
    containerDiv.style.width = '500px';

    const questionParagraph = document.createElement('p');
    questionParagraph.textContent = questionText;
    containerDiv.appendChild(questionParagraph);

    const barCanvas = document.createElement('canvas');
    barCanvas.id = barCanvasId;
    barCanvas.width = 300;
    barCanvas.height = 150;
    containerDiv.appendChild(barCanvas);

    containerDiv.id = `barColumn-${questionId}`;

    const chartsContainer = document.getElementById('chartsContainer');
    if (chartsContainer) {
        chartsContainer.appendChild(containerDiv);
    } else {
        console.error('chartsContainer not found');
    }

    return barCanvasId;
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
