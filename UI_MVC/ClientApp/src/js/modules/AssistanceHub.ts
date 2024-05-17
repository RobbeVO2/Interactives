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

    if (document.body.classList.contains('question-page')) {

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
    }
    
    
    

    if (document.body.classList.contains('question-page')) {
        connection.start()
            .then(function () {
                
                connection.invoke("BroadcastCurrentQuestionDetails", sessionId, questionId, questionContent)
                    .catch(function (error) {
                        console.error('Error sending question details:', error);
                    });
            });

    }


    if (document.body.classList.contains('admin-dashboard')) {

        connection.on("ReceiveCurrentQuestionDetails", function (questionId, questionContent) {
            const currentQuestionContentElement = document.getElementById('currentQuestionContent');
            const noteQuestionIdInput = document.getElementById('noteQuestionId') as HTMLInputElement;
            
            
            if ( currentQuestionContentElement) {
                currentQuestionContentElement.textContent = questionContent; // Display the Question Content
                noteQuestionIdInput.value = questionId;

                console.log('Received Question ID:', questionId); // Log the received question ID
                console.log('Received Question Content:', questionContent); // Log the received question content
            }
        });

    }


    connection.start()
        .then(function () {
            if (document.body.classList.contains('admin-dashboard')) {
                const changeSubthemeBtn = document.getElementById("changeSubThemeBtn");
                if (changeSubthemeBtn) {
                    changeSubthemeBtn.addEventListener("click", function () {
                        const flowId = document.getElementById("flowId")?.textContent || "defaultFlowId";
                        const url = `/SubTheme/SubThemesOfFlow?flowId=${flowId}`;
                        connection.invoke("RequestSubThemeChange", sessionId, url);
                    });
                }

                const changeFlowBtn = document.getElementById("changeFlowBtn");
                if (changeFlowBtn) {
                    changeFlowBtn.addEventListener("click", async function () {
                        const projectIdElement = document.querySelector("p[data-project-id]");
                        const projectId = projectIdElement ? projectIdElement.getAttribute("data-project-id") : null;
                        const url = `/Project/ProjectDetails/${projectId}`;
                        await connection.invoke("RequestRedirectToFlowIndex", sessionId, url);
                        location.reload();
                    });
                }

                const goToProjectIndexBtn = document.getElementById("goToProjectIndexBtn");
                if (goToProjectIndexBtn) {
                    goToProjectIndexBtn.addEventListener("click", async function () {
                        const url = `/Project/index`;
                        await connection.invoke("RequestRedirectToProjectIndex", sessionId, url);
                        location.reload();
                    });
                }

                const pauseFlowButton = document.getElementById('pauseFlowButton');
                if (pauseFlowButton) {
                    pauseFlowButton.addEventListener('click', function () {
                        connection.invoke("PauseFlow", sessionId)
                            .catch(function (err) {
                                console.error('Error invoking PauseFlow:', err.toString());
                            });
                    });
                }
                
                const skipQuestionButton = document.getElementById('skipQuestionButton');
                if (skipQuestionButton) {
                    skipQuestionButton.addEventListener('click', function () {
                        connection.invoke("SkipQuestion", sessionId)
                            .catch(function (err) {
                                console.error('Error invoking SkipQuestion:', err.toString());
                            });
                    });
                }
                
                const submitQuestionButton = document.getElementById('submitQuestionButton');
                if (submitQuestionButton){
                    submitQuestionButton.addEventListener('click', function () {
                        connection.invoke("SubmitQuestion", sessionId)
                            .catch(function (err) {
                                console.error('Error invoking Submit Question:', err.toString());
                            });
                    });
                }
                
                
            }
        })
        .catch(function (err) {
            console.error("Connection error:", err.toString());
        });
});
