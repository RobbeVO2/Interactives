import * as signalR from "@microsoft/signalr";

document.addEventListener("DOMContentLoaded", function () {
    const sessionIdElement = document.querySelector("p[data-session-id]");
    const sessionId = sessionIdElement ? sessionIdElement.getAttribute("data-session-id") : null;

    const questionIdElement = document.getElementById('questionId');
    const questionContentElement = document.getElementById('currentQuestionContent');

    const questionId = questionIdElement ? questionIdElement.textContent : null;
    const questionContent = questionContentElement ? questionContentElement.textContent : null;


    if (!sessionId) {
        console.error("Session ID is missing or not accessible.");
        return;
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/assistanceHub?sessionId=" + sessionId)
        .build();
    

        connection.on("ReceiveSubThemeChange", function (url) {
            window.location.href = url;
        });


        connection.on("ReceiveRedirectProjectIndex", function (url) {
            window.location.href = url;
        });


        connection.on("ReceiveRedirectToFlowIndex", function (url) {
            window.location.href = url;
        });
        
        
        connection.on("ReceivePauseFlow", function () {
            const pauseButton = document.getElementById('TogglePauseButton');
            if (pauseButton) {
                pauseButton.click();  
            }
        });
        
        connection.on("ReceiveSkipQuestion", function () {
            const skipButton = document.getElementById('SkipQuestionButton');
            if (skipButton) {
                skipButton.click();
            }
            
        });
        
        
        connection.on("ReceiveSubmitQuestion", function () {
            const submitButton = document.getElementById('SubmitQuestionButton');
            if (submitButton) {
                submitButton.click();
            }
        });

    
    
    


        connection.start()
            .then(function () {
                
                connection.invoke("BroadcastCurrentQuestionDetails", sessionId, questionId, questionContent)
                    .catch(function (error) {
                        console.error('Error sending question details:', error);
                    });
            });
});
