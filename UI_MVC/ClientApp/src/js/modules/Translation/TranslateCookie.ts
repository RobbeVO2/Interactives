INIT();

function INIT(): void {
    addEventListeners();
    setCurrentLanguage();
}

function addEventListeners(): void {
    const languageLinks = document.querySelectorAll('.dropdown-item');
    languageLinks.forEach(link => {
        link.addEventListener('click', (event) => {
            event.preventDefault();
            const target = event.target as HTMLElement;
            const language = target.getAttribute('data-lang');
            console.log(language);
            if (language) {
                changeLanguage(language);
            }
        });
    });
}

async function changeLanguage(language: string): Promise<void> {
    const response = await fetch(`/api/Cookie/${language}`, {
        method: "POST",
        headers: {
            'Content-Type': 'application/json',
            Accept: "application/json"
        }
    });

    if (response.status !== 200) {
        window.alert(response.statusText);
    } else {
        location.reload();
    }
}

async function setCurrentLanguage() {
    const response = await fetch("/api/Cookie", {
        method: "GET",
        headers: {
            Accept: "application/json"
        }
    });

    if (response.status !== 200) {
        window.alert(response.statusText);
    } else {
        const currentLanguage = await response.json();
        const languageLink = document.querySelector(`.dropdown-item[data-lang="${currentLanguage}"]`);
        if (languageLink) {
            languageLink.classList.add('active');
        }
    }
}