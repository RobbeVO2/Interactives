document.addEventListener('DOMContentLoaded', () => {
    const dynamicOptions = document.querySelector<HTMLDivElement>('#dynamic-options');
    const addButton = document.querySelector<HTMLButtonElement>('#add-more-option-button');

    let optionIndex = 1; // Start indexing from 1 if you already have one input

    const addOption = () => {
        const newOptionInput = document.createElement('input');
        newOptionInput.type = 'text';
        newOptionInput.name = `Options[${optionIndex}].Text`;
        newOptionInput.placeholder = 'Enter an option';
        newOptionInput.classList.add('form-control', 'mb-2');
        dynamicOptions!.appendChild(newOptionInput);
        optionIndex++;
    };

    addButton?.addEventListener('click', addOption); // Safeguarding against null elements
});
