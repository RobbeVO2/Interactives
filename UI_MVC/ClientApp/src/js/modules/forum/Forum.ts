//======== Show more answers ========//
const buttons = document.querySelectorAll('.showButton');

buttons.forEach(button => {
    const forumQuestionId = button.getAttribute('data-forum-question-id');

    button.addEventListener('click', () => {
        const collapseTargetId = `#collapseAnswers${forumQuestionId}`;
        const showText = button.getAttribute('data-show-text');
        const hideText = button.getAttribute('data-hide-text');
        const collapseTarget = document.querySelector(collapseTargetId);

        if (collapseTarget && showText && hideText) {
            collapseTarget.addEventListener('shown.bs.collapse', () => {
                button.textContent = hideText;
            });

            collapseTarget.addEventListener('hidden.bs.collapse', () => {
                button.textContent = showText;
            });
        }
    });
});
//===============================//

//======== Show more nested answers ========//
const showNestedButtons = document.querySelectorAll('.show-nested-answers-button');
showNestedButtons.forEach(button => {
    console.log(showNestedButtons);
    const answerId = button.getAttribute("data-nested-answer-id");

    button.addEventListener('click', () => {
        console.log("click");
        const collapseTargetId = `#nested-answers-${answerId}`;
        console.log("targetId: ", collapseTargetId);
        const showText = button.getAttribute('data-show-text');
        const hideText = button.getAttribute('data-hide-text');
        const collapseTarget = document.querySelector(collapseTargetId);
        console.log("target: ", collapseTarget);

        if (collapseTarget && showText && hideText) {
            collapseTarget.addEventListener('shown.bs.collapse', () => {
                button.textContent = hideText;
            });

            collapseTarget.addEventListener('hidden.bs.collapse', () => {
                button.textContent = showText;
            });
        }
    })
});
//===============================//

//======== Like/Dislike system ========//
initializeLikeDislikeButtons();

function initializeLikeDislikeButtons() {
    const likeForumQuestionButtons = document.querySelectorAll<HTMLButtonElement>(".like-button");
    const dislikeForumQuestionButtons = document.querySelectorAll<HTMLButtonElement>(".dislike-button");
    const likeAnswerButtons = document.querySelectorAll<HTMLButtonElement>(".like-answer-button");
    const dislikeAnswerButtons = document.querySelectorAll<HTMLButtonElement>(".dislike-answer-button");

    likeForumQuestionButtons.forEach(button => {
        const forumQuestionId = button.getAttribute("data-id");
        if (forumQuestionId) {
            const isLiked = getLikeStatus(`forumQuestion_${forumQuestionId}`);
            button.disabled = isLiked;
            button.setAttribute("data-liked", isLiked.toString());

            if (isLiked) {
                const dislikeButton = document.querySelector<HTMLButtonElement>(`.dislike-button[data-id="${forumQuestionId}"]`);
                if (dislikeButton) {
                    dislikeButton.disabled = false;
                    dislikeButton.setAttribute("data-liked", "false");
                }
            }
        }
    });

    dislikeForumQuestionButtons.forEach(button => {
        const forumQuestionId = button.getAttribute("data-id");
        if (forumQuestionId) {
            const isDisliked = getDislikeStatus(`forumQuestion_${forumQuestionId}`);
            button.disabled = isDisliked;
            button.setAttribute("data-liked", isDisliked.toString());

            if (isDisliked) {
                const likeButton = document.querySelector<HTMLButtonElement>(`.like-button[data-id="${forumQuestionId}"]`);
                if (likeButton) {
                    likeButton.disabled = false;
                    likeButton.setAttribute("data-liked", "false");
                }
            }
        }
    });

    likeAnswerButtons.forEach(button => {
        const forumAnswerId = button.getAttribute("data-id");
        if (forumAnswerId) {
            const isLiked = getLikeStatus(`forumAnswer_${forumAnswerId}`);
            button.disabled = isLiked;
            button.setAttribute("data-liked", isLiked.toString());

            if (isLiked) {
                const dislikeButton = document.querySelector<HTMLButtonElement>(`.dislike-answer-button[data-id="${forumAnswerId}"]`);
                if (dislikeButton) {
                    dislikeButton.disabled = false;
                    dislikeButton.setAttribute("data-liked", "false");
                }
            }
        }
    });

    dislikeAnswerButtons.forEach(button => {
        const forumAnswerId = button.getAttribute("data-id");
        if (forumAnswerId) {
            const isDisliked = getDislikeStatus(`forumAnswer_${forumAnswerId}`);
            button.disabled = isDisliked;
            button.setAttribute("data-liked", isDisliked.toString());

            if (isDisliked) {
                const likeButton = document.querySelector<HTMLButtonElement>(`.like-answer-button[data-id="${forumAnswerId}"]`);
                if (likeButton) {
                    likeButton.disabled = false;
                    likeButton.setAttribute("data-liked", "false");
                }
            }
        }
    });
}

