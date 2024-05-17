document.addEventListener('DOMContentLoaded', function() {
    const arrowUpButtons = document.querySelectorAll('.arrow-up');
    const arrowDownButtons = document.querySelectorAll('.arrow-down');

    function handleArrowClick(event: MouseEvent) {
        event.preventDefault();
        const target = event.target as HTMLElement;
        const postId = target.dataset.postId;
        if (!postId) return;

        const upArrow = document.getElementById(`arrowUp_${postId}`) as HTMLElement | null;
        const downArrow = document.getElementById(`arrowDown_${postId}`) as HTMLElement | null;
        const ratingElement = document.getElementById(`rating_${postId}`) as HTMLElement | null;

        if (!upArrow || !downArrow || !ratingElement) return;

        let ratingChange = 0;
        const currentRating = parseInt(ratingElement.innerText);

        if (target === upArrow) {
            if (upArrow.classList.contains('active')) {
                upArrow.classList.remove('active');
                ratingChange = -1;
            } else {
                upArrow.classList.add('active');
                if (downArrow.classList.contains('active')) {
                    downArrow.classList.remove('active');
                    ratingChange = 2;
                } else {
                    ratingChange = 1;
                }
            }
        } else if (target === downArrow) {
            if (downArrow.classList.contains('active')) {
                downArrow.classList.remove('active');
                ratingChange = 1;
            } else {
                downArrow.classList.add('active');
                if (upArrow.classList.contains('active')) {
                    upArrow.classList.remove('active');
                    ratingChange = -2;
                } else {
                    ratingChange = -1;
                }
            }
        }

        ratingElement.innerText = (currentRating + ratingChange).toString();

        sendRating(postId, ratingChange);
    }

    function sendRating(postId: string, ratingChange: number) {
        fetch(`/Post/RatePost`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({ postId, ratingChange })
        })
            .then(response => response.json())
            .then(data => {
                console.log(`Post ${postId} rated with change ${ratingChange}`);
                // Optionally update the UI based on the response
            })
            .catch(error => console.error('Error:', error));
    }

    arrowUpButtons.forEach(button => button.addEventListener('click', handleArrowClick));
    arrowDownButtons.forEach(button => button.addEventListener('click', handleArrowClick));
});