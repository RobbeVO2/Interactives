import { fetchAndDisplayImage, ScaleCardsToBiggest } from "./loadProjectImage";

document.addEventListener("DOMContentLoaded", async () => {
    const hiddenFileNameElements = document.querySelectorAll<HTMLInputElement>("input.subthemeImageFileName");
    let cards: NodeListOf<HTMLElement> | null = null;

    if (hiddenFileNameElements) {
        const imageLoadPromises: Promise<void>[] = [];
        const hiddenFileNameArray = Array.from(hiddenFileNameElements);

        for (const hiddenFileNameElement of hiddenFileNameArray) {
            const fileName = hiddenFileNameElement.value;
            const cardElement = hiddenFileNameElement.closest<HTMLElement>(".card");
            const imageElement = cardElement?.querySelector<HTMLImageElement>("img.subthemeImage");

            if (fileName && imageElement && cardElement) {
                imageLoadPromises.push(fetchAndDisplayImage(fileName, imageElement, cardElement));
            } else {
                console.warn("Missing elements for project image display.");
            }
        }

        // Wait for all image load promises to complete
        await Promise.all(imageLoadPromises);
        await new Promise(resolve => setTimeout(resolve, 5000));
        cards = document.querySelectorAll('.card') as NodeListOf<HTMLElement>;
    }

    if (cards) {
        await ScaleCardsToBiggest(cards);
    }
});
