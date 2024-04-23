document.addEventListener("DOMContentLoaded", function () {
    const img = document.getElementById("qrImg");
    const questionId = img.dataset.questionId;
    GenerateCode(questionId); 
    
    function GenerateCode(questionId) {
        const encodedUrl = encodeURIComponent(`/Answer/AnswerForm/${questionId}`);
        const rick = encodeURI(`https://www.youtube.com/watch?v=dQw4w9WgXcQ`)
        img.src = `https://api.qrserver.com/v1/create-qr-code/?size=150x150&data=${encodedUrl}`;
        img.addEventListener("click", function () {
            window.location.href = "/Answer/AnswerForm/" + questionId;
        })
    }
})
