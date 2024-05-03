import * as signalR from "@microsoft/signalr";

document.addEventListener("DOMContentLoaded", function() {
    const sessionIdElement = document.querySelector("p[data-session-id]");
    const sessionId = sessionIdElement ? sessionIdElement.getAttribute("data-session-id") : null;

    if (!sessionId) {
        console.error("Session ID is missing or not accessible.");
        return;
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/assistanceHub?sessionId=" + sessionId)
        .build();

    if (document.body.classList.contains('question-page')) {
        
        connection.on("ReceiveSubThemeChange", function(url) {
            window.location.href = url;
        });
        

        connection.on("ReceiveRedirectProjectIndex", function(url) {
            window.location.href = url;
        });
        

        connection.on("ReceiveRedirectToFlowIndex", function(url) {
            window.location.href = url;
        });
        
    }


    connection.start()
        .then(function() {
            if (document.body.classList.contains('admin-dashboard')) {
                const changeSubthemeBtn = document.getElementById("changeSubThemeBtn");
                if (changeSubthemeBtn) {
                    changeSubthemeBtn.addEventListener("click", function() {
                        const flowId = document.getElementById("flowId")?.textContent || "defaultFlowId";
                        const url = `/SubTheme/SubThemesOfFlow?flowId=${flowId}`;
                        connection.invoke("RequestSubThemeChange", sessionId, url);
                    });
                }

                const changeFlowBtn = document.getElementById("changeFlowBtn");
                if (changeFlowBtn) {
                    changeFlowBtn.addEventListener("click", async function() {
                        const flowId = document.getElementById("flowId")?.textContent || "defaultFlowId";
                        const url = `/Project/ProjectDetails/${flowId}`;
                        await connection.invoke("RequestRedirectToFlowIndex", sessionId, url);
                        location.reload();
                    });
                }

                const goToProjectIndexBtn = document.getElementById("goToProjectIndexBtn");
                if (goToProjectIndexBtn) {
                    goToProjectIndexBtn.addEventListener("click", function() {
                        const projectIdElement = document.querySelector("p[data-project-id]");
                        const projectId = projectIdElement ? projectIdElement.getAttribute("data-project-id") : null;
                        const url = `/Project/index`;
                        connection.invoke("RequestRedirectToProjectIndex", sessionId, url);
                        location.reload();
                    });
                }
            }
        })
        .catch(function(err) {
            console.error("Connection error:", err.toString());
        });
});
