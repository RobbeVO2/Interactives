import Chart from 'chart.js/auto';
import ChartDataLabels from 'chartjs-plugin-datalabels';

Chart.register(ChartDataLabels);

interface SummaryDataItem {
    response: string;
}

interface Question {
    id: string;
    content: string;
    type: number;
    options: { id: string; text: string }[];
    subtheme: { title: string } | null;
}

let charts: { [key: string]: Chart<"pie", number[], string> } = {};

async function loadAndDisplaySummary(question: Question): Promise<void> {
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
                if (response.trim()) { // Filter out empty strings
                    counts[response] = (counts[response] || 0) + 1;
                }
            });
        });

        // Check if there are any valid responses
        const hasValidResponses = Object.keys(counts).length > 0;

        if (!hasValidResponses) {
            console.log('Only null or empty responses are present. Chart will not be shown.');
            return;
        }

        const labels = Object.keys(counts);
        const data = Object.values(counts);

        const ctx = (document.getElementById(canvasId) as HTMLCanvasElement).getContext('2d');
        if (!ctx) {
            throw new Error('Failed to get canvas context');
        }

        if (charts[canvasId]) {
            charts[canvasId].destroy();
        }

        charts[canvasId] = new Chart(ctx, {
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
                        formatter: (value: number, context: any) => {
                            const data = context.chart.data.datasets[0].data;
                            const total = data.reduce((acc: number, val: number) => acc + val, 0);
                            const percentage = (value / total * 100).toFixed(1);
                            return `${percentage}%`;
                        },
                        color: '#000',
                        anchor: 'end',
                        align: 'start',
                        offset: -10,
                        borderWidth: 2,
                        borderColor: '#fff',
                        borderRadius: 25,
                        backgroundColor: (context: any) => context.dataset.backgroundColor,
                        font: {
                            weight: 'bold',
                            size: 10
                        }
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
        const questions: Question[] = await response.json();

        questions.forEach(question => {
            if (!loadedQuestions.has(question.id) && (question.type === 0 || question.type === 2 || question.type === 3)) {
                loadedQuestions.add(question.id);
                console.log('Loading question:', question.id, question.content);
                loadAndDisplaySummary(question);
            }
        });
    } catch (error) {
        console.error('Error loading the questions:', error);
    }
}

function createCanvasElement(questionId: string, questionText: string, options: { id: string; text: string }[]): string {
    const canvasId = `answersChart-${questionId}`;

    // Create the row div to hold the canvas and the question options
    const rowDiv = document.createElement('div');
    rowDiv.className = 'row mb-4';

    // Create the column div for the canvas
    const canvasColumnDiv = document.createElement('div');
    canvasColumnDiv.className = 'col-md-6'; // Half of the page

    // Create the canvas element for the chart
    const canvas = document.createElement('canvas');
    canvas.id = canvasId;
    canvas.width = 400;
    canvas.height = 400;
    canvasColumnDiv.appendChild(canvas);

    // Create the column div for the question text and options
    const textColumnDiv = document.createElement('div');
    textColumnDiv.className = 'col-md-6'; // Half of the page

    // Create a paragraph element to hold the question text
    const questionParagraph = document.createElement('p');
    questionParagraph.textContent = questionText;
    textColumnDiv.appendChild(questionParagraph);

    // Create a list to hold the options
    const optionsList = document.createElement('ul');
    options.forEach(option => {
        const optionItem = document.createElement('li');
        optionItem.textContent = `${option.id}: ${option.text}`;
        optionsList.appendChild(optionItem);
    });
    textColumnDiv.appendChild(optionsList);

    // Append the column divs to the row div
    rowDiv.appendChild(canvasColumnDiv);
    rowDiv.appendChild(textColumnDiv);

    // Append the row div to the charts container
    const chartsContainer = document.getElementById('chartsContainer');
    if (chartsContainer) {
        chartsContainer.appendChild(rowDiv);
    } else {
        console.error('chartsContainer not found');
    }

    return canvasId;
}

document.addEventListener('DOMContentLoaded', loadAndDisplayAllQuestions);
