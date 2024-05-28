document.addEventListener('DOMContentLoaded', () => {
    const openQuestionForm = document.getElementById('openQuestionForm') as HTMLFormElement | null;
    const multipleChoiceForm = document.getElementById('MultipleChoiceForm') as HTMLFormElement | null;

    if (openQuestionForm) {
        const answerTextInput = document.getElementById('answerText') as HTMLTextAreaElement | null;

        openQuestionForm.addEventListener('submit', (event) => {
            event.preventDefault();

            if (answerTextInput) {
                const answerText = answerTextInput.value;
                openQuestionForm.setAttribute('asp-route-answerText', answerText);
            }

            openQuestionForm.submit();
        });
    }

    if (multipleChoiceForm) {
        multipleChoiceForm.addEventListener('submit', (event) => {
            event.preventDefault();

            const answerInputs = multipleChoiceForm.querySelectorAll('input[name="Answers"]') as NodeListOf<HTMLInputElement>;
            console.log(answerInputs);
            if (answerInputs.length > 0) {
                const selectedValues = Array.from(answerInputs).filter(input => input.checked).map(input => input.value);
                const answerText = selectedValues.join(',');
                console.log(answerText);
                const answerTextInput = multipleChoiceForm.querySelector("#answerText") as HTMLInputElement;
                if (answerTextInput) {
                    answerTextInput.value = answerText;
                }
            }
            multipleChoiceForm.submit();
        });
    }
});