document.querySelectorAll<HTMLButtonElement>(".like-button").forEach(button => {
    button.addEventListener("click", () => {
        const id = button.getAttribute("data-id");
        if (id) {
            handleLikeButtonClick(button, `forumQuestion_${id}`, likeQuestion, disableLikeQuestion, enableDislikeQuestion);
        }
    });
});

document.querySelectorAll<HTMLButtonElement>(".dislike-button").forEach(button => {
    button.addEventListener("click", () => {
        const id = button.getAttribute("data-id");
        if (id) {
            handleDislikeButtonClick(button, `forumQuestion_${id}`, dislikeQuestion, disableDislikeQuestion, enableLikeQuestion);
        }
    });
});

document.querySelectorAll<HTMLButtonElement>(".like-answer-button").forEach(button => {
    button.addEventListener("click", () => {
        const id = button.getAttribute("data-id");
        if (id) {
            handleLikeButtonClick(button, `forumAnswer_${id}`, likeAnswer, disableLikeAnswer, enableDislikeAnswer);
        }
    });
});

document.querySelectorAll<HTMLButtonElement>(".dislike-answer-button").forEach(button => {
    button.addEventListener("click", () => {
        const id = button.getAttribute("data-id");
        if (id) {
            handleDislikeButtonClick(button, `forumAnswer_${id}`, dislikeAnswer, disableDislikeAnswer, enableLikeAnswer);
        }
    });
});

async function handleLikeButtonClick(button: HTMLButtonElement, id: string, likeFunction: (id: number) => Promise<void>, disableFunction: (id: number) => void, enableOppositeFunction: (id: number) => void) {
    const forumQuestionId = button.getAttribute("data-id");
    const isLiked = button.getAttribute("data-liked") === "true";

    if (forumQuestionId && !isLiked) {
        await likeFunction(parseInt(forumQuestionId, 10));
        disableFunction(parseInt(forumQuestionId));
        enableOppositeFunction(parseInt(forumQuestionId));
        setLikeStatus(id, true);
        setDislikeStatus(id, false);
    }
}

async function handleDislikeButtonClick(button: HTMLButtonElement, id: string, dislikeFunction: (id: number) => Promise<void>, disableFunction: (id: number) => void, enableOppositeFunction: (id: number) => void) {
    const forumQuestionId = button.getAttribute("data-id");
    const isLiked = button.getAttribute("data-liked") === "true";

    if (forumQuestionId && !isLiked) {
        await dislikeFunction(parseInt(forumQuestionId, 10));
        disableFunction(parseInt(forumQuestionId));
        enableOppositeFunction(parseInt(forumQuestionId));
        setLikeStatus(id, false);
        setDislikeStatus(id, true);
    }
}

async function likeQuestion(forumQuestionId: number) {
    try {
        const response = await fetch(`/api/Forums/LikeForumQuestion`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(forumQuestionId)
        });

        if (response.ok) {
            const data = await response.json();
            const likeCountSpan = document.getElementById(`like-count-forumQuestion-${forumQuestionId}`);
            const dislikeCountSpan = document.getElementById(`dislike-count-forumQuestion-${forumQuestionId}`);

            if (likeCountSpan && dislikeCountSpan) {
                console.log(likeCountSpan);
                console.log(dislikeCountSpan);
                likeCountSpan.textContent = data.likes.toString();
                dislikeCountSpan.textContent = data.dislikes.toString();
            }

            await disableLikeQuestion(forumQuestionId);
            enableDislikeQuestion(forumQuestionId);
        } else {
            console.error("Failed to like a question");
        }
    } catch (error) {
        console.error("Error Liking question", error);
    }
}

