document.addEventListener("DOMContentLoaded", function () {
    const selectedCulture = localStorage.getItem('selectedCulture');
    if (selectedCulture && !window.location.search.includes('culture=')) {
        ChangeLanguage(selectedCulture);
    }
    document.getElementById("nl-NL")?.addEventListener("click", function () {
        ChangeLanguage('nl-NL');
    });
    document.getElementById("fr-FR")?.addEventListener("click", function () {
        ChangeLanguage('fr-FR');
    });
    document.getElementById("en-US")?.addEventListener("click", function () {
        ChangeLanguage('en-US');
    });
});

function ChangeLanguage(culture: string) {
    localStorage.setItem('selectedCulture', culture);
    const baseUrl = window.location.href.split('?')[0];
    const queryParams = window.location.search.substring(1);
    const paramsArray = queryParams.split('&');

    let cultureExists = false;
    for (let i = 0; i < paramsArray.length; i++) {
        if (paramsArray[i].startsWith('culture=')) {
            paramsArray[i] = 'culture=' + culture;
            cultureExists = true;
            break;
        }
    }

    if (!cultureExists) {
        paramsArray.push('culture=' + culture);
    }

    const newQueryParams = paramsArray.join('&');

    const newUrl = baseUrl + '?' + newQueryParams;

    window.location.href = newUrl;
}
