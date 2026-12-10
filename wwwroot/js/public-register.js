document.addEventListener('DOMContentLoaded', function () {
    var form = document.getElementById('registerForm');
    if (!form) return;
    var btn = form.querySelector('button[type="submit"]');

    // Double submit se bachne ke liye
    form.addEventListener('submit', function () {
        btn.disabled = true;
        btn.textContent = 'Registering...';
    });

    // Browser ke Back button se aane par button wapas chalu
    window.addEventListener('pageshow', function () {
        btn.disabled = false;
        btn.textContent = 'Register';
    });
});