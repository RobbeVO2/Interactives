document.addEventListener('DOMContentLoaded', function () {
    var dynamicOptions = document.querySelector('#dynamic-options');
    var addButton = document.querySelector('#add-more-option-button');
    var optionIndex = 1; // Start indexing from 1 if you already have one input
    var addOption = function () {
        var newOptionInput = document.createElement('input');
        newOptionInput.type = 'text';
        newOptionInput.name = "Options[".concat(optionIndex, "].Text");
        newOptionInput.placeholder = 'Enter an option';
        newOptionInput.classList.add('form-control', 'mb-2');
        dynamicOptions.appendChild(newOptionInput);
        optionIndex++;
    };
    addButton === null || addButton === void 0 ? void 0 : addButton.addEventListener('click', addOption); // Safeguarding against null elements
});
