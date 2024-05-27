document.addEventListener('DOMContentLoaded', () => {
    const dynamicOptions = document.querySelector<HTMLDivElement>('#dynamic-options');
    const addButton = document.querySelector<HTMLButtonElement>('#add-more-option-button');

    let optionIndex = 1; 

    const addOption = () => {
        const newOptionInput = document.createElement('input');
        newOptionInput.type = 'text';
        newOptionInput.name = `Options[${optionIndex}].Text`;
        newOptionInput.placeholder = 'Enter an option';
        newOptionInput.classList.add('form-control', 'mb-2');
        dynamicOptions!.appendChild(newOptionInput);
        optionIndex++;
    };

    addButton?.addEventListener('click', addOption); 
});
