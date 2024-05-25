document.addEventListener("DOMContentLoaded", async () => {
    const imageElement = document.getElementById("question-image") as HTMLImageElement | null;
    const questionIdElement = document.getElementById("questionId") as HTMLInputElement | null;

    if (!questionIdElement) {
        console.error("Question ID not found in the document.");
        return;
    }

    const questionId = questionIdElement.value;
    
    if (imageElement) {
        try {
            const response = await fetch(`/api/files/question/${questionId}`);
            if (response.ok) {
                const data = await response.json() as { fileName: string };
                const fileName = data.fileName;
                imageElement.src = `/api/files/${fileName}`;
            } else {
                console.error("Failed to retrieve image.");
            }
        } catch (error) {
            console.error("Error:", error);
        }
    }
});
