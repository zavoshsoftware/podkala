(function () {
    'use strict';
    var form = document.getElementById('pk-list-filters');
    var mobileFilters = window.matchMedia('(max-width:767.98px)');
    var filterToggles = Array.from(form.querySelectorAll('.pk-filter-toggle'));
    function syncFilterPanels() {
        filterToggles.forEach(function(button) {
            var panel = document.getElementById(button.getAttribute('aria-controls'));
            panel.hidden = mobileFilters.matches && button.getAttribute('aria-expanded') !== 'true';
            button.disabled = !mobileFilters.matches;
        });
    }
    filterToggles.forEach(function(button) {
        button.addEventListener('click', function() {
            button.setAttribute('aria-expanded', String(button.getAttribute('aria-expanded') !== 'true'));
            syncFilterPanels();
        });
    });
    mobileFilters.addEventListener('change', syncFilterPanels);
    syncFilterPanels();
    var grid = document.getElementById('pk-list-grid');
    var cards = Array.from(grid.children);
    var sort = document.getElementById('pk-list-sort');
    var status = document.getElementById('pk-catalog-status');
    var toast = document.createElement('div');
    toast.className = 'pk-list-toast';
    toast.setAttribute('role', 'status');
    toast.setAttribute('aria-live', 'polite');
    document.body.appendChild(toast);
    var toastTimer;
    function showToast(message) {
        clearTimeout(toastTimer);
        toast.textContent = message;
        toast.classList.add('is-visible');
        toastTimer = setTimeout(function() {
            toast.classList.remove('is-visible');
        }, 3500);
    }

    function render() {
        var fields = form.elements;
        var query = fields.query.value.trim().toLocaleLowerCase('fa');
        var max = Number(fields.price.value);
        var count = 0;
        cards.forEach(function(card) {
            var visible = card.querySelector('h3').textContent.toLocaleLowerCase('fa').includes(query) && (fields.category.value === 'all' || card.dataset.category === fields.category.value) && (!fields.installment.checked || card.dataset.installment === 'true') && Number(card.dataset.price) <= max;
            card.hidden = !visible;
            if (visible) count++;
        });
        cards.slice().sort(function(a,b) {
            if (sort.value === 'cheap') return Number(a.dataset.price) - Number(b.dataset.price);
            if (sort.value === 'expensive') return Number(b.dataset.price) - Number(a.dataset.price);
            return Number(a.dataset.rank) - Number(b.dataset.rank);
        }).forEach(function(card) { grid.appendChild(card); });
        document.getElementById('pk-list-count').textContent = 'نمایش ' + count.toLocaleString('fa-IR') + ' محصول';
        document.getElementById('pk-price-label').textContent = 'تا ' + max.toLocaleString('fa-IR') + ' تومان';
        status.textContent = count ? '' : 'محصولی با این فیلترها پیدا نشد.';
    }
    form.addEventListener('input', render);
    form.addEventListener('reset', function() { setTimeout(render, 0); });
    sort.addEventListener('change', render);
    grid.addEventListener('click', function(event) {
        var button = event.target.closest('button');
        if (!button) return;
        var selected = button.getAttribute('aria-pressed') !== 'true';
        button.setAttribute('aria-pressed', String(selected));
        showToast(button.classList.contains('pk-list-add') ? (selected ? 'به سبد خرید اضافه شد.' : 'از سبد خرید حذف شد.') : (selected ? 'به علاقه‌مندی‌ها اضافه شد.' : 'از علاقه‌مندی‌ها حذف شد.'));
    });
    render();
}());
