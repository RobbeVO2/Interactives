import Chart from 'chart.js/auto';
import ChartDataLabels from 'chartjs-plugin-datalabels';

Chart.register(ChartDataLabels);

interface SummaryDataItem {
    response: string;
}
interface Answer {
    content: string;
    question: Question;
}
interface Option {
    id: string;
    text: string;
}
interface SubthemeUsage {
    subtheme: string;
    usage: number;
}

interface FlowUsage {
    flow: string;
    subtheme: string;
    usage: number;
}

interface Question {
    id: string;
    content: string;
    type: number;
    options: Option[];
    answers: Answer[];
}

interface Subtheme {
    subtheme: string;
    questions: Question[];
}

let charts: { [key: string]: Chart<"bar", number[], string> } = {};

async function loadAndDisplaySummary(question: Question, subthemeContainer: HTMLDivElement): Promise<void> {
    const { id: questionId, content: questionText, options } = question;
    const optionMap = options.reduce((map, option) => {
        map[option.id] = option.text;
        return map;
    }, {} as { [key: string]: string });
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
                    const optionText = optionMap[response];
                    if (optionText) {
                        counts[optionText] = (counts[optionText] || 0) + 1;
                    }
                }
            });
        });

        const hasValidResponses = Object.keys(counts).length > 0;

        if (!hasValidResponses) {
            console.log('Only null or empty responses are present. Chart will not be shown.');
            return;
        }
        const canvasId = createCanvasElement(questionId, questionText, options);


        const labels = options.map(option => option.text);
        const data = labels.map(label => counts[label] || 0);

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
async function loadAndDisplayDashboardData(): Promise<void> {
    try {
        console.log('Loading dashboard data...');
        const response = await fetch(`/api/Data/dashboard`);
        if (!response.ok) {
            throw new Error(`Failed to fetch data: ${response.status}`);
        }
        console.log(response);
        const dashboardData = await response.json();

        const totalAnswersElement = document.getElementById('total-answers');
        if (totalAnswersElement) {
            totalAnswersElement.textContent = `Total Answers: ${dashboardData.answeredQuestions}`;
        }

        const totalFlowsElement = document.getElementById('total-flows');
        if (totalFlowsElement) {
            totalFlowsElement.textContent = `Total Flows: ${dashboardData.flows}`;
        }

        const totalSubthemesElement = document.getElementById('total-subthemes');
        if (totalSubthemesElement) {
            totalSubthemesElement.textContent = `Total Subthemes: ${dashboardData.subthemes}`;
        }

    } catch (error) {
        console.error('Error loading the dashboard data:', error);
    }
}

