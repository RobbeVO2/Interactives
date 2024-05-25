document.addEventListener("DOMContentLoaded", async () => {
    const hiddenFileNameElements = document.querySelectorAll<HTMLInputElement>("input.projectImageFileName");

    hiddenFileNameElements.forEach(async (hiddenFileNameElement) => {
        const fileName = hiddenFileNameElement.value;
        const cardElement = hiddenFileNameElement.closest<HTMLElement>(".card");
        const imageElement = cardElement?.querySelector<HTMLImageElement>("img.projectImage");

        if (fileName && imageElement && cardElement) {
            await fetchAndDisplayImage(fileName, imageElement, cardElement);
        } else {
            console.warn("Missing elements for project image display.");
        }
    });
});

export async function fetchAndDisplayImage(fileName: string, imageElement: HTMLImageElement, cardElement: HTMLElement): Promise<void> {
    try {
        const response = await fetch(`/api/files/${fileName}`);
        if (response.ok) {
            const blob = await response.blob();
            const imageUrl = URL.createObjectURL(blob);
            imageElement.src = imageUrl;
            console.log(`Image URL: ${imageUrl}`);
            fitImageToCard(imageElement, cardElement);
        } else {
            console.error(`Failed to fetch image: ${response.status} ${response.statusText}`);
        }
    } catch (error) {
        console.error("Error fetching image:", error);
    }
}

export function fitImageToCard(imageElement: HTMLImageElement, cardElement: HTMLElement): void {
    const cardWidth = cardElement.clientWidth;
    const cardHeight = cardElement.clientHeight;

    imageElement.style.maxWidth = `${cardWidth - 20}px`; // Adjust width to fit within the card with some padding
    imageElement.style.maxHeight = `${cardHeight - 20}px`; // Adjust height to be slightly less than card height
}
