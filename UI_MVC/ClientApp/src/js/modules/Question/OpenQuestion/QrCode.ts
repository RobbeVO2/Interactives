document.addEventListener("DOMContentLoaded", function () {
    const img = document.getElementById("qrImg") as HTMLImageElement;
    const questionId = img.dataset.questionId;

    if (questionId) {
        GenerateCode(questionId);
    } else {
        console.error('Question ID not found');
    }

    function GenerateCode(questionId: string): void {
        const initialLocation = window.location.href;
        const parts = initialLocation.split('/');
        const result = parts.slice(0, 3).join('/');
        console.log(result);
        const encodedUrl = encodeURIComponent(`${result}/Answer/AnswerForm/${questionId}`);
        const rick = encodeURI(`https://www.youtube.com/watch?v=dQw4w9WgXcQ`);
        img.src = `https://api.qrserver.com/v1/create-qr-code/?size=150x150&data=${encodedUrl}`;
        img.addEventListener("click", function () {
            window.location.href = encodedUrl;
        });
    }
});