async function dislikeQuestion(forumQuestionId: number) {
    try {
        const response = await fetch(`/api/Forums/DislikeForumQuestion`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(forumQuestionId)
        });

        if (response.ok) {
            const data = await response.json();
            console.log(data);
            const likeCountSpan = document.getElementById(`like-count-forumQuestion-${forumQuestionId}`);
            const dislikeCountSpan = document.getElementById(`dislike-count-forumQuestion-${forumQuestionId}`);

            if (likeCountSpan && dislikeCountSpan) {
                console.log(data.likes);
                console.log(data.dislikes);
                likeCountSpan.textContent = data.likes.toString();
                dislikeCountSpan.textContent = data.dislikes.toString();
            }

            await disableDislikeQuestion(forumQuestionId);
            enableLikeQuestion(forumQuestionId);
        } else {
            console.error("Failed to dislike a question");
        }
    } catch (error) {
        console.error("Error Disliking question", error);
    }
}

async function likeAnswer(forumAnswerId: number) {
    try {
        const response = await fetch(`/api/Forums/LikeForumAnswer`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(forumAnswerId)
        });

        if (response.ok) {
            const data = await response.json();
            const likeCountSpan = document.getElementById(`like-count-answer-${forumAnswerId}`);
            const dislikeCountSpan = document.getElementById(`dislike-count-answer-${forumAnswerId}`);

            if (likeCountSpan && dislikeCountSpan) {
                console.log(likeCountSpan);
                console.log(dislikeCountSpan);
                likeCountSpan.textContent = data.likes.toString();
                dislikeCountSpan.textContent = data.dislikes.toString();
            }

            await disableLikeAnswer(forumAnswerId);
            enableDislikeAnswer(forumAnswerId);
        } else {
            console.error("Failed to like an answer");
        }
    } catch (error) {
        console.error("Error Liking answer", error);
    }
}

async function dislikeAnswer(forumAnswerId: number) {
    try {
        const response = await fetch(`/api/Forums/DislikeForumAnswer`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(forumAnswerId)
        });

        if (response.ok) {
            const data = await response.json();
            const likeCountSpan = document.getElementById(`like-count-answer-${forumAnswerId}`);
            const dislikeCountSpan = document.getElementById(`dislike-count-answer-${forumAnswerId}`);

            if (likeCountSpan && dislikeCountSpan) {
                console.log(likeCountSpan);
                console.log(dislikeCountSpan);
                likeCountSpan.textContent = data.likes.toString();
                dislikeCountSpan.textContent = data.dislikes.toString();
            }

            await disableDislikeAnswer(forumAnswerId);
            enableLikeAnswer(forumAnswerId);
        } else {
            console.error("Failed to dislike an answer");
        }
    } catch (error) {
        console.error("Error Disliking answer", error);
    }
}


async function disableLikeQuestion(forumQuestionId: number) {
    const button = document.querySelector<HTMLButtonElement>(`.like-button[data-id="${forumQuestionId}"]`);
    if (button) {
        button.disabled = true;
        button.setAttribute("data-liked", "true");
    }
}

async function disableDislikeQuestion(forumQuestionId: number) {
    const button = document.querySelector<HTMLButtonElement>(`.dislike-button[data-id="${forumQuestionId}"]`);
    if (button) {
        button.disabled = true;
        button.setAttribute("data-liked", "true");
    }
}

async function disableLikeAnswer(forumAnswerId: number) {
    const button = document.querySelector<HTMLButtonElement>(`.like-answer-button[data-id="${forumAnswerId}"]`);
    if (button) {
        button.disabled = true;
        button.setAttribute("data-liked", "true");
    }
}

async function disableDislikeAnswer(forumAnswerId: number) {
    const button = document.querySelector<HTMLButtonElement>(`.dislike-answer-button[data-id="${forumAnswerId}"]`);
    if (button) {
        button.disabled = true;
        button.setAttribute("data-liked", "true");
    }
}

function enableLikeQuestion(forumQuestionId: number) {
    const button = document.querySelector<HTMLButtonElement>(`.like-button[data-id="${forumQuestionId}"]`);
    if (button) {
        button.disabled = false;
        button.setAttribute("data-liked", "false");
    }
}

function enableDislikeQuestion(forumQuestionId: number) {
    const button = document.querySelector<HTMLButtonElement>(`.dislike-button[data-id="${forumQuestionId}"]`);
    if (button) {
        button.disabled = false;
        button.setAttribute("data-liked", "false");
    }
}

function enableLikeAnswer(forumAnswerId: number) {
    const button = document.querySelector<HTMLButtonElement>(`.like-answer-button[data-id="${forumAnswerId}"]`);
    if (button) {
        button.disabled = false;
        button.setAttribute("data-liked", "false");
    }
}

