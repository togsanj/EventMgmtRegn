document.addEventListener('DOMContentLoaded', function () {
    var mode = document.getElementById('Mode');
    var label = document.getElementById('venueLabel');
    var venue = document.getElementById('Venue');
    var form = document.getElementById('eventForm');

    // Online/Offline ke hisaab se label aur placeholder badlo
    function updateVenueText() {
        if (mode.value === 'Online') {
            label.textContent = 'Meeting link / platform';
            venue.placeholder = 'https://meet.google.com/...';
        } else {
            label.textContent = 'Venue';
            venue.placeholder = 'Hall, building, city';
        }
    }
    mode.addEventListener('change', updateVenueText);
    updateVenueText();

    // Loading state: double submit se bachne ke liye
    form.addEventListener('submit', function () {
        if ($(form).valid()) {
            var btn = document.getElementById('submitBtn');
            btn.disabled = true;
            btn.textContent = 'Saving...';
        }
    });
});
