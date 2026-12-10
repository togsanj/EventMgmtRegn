document.addEventListener('DOMContentLoaded', function () {
    var container = document.getElementById('itemsContainer');
    var template = document.getElementById('itemTemplate');
    var addBtn = document.getElementById('addItemBtn');
    var form = document.getElementById('sectionForm');
    if (!container || !template || !addBtn || !form) return;   // About/Venue/Contact me items nahi hote

    // Rows ke naam Items[0].Title, Items[1].Title... aise rakhte hain
    // taaki beech ki row hatane par bhi server ko sahi list mile
    function renumber() {
        container.querySelectorAll('.section-item').forEach(function (row, i) {
            row.querySelectorAll('[data-field]').forEach(function (el) {
                el.name = 'Items[' + i + '].' + el.getAttribute('data-field');
            });
        });
    }

    addBtn.addEventListener('click', function () {
        container.appendChild(template.content.cloneNode(true));
        renumber();
        var rows = container.querySelectorAll('.section-item');
        rows[rows.length - 1].querySelector('input').focus();
    });

    container.addEventListener('click', function (e) {
        var btn = e.target.closest('.remove-item');
        if (btn) {
            btn.closest('.section-item').remove();
            renumber();
        }
    });

    form.addEventListener('submit', renumber);

    renumber();
    if (container.children.length === 0) addBtn.click();   // khaali ho to ek row pehle se
});

