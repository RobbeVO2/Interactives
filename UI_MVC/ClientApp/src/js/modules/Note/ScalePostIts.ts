import {ScaleCardsToBiggest} from "../Bucket/loadProjectImage";

document.addEventListener("DOMContentLoaded", async () => {
    let cards = document.querySelectorAll('.note-card') as NodeListOf<HTMLElement>;

    if (cards) {
        await ScaleCardsToBiggest(cards);
    }
});