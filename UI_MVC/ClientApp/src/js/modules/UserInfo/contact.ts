document.addEventListener("DOMContentLoaded", function(event) {
    let questionId: string = "";
    let userId : string = "";
    let flowId : string = "";

    let questionElement = document.getElementById("question-Id") as HTMLInputElement | null;
    if (questionElement) {
        questionId = questionElement.value
    }
    let userElement = document.getElementById("userId") as HTMLInputElement | null;
    if (userElement) {
        userId = userElement.value
    }

    let flowElement = document.getElementById("flow-Id") as HTMLInputElement | null
    if (flowElement) {
        flowId = flowElement.value
    }
    
    const btnElement = document.getElementById("contactButton")
    if (btnElement) {
        btnElement.addEventListener("click", function() {
            test(questionId, userId, flowId)
        })
    }

    const img = document.getElementById("qrContactImg") as HTMLImageElement | null;
    GenerateCode(img, userId, flowId);
})

function test(questionId : string, userId : string, redirectedFlow : string) {
    var baseUrl = "/Question/ThankYou";
    var queryParams = "?user=" + encodeURIComponent(userId) + "&redirectedFlow=" + encodeURIComponent(redirectedFlow);
    window.location.href = baseUrl + encodeURIComponent(questionId) + queryParams;
}

function GenerateCode(img : HTMLImageElement | null, userId : string, redirectedFlow : string) {
    let initialLocation = window.location.href;
    const parts = initialLocation.split('/');
    const result = parts.slice(0, 3).join('/');
    var queryParams = "?user=" + encodeURIComponent(userId) + "&redirectedFlow=" + encodeURIComponent(redirectedFlow);
    console.log(result);
    const encodedUrl = encodeURIComponent(result + `/Question/ThankYou` + queryParams);
    if (img) {
        img.src = `https://api.qrserver.com/v1/create-qr-code/?size=150x150&data=${encodedUrl}`;
        img.addEventListener("click", function () {
            window.location.href = encodedUrl;
        })
    }
}