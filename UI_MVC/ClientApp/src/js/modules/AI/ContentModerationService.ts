import {GoogleGenerativeAI} from "@google/generative-ai";

async function getKey() {
    const response = await fetch(`/api/Questions/key`);
    return await response.text();
}

let genAI: GoogleGenerativeAI;

async function initialize() {
    const key = await getKey();
    genAI = new GoogleGenerativeAI(key);
}

async function run(event: Event) {
    event.preventDefault();
    if (!genAI) {
        await initialize();
    }
    const model = genAI.getGenerativeModel({model: "gemini-pro"});
    let textvak = document.getElementById('answerText') as HTMLInputElement;
    let isAppropriate = true;
    let controleer = textvak.value;

    console.log(controleer);

    const prompt = "Je moet controleren of de volgende tekst scheldwoorden bevat: " + controleer + ". Antwoord alleen met 'goed' als de inhoud geschikt is, en met 'slecht' als er ongepaste woorden aanwezig zijn. Geef geen verdere uitleg of commentaar.";

    try {
        const result = await model.generateContent(prompt);
        const response = result.response;
        const text = response.text();
        console.log(text);
        if (text.toLowerCase().includes("slecht")) {
            isAppropriate = false;
        } else if (text.toLowerCase().includes("goed")) {
            isAppropriate = true;
        }

        if (isAppropriate) {
            const form = document.getElementById('openQuestionForm') as HTMLFormElement;
            form.submit();
        } else {
            alert("De ingevoerde tekst is niet geschikt. Probeer het opnieuw.");
        }
    } catch (error) {
        isAppropriate = false;
        console.error("Slecht");
        alert("De ingevoerde tekst is niet geschikt. Probeer het opnieuw.");
    }


}

let checkButton = document.getElementById('SubmitQuestionButton');
if (checkButton) {
    checkButton.addEventListener('click', run);
} else {
    console.error('CheckContentButton not found');
}