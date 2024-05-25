import {imag} from "@tensorflow/tfjs";

document.addEventListener("DOMContentLoaded", () => {
    const hiddenFileNameElement = document.getElementById("companyLogoFileName") as HTMLInputElement;
    const imageElement = document.getElementById("logo-image") as HTMLImageElement;

    async function fetchAndDisplayImage(fileName: string): Promise<void> {
        try {
            const response = await fetch(`/api/files/${fileName}`);
            if (response.ok && imageElement) {
                const blob = await response.blob();
                const imageUrl = URL.createObjectURL(blob);
                imageElement.src = imageUrl;
                console.log(`Image URL: ${imageUrl}`);
                fitImageToContainer();
            } else {
                console.error(`Failed to fetch image: ${response.status} ${response.statusText}`);
            }
        } catch (error) {
            console.error("Error fetching image:", error);
        }
    }

    function fitImageToContainer(): void {
        const maxWidth = 100; // Set max width to 50px
        const maxHeight = 100; // Set max height to 50px

        imageElement.style.width = `${maxWidth}px`;
        imageElement.style.height = `${maxHeight}px`;
    }

    if (hiddenFileNameElement) {
        const fileName = hiddenFileNameElement.value;
        if (fileName) {
            fetchAndDisplayImage(fileName);
        } else {
            console.warn("No file name provided in hidden input.");
        }
    } else {
        console.warn("Hidden input element not found.");
    }
});
