document.addEventListener('DOMContentLoaded', function () {
    var type = document.getElementById('FieldType');
    if (!type || type.tagName !== 'SELECT') return;   // Phone field me type fixed hai

    var choiceTypes = ['dropdown', 'radio', 'checkbox'];
    var textTypes = ['text', 'textarea'];

    function show(id, on) {
        var el = document.getElementById(id);
        if (el) el.classList.toggle('d-none', !on);
    }

    function update() {
        var v = type.value;
        show('optionsBlock', choiceTypes.indexOf(v) >= 0);
        show('lengthBlock', textTypes.indexOf(v) >= 0);
        show('rangeBlock', v === 'number');
    }

    type.addEventListener('change', update);
    update();
});