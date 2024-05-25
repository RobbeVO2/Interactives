import {fetchAndDisplayImage} from "./loadProjectImage"

document.addEventListener("DOMContentLoaded", () => {
    const hiddenFileNameElements = document.querySelectorAll<HTMLInputElement>("input.subthemeImageFileName");

    hiddenFileNameElements.forEach(async (hiddenFileNameElement) => {
        const fileName = hiddenFileNameElement.value;
        const cardElement = hiddenFileNameElement.closest<HTMLElement>(".card");
        const imageElement = cardElement?.querySelector<HTMLImageElement>("img.subthemeImage");

        if (fileName && imageElement && cardElement) {
            await fetchAndDisplayImage(fileName, imageElement, cardElement);
        } else {
            console.warn("Missing elements for subtheme image display.");
        }
    });
});