export function NextQuestion(questionId: string): void {
    fetch(`/api/Answers/NextQuestion/${questionId}`, {
        method: 'POST'
    })
        .then(response => {
            if (response.ok) {
                return response.text(); // Extract the URL from the response body
            } else {
                throw new Error('Failed to fetch the next question URL');
            }
        })
        .then(nextQuestionUrl => {
            // Redirect the user to the next question's view
            window.location.href = nextQuestionUrl;
        })
        .catch(error => {
            console.error('Error:', error);
        });
}
