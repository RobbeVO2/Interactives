$(document).ready(function() {
    $('#contactForm').on('submit', function(e) {
        e.preventDefault();

        var formData = $(this).serialize();

        $.ajax({
            type: 'POST',
            url: $(this).attr('action'),
            data: formData,
            success: function() {
                
                $('#successModal').show();
            },
            error: function() {
                alert('Er is een fout opgetreden bij het verzenden van uw bericht. Probeer het opnieuw.');
            }
        });
    });

    $('.close-button').on('click', function() {
        $('#successModal').hide();
    });
});