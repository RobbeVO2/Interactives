import Chart from 'chart.js/auto';

interface SummaryDataItem {
    response: string;
}

interface Question {
    id: string;
    content: string;
    type: number;
}

let charts: { [key: string]: Chart<"pie", number[], string> } = {};

async function loadAndDisplaySummary(questionId: string, questionText: string): Promise<void> {
    const canvasId = createCanvasElement(questionId, questionText);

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
                loadAndDisplaySummary(question.id, question.content);
            }
        });
    } catch (error) {
        console.error('Error loading the questions:', error);
    }
}

function createCanvasElement(questionId: string, questionText: string): string {
    const canvasId = `answersChart-${questionId}`;

    // Create the column div to hold the canvas and the question text
    const columnDiv = document.createElement('div');
    columnDiv.className = 'col';

    // Create the canvas element for the chart
    const canvas = document.createElement('canvas');
    canvas.id = canvasId;
    canvas.width = 400;
    canvas.height = 400;
    columnDiv.appendChild(canvas);

    // Create a paragraph element to hold the question text
    const questionParagraph = document.createElement('p');
    questionParagraph.textContent = questionText;
    columnDiv.appendChild(questionParagraph);

    // Append the column div to the charts container
    const chartsContainer = document.getElementById('chartsContainer');
    if (chartsContainer) {
        chartsContainer.appendChild(columnDiv);
    } else {
        console.error('chartsContainer not found');
    }

    return canvasId;
}

document.addEventListener('DOMContentLoaded', loadAndDisplayAllQuestions);
