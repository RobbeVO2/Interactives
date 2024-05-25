import {fetchAndDisplayImage} from "./loadProjectImage";

document.addEventListener("DOMContentLoaded", async () => {
    const hiddenFileNameElements = document.querySelectorAll<HTMLInputElement>("input.flowImageFileName");

    hiddenFileNameElements.forEach(async (hiddenFileNameElement) => {
        const fileName = hiddenFileNameElement.value;
        const cardElement = hiddenFileNameElement.closest<HTMLElement>(".card");
        const imageElement = cardElement?.querySelector<HTMLImageElement>("img.flowImage");

        if (fileName && imageElement && cardElement) {
            await fetchAndDisplayImage(fileName, imageElement, cardElement);
        } else {
            console.warn("Missing elements for flow image display.");
        }
    });
});