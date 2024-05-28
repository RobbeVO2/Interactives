// Ensure these functions are defined in your module
export async function fetchAndDisplayImage(fileName: string, imageElement: HTMLImageElement, cardElement: HTMLElement): Promise<void> {
    try {
        const response = await fetch(`/api/files/${fileName}`);
        if (response.ok) {
            const blob = await response.blob();
            const imageUrl = URL.createObjectURL(blob);
            imageElement.src = imageUrl;
            console.log(`Image URL: ${imageUrl}`);

            // Return a promise that resolves when the image has loaded
            await new Promise<void>((resolve, reject) => {
                imageElement.onload = () => {
                    fitImageToCard(imageElement, cardElement);
                    resolve();
                };
                imageElement.onerror = () => reject(new Error("Image failed to load"));
            });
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

export async function ScaleCardsToBiggest(cards: NodeListOf<HTMLElement> | HTMLElement[]) {
    let maxHeight = 0;

    if (cards) {
        // Find the maximum height
        cards.forEach(card => {
            let cardHeight = card.offsetHeight;
            console.log(`Card height: ${cardHeight}px`); // Debug: log card height
            if (cardHeight > maxHeight) {
                maxHeight = cardHeight;
            }
        });

        console.log(`Max height: ${maxHeight}px`); // Debug: log max height

        // Set all cards to the maximum height
        cards.forEach(card => {
            card.style.height = `${maxHeight}px`;
            console.log(`Set card height: ${card.style.height}`); // Debug: log applied height
        });
    }
}

// Main script
document.addEventListener("DOMContentLoaded", async () => {
    const hiddenFileNameElements = document.querySelectorAll<HTMLInputElement>("input.projectImageFileName");
    let cards: NodeListOf<HTMLElement> | null = null;

    if (hiddenFileNameElements) {
        const imageLoadPromises: Promise<void>[] = [];

        hiddenFileNameElements.forEach(hiddenFileNameElement => {
            const fileName = hiddenFileNameElement.value;
            const cardElement = hiddenFileNameElement.closest<HTMLElement>(".card");
            const imageElement = cardElement?.querySelector<HTMLImageElement>("img.projectImage");

            if (fileName && imageElement && cardElement) {
                imageLoadPromises.push(fetchAndDisplayImage(fileName, imageElement, cardElement));
            } else {
                console.warn("Missing elements for project image display.");
            }
        });

        // Wait for all image load promises to complete
        await Promise.all(imageLoadPromises);
        cards = document.querySelectorAll('.card') as NodeListOf<HTMLElement>;
    }

    if (cards) {
        await new Promise(resolve => setTimeout(resolve, 5000));
        await ScaleCardsToBiggest(cards);
    }
});
