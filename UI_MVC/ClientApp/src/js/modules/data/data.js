import Chart from 'chart.js/auto';

let charts = {};

async function loadAndDisplaySummary(questionId) {
    const canvasId = createCanvasElement(questionId);

    try {
        const response = await fetch(`/api/Data/${questionId}`);
        if (!response.ok) {
            throw new Error(`Failed to fetch data: ${response.status}`);
        }

        const summaryData = await response.json();
        if (summaryData.length === 0) {
            console.log('No data available for this question.');
            return;
        }

        // De logica voor het verwerken van de data is goed zoals het is.
        let counts = {};
        // Binnen loadAndDisplaySummary:
        summaryData.forEach(item => {
            // Eerst controleren we of de response niet null is
            if (!item.response) {
                console.log(`Skipping item with questionId ${questionId} due to null response.`);
                return; // Sla dit item over en ga verder met de volgende
            }

            let responses;
            if (item.response.includes(',')) {
                // Als er een komma is, splits de string in een array van antwoorden
                responses = item.response.split(',');
            } else {
                // Anders, maak een array met het enkele antwoord
                responses = [item.response];
            }

            responses.forEach(response => {
                counts[response] = (counts[response] || 0) + 1;
            });
        });

        const labels = Object.keys(counts);
        const data = Object.values(counts);

        // Nu hebben we onze labels en data voor de grafiek.
        console.log('Labels:', labels);
        console.log('Data:', data);

        const ctx = document.getElementById(canvasId).getContext('2d');

        if (charts[canvasId]) {
            charts[canvasId].destroy(); // Dit zorgt ervoor dat eerdere instanties van de grafiek worden verwijderd.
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

export async function loadAndDisplayAllQuestions() {
    try {
        const response = await fetch(`/api/Data/questions`);
        if (!response.ok) {
            throw new Error(`Failed to fetch data: ${response.status}`);
        }
        const questions = await response.json();

        questions.forEach(question => {
            console.log('Question:', question);
            if (question.type === 0 || question.type === 2 || question.type === 3) {
                
                const canvasId = `answersChart-${question.id}`;
                const canvasElement = document.createElement('canvas');
                
                canvasElement.id = canvasId;
                document.body.appendChild(canvasElement);
                loadAndDisplaySummary(question.id, canvasId);
            }
        });
    } catch (error) {
        console.error('Error loading the questions:', error);
    }
}

function createCanvasElement(questionId) {
    const canvasId = `answersChart-${questionId}`;
    const canvasElement = document.createElement('canvas');
    canvasElement.id = canvasId;
    canvasElement.width = 400;
    canvasElement.height = 400;
    
    const columnnDiv = document.createElement('div');
    columnnDiv.className = 'col';
    columnnDiv.appendChild(canvasElement);
    document.getElementById('chartsContainer').querySelector('.row').appendChild(columnnDiv);
    return canvasId;
}

document.addEventListener('DOMContentLoaded', loadAndDisplayAllQuestions);
