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

// Define the ChangeLanguage function
function ChangeLanguage(culture: string) {
    localStorage.setItem('selectedCulture', culture);
    // Get the base URL of the current page
    const baseUrl = window.location.href.split('?')[0];
    // Get the existing query parameters
    const queryParams = window.location.search.substring(1);
    // Split the existing query parameters into an array
    const paramsArray = queryParams.split('&');

    // Check if 'culture' parameter already exists
    let cultureExists = false;
    for (let i = 0; i < paramsArray.length; i++) {
        if (paramsArray[i].startsWith('culture=')) {
            // Replace existing 'culture' parameter with the new one
            paramsArray[i] = 'culture=' + culture;
            cultureExists = true;
            break;
        }
    }

    // If 'culture' parameter doesn't exist, add it
    if (!cultureExists) {
        paramsArray.push('culture=' + culture);
    }

    // Construct the new query string
    const newQueryParams = paramsArray.join('&');

    // Construct the new URL with the query parameters
    const newUrl = baseUrl + '?' + newQueryParams;

    // Navigate to the new URL
    window.location.href = newUrl;
}
