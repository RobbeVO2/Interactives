document.addEventListener("DOMContentLoaded", function () {
    const contactForm = document.getElementById('contactForm') as HTMLFormElement;
    const successModal = document.getElementById('successModal') as HTMLElement;
    const closeButton = document.querySelector('.close-button') as HTMLElement;

    if (contactForm) {
        contactForm.addEventListener('submit', function (e: Event) {
            e.preventDefault();

            const formData = new FormData(contactForm);
            const action = contactForm.action;

            fetch(action, {
                method: 'POST',
                body: new URLSearchParams(formData as any),
                headers: {
                    'Accept': 'application/json',
                    'Content-Type': 'application/x-www-form-urlencoded'
                }
            })
                .then(response => {
                    if (response.ok) {
                        if (successModal) {
                            successModal.style.display = 'block';
                        }
                    } else {
                        throw new Error('Network response was not ok');
                    }
                })
                .catch(error => {
                    alert('Er is een fout opgetreden bij het verzenden van uw bericht. Probeer het opnieuw.');
                    console.error('There was a problem with the request:', error);
                });
        });
    } else {
        console.error('Contact form element not found');
    }

    if (closeButton) {
        closeButton.addEventListener('click', function () {
            if (successModal) {
                successModal.style.display = 'none';
            }
        });
    } else {
        console.error('Close button element not found');
    }
});