async function loadAndDisplaySubthemeUsage(): Promise<void> {
    try {
        console.log('Loading subtheme usage data...');
        const response = await fetch(`/api/Data/subthemes`);
        if (!response.ok) {
            throw new Error(`Failed to fetch data: ${response.status}`);
        }
        console.log("subthemes: ", response);

        const subthemeUsage: SubthemeUsage[] = await response.json();
        console.log("subthemeUsage: ", subthemeUsage);
        const labels = subthemeUsage.map((subtheme: SubthemeUsage) => subtheme.subtheme);
        const data = subthemeUsage.map((subtheme: SubthemeUsage) => subtheme.usage);

        const backgroundColors = ['red', 'blue', 'green', 'yellow', 'purple'];
        const canvasId = 'subthemeUsageChart';
        const canvasElement = document.getElementById(canvasId) as HTMLCanvasElement;
        if (!canvasElement) {
            throw new Error(`Canvas element with id ${canvasId} not found`);
        }

        const ctx = canvasElement.getContext('2d');
        if (!ctx) {
            throw new Error('Failed to get canvas context');
        }

        new Chart(ctx, {
            type: 'polarArea',
            data: {
                labels: labels,
                datasets: [{
                    label: 'Subtheme Usage',
                    data: data,
                    backgroundColor: backgroundColors,
                    borderColor: 'rgba(75, 192, 192, 1)',
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true,
                scales: {
                    r: {
                        beginAtZero: true
                    }
                }
            }
        });
    } catch (error) {
        console.error('Error loading the subtheme usage data:', error);
    }
}

async function loadAndDisplayFlowUsage(): Promise<void> {
    try {
        console.log('Loading flow usage data...');
        const response = await fetch(`/api/Data/flows`);
        if (!response.ok) {
            throw new Error(`Failed to fetch data: ${response.status}`);
        }
        console.log("flows: ", response);

        const flowUsage: FlowUsage[] = await response.json();
        console.log("flowUsage: ", flowUsage);

        const groupedFlowUsage = flowUsage.reduce((acc: any, curr: FlowUsage) => {
            if (acc[curr.flow]) {
                acc[curr.flow] += curr.usage;
            } else {
                acc[curr.flow] = curr.usage;
            }
            return acc;
        }, {});

        const labels = Object.keys(groupedFlowUsage);
        const data = Object.values(groupedFlowUsage);

        const backgroundColors = ['red', 'blue', 'green', 'yellow', 'purple'];

        const canvasId = 'flowUsageChart';
        const canvasElement = document.getElementById(canvasId) as HTMLCanvasElement;
        if (!canvasElement) {
            throw new Error(`Canvas element with id ${canvasId} not found`);
        }

        const ctx = canvasElement.getContext('2d');
        if (!ctx) {
            throw new Error('Failed to get canvas context');
        }

        new Chart(ctx, {
            type: 'polarArea',
            data: {
                labels: labels,
                datasets: [{
                    label: 'Flow Usage',
                    data: data,
                    backgroundColor: backgroundColors,
                    borderColor: 'rgba(75, 192, 192, 1)',
                    borderWidth: 1
                }]
            },
            options: {
                responsive: true,
                scales: {
                    r: {
                        beginAtZero: true
                    }
                }
            }
        });
    } catch (error) {
        console.error('Error loading the flow usage data:', error);
    }
}

export async function loadAndDisplayAllQuestions(): Promise<void> {
    try {
        const response = await fetch(`/api/Data/questions`);
        if (!response.ok) {
            if (response.status === 404) {
                console.log('No multiplechoice, range, or singlechoice questions found.');
                return;
            }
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

    const questionParagraph = document.createElement('h6');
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
    let container = document.getElementById(`subthemeContainer-${subtheme}`);
    if (container) {
        return container as HTMLDivElement;
    }

    container = document.createElement('div');
    container.id = `subthemeContainer-${subtheme}`;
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

    return container as HTMLDivElement;
}

function convertToCSV(data: any[]): string {
    const array = [Object.keys(data[0])].concat(data);

    return array.map(row => {
        return Object.values(row).map(value => {
            value = value.replace(/"/g, '""');
            return /[,"\r\n]/.test(value) ? `"${value}"` : value;
        }).join(',');
    }).join('\r\n');
}

async function exportDataToCSV() {
    const questionsResponse = await fetch(`/api/Data/questions`);
    const questionsData: Subtheme[] = await questionsResponse.json();

    const dashboardResponse = await fetch(`/api/Data/dashboard`);
    const dashboardData = await dashboardResponse.json();

    const subthemesResponse = await fetch(`/api/Data/subthemes`);
    const subthemesData: SubthemeUsage[] = await subthemesResponse.json();

    const flowsResponse = await fetch(`/api/Data/flows`);
    const flowsData: FlowUsage[] = await flowsResponse.json();

    let data = [];

    questionsData.forEach(subtheme => {
        subtheme.questions.forEach(question => {
            data.push({
                Subtheme: subtheme.subtheme,
                Question: question.content,
                Type: question.type,
                Options: question.options.map(option => option.text).join('|'),
                Answers: question.answers.map(answer => answer.content).join('|')
            });
        });
    });

    data.push({
        Subtheme: 'Dashboard Data',
        Question: '',
        Type: '',
        Options: '',
        Answers: `Total Answers: ${dashboardData.answeredQuestions}, Total Flows: ${dashboardData.flows}, Total Subthemes: ${dashboardData.subthemes}`
    });

    subthemesData.forEach(subtheme => {
        data.push({
            Subtheme: subtheme.subtheme,
            Question: '',
            Type: '',
            Options: '',
            Answers: `Usage: ${subtheme.usage}`
        });
    });

    flowsData.forEach(flow => {
        data.push({
            Subtheme: 'Flow Data',
            Question: '',
            Type: '',
            Options: '',
            Answers: `Flow: ${flow.flow}, Subtheme: ${flow.subtheme}, Usage: ${flow.usage}`
        });
    });

    const csvData = convertToCSV(data);
    const blob = new Blob([csvData], { type: 'text/csv;charset=utf-8;' });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.setAttribute('download', 'exported_data.csv');
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
}

document.addEventListener('DOMContentLoaded', () => {

    const exportButton = document.getElementById('exportButton');
    if (exportButton) {
        exportButton.addEventListener('click', exportDataToCSV);
    }

    loadAndDisplayAllQuestions().catch(error => {
        console.error('Error in loadAndDisplayAllQuestions:', error);
    });
    loadAndDisplayDashboardData().catch(error => {
        console.error('Error in loadAndDisplayDashboardData:', error);
    });
    loadAndDisplayFlowUsage().catch(error => {
        console.error('Error in loadAndDisplayFlowUsage:', error);
    });
    loadAndDisplaySubthemeUsage().catch(error => {
        console.error('Error in loadAndDisplaySubthemeUsage:', error);
    });
    
});
