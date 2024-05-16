document.addEventListener('DOMContentLoaded', function() {
    const multipleChoiceForm = document.getElementById('MultipleChoiceForm') as HTMLFormElement | null;
    const answerTextInput = document.getElementById('answerText') as HTMLInputElement | null;

    if (multipleChoiceForm && answerTextInput) {
        multipleChoiceForm.addEventListener('submit', function(event) {
            event.preventDefault();

            const selectedCheckboxes = document.querySelectorAll('input[name="Answers"]:checked') as NodeListOf<HTMLInputElement>;
            const answerIds = Array.from(selectedCheckboxes).map(checkbox => checkbox.value);

            answerTextInput.value = answerIds.join(',');

            multipleChoiceForm.submit();
        });
    }
});