function enableDislikeAnswer(forumAnswerId: number) {
    const button = document.querySelector<HTMLButtonElement>(`.dislike-answer-button[data-id="${forumAnswerId}"]`);
    if (button) {
        button.disabled = false;
        button.setAttribute("data-liked", "false");
    }
}

function setLikeStatus(id: string, status: boolean) {
    localStorage.setItem(`likeStatus_${id}`, JSON.stringify(status));
}

function getLikeStatus(id: string): boolean {
    const status = localStorage.getItem(`likeStatus_${id}`);
    return status ? JSON.parse(status) : false;
}

function setDislikeStatus(id: string, status: boolean) {
    localStorage.setItem(`dislikeStatus_${id}`, JSON.stringify(status));
}

function getDislikeStatus(id: string): boolean {
    const status = localStorage.getItem(`dislikeStatus_${id}`);
    return status ? JSON.parse(status) : false;
}

//===============================//


//======== Post Question ========//
const modal: HTMLElement | null = document.getElementById('postQuestionModal');
const btn: HTMLElement | null = document.getElementById('postQuestionText');
const span: HTMLSpanElement | null = document.querySelector('.close');

if (modal && btn && span) {
    btn.onclick = function () {
        modal.style.display = 'block';
    }

    span.onclick = function () {
        modal.style.display = 'none';
    }

    window.onclick = function (event: MouseEvent) {
        if (event.target === modal) {
            modal.style.display = 'none';
        }
    }
}
//===============================//

//======== Answer Question ========//
document.querySelectorAll('.answer-question-button').forEach(button => {
    button.addEventListener('click', () => {
        const questionId = button.getAttribute('data-id');
        const form = document.getElementById(`answer-question-form-${questionId}`);
        if (form) {
            form.style.display = form.style.display === 'none' ? 'block' : 'none';
        }
    });
});
//===============================//

//======== Answer answer ========//
document.querySelectorAll('.answer-answer-button').forEach(button => {
    button.addEventListener('click', () => {
        const answerId = button.getAttribute('data-id');
        const form = document.getElementById(`answer-answer-form-${answerId}`);
        if (form) {
            form.style.display = form.style.display === 'none' ? 'block' : 'none';
        }
    })
});
//===============================//

//======== Delete Forum question ========//
document.querySelectorAll<HTMLButtonElement>('.delete-question-button').forEach(button => {
    button.addEventListener('click', () => {
        const questionId = button.getAttribute('data-id');
        console.log(questionId);
        if (questionId && confirm('Are you sure you want to delete this question and all its answers?')) {
            deleteQuestion(parseInt(questionId, 10));
        }
    });
});

async function deleteQuestion(questionId: number): Promise<void> {
    try {
        const response: Response = await fetch(`/api/Forums/DeleteForumQuestion`, {
            method: 'DELETE',
            headers: {
                "Accept": "application/json",
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(questionId)
        });

        if (response.ok) {
            alert('Question and all its answers have been deleted successfully.');
            const questionElement = document.querySelector(`#forumQuestion-${questionId}`);
            if (questionElement) {
                questionElement.remove();
            }
        } else {
            console.error('Failed to delete the question', await response.text());
        }
    } catch (error) {
        console.error('Error deleting the question', error);
    }
    location.reload();
}

//===============================//

//======== Delete Forum question ========//
const deleteButtons = document.querySelectorAll('.delete-answer-button');
deleteButtons.forEach(button => {
    button.addEventListener('click', (event) => {
        const answerId = parseInt((event.target as HTMLElement).getAttribute('data-id')!);
        if (confirm('Are you sure you want to delete this answer?')) {
            deleteAnswer(answerId);
        }
    });
});

async function deleteAnswer(answerId: number): Promise<void> {
    try {
        const response: Response = await fetch(`/api/Forums/DeleteForumAnswer`, {
            method: 'DELETE',
            headers: {
                'Accept': 'application/json',
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(answerId)
        });

        if (response.ok) {
            alert('Answer has been deleted successfully.');
            const answerElement = document.querySelector(`#answer-${answerId}`);
            if (answerElement) {
                answerElement.remove();
            }
        } else {
            console.error('Failed to delete the answer', await response.text());
        }
    } catch (error) {
        console.error('Error deleting the answer', error);
    }
    location.reload();
}

//===============================//