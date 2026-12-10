document.addEventListener('DOMContentLoaded', function () {
    var btn = document.getElementById('copyBtn');
    var input = document.getElementById('publicUrl');
    if (!btn || !input) return;

    btn.addEventListener('click', function () {
        function done() {
            btn.textContent = 'Copied';
            setTimeout(function () { btn.textContent = 'Copy'; }, 1500);
        }

        if (navigator.clipboard && window.isSecureContext) {
            navigator.clipboard.writeText(input.value).then(done);
        } else {
            input.select();
            document.execCommand('copy');
            done();
        }
    });
});