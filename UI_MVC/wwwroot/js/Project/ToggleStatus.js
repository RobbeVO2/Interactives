document.addEventListener("DOMContentLoaded", function () {
    var checkboxes = document.querySelectorAll('.switch input[type="checkbox"]');

    checkboxes.forEach(function (checkbox) {
        checkbox.addEventListener('change', function () {
            var card = this.closest('.card');
            var projectId = card.dataset.projectData;
            var selectButton = card.querySelector('.select-button');
            var statuselement = card.querySelector('.card-text');
            
            if (this.checked) {
                card.classList.remove('inactive');
                selectButton.classList.remove('inactive');
                statuselement.textContent = "Status: Active";
            } else {
                card.classList.add('inactive');
                selectButton.classList.add('inactive');
                statuselement.textContent = "Status: Inactive";
            }

            toggleProjectStatus(projectId)
        })
    })
})


function toggleProjectStatus(projectId) {
    fetch(`/api/Projects/ToggleStatus/${projectId}`, { 
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json'
        }
    })
        .then(response => {
            if (!response.ok) {
                throw new Error('Network response was not ok');
            }
        })
        .then(data => {
            // Handle success response
            console.log(data);
        })
        .catch(error => {
            // Handle error
            console.error('There was a problem with the request:', error);
        });
}

