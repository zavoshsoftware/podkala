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
    var sort = document.getElementById('pk-list-sort');
    var priceLabel = document.getElementById('pk-price-label');
    var status = document.getElementById('pk-catalog-status');
    var filterTimer;
    var pending;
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

    function setPriceLabel() {
        priceLabel.textContent = 'تا ' + Number(form.elements.price.value).toLocaleString('fa-IR') + ' تومان';
    }

    async function applyFilters() {
        pending?.abort();
        const controller = new AbortController();
        pending = controller;
        const url = new URL(location.href);
        ['pageId', 'query', 'category', 'price', 'available', 'installment', 'sort'].forEach(key => url.searchParams.delete(key));
        const fields = form.elements;
        if (fields.query.value.trim()) url.searchParams.set('query', fields.query.value.trim());
        if (fields.category.value !== 'all') url.searchParams.set('category', fields.category.value);
        if (fields.price.value !== fields.price.max) url.searchParams.set('price', fields.price.value);
        if (fields.available.checked) url.searchParams.set('available', 'true');
        if (fields.installment.checked) url.searchParams.set('installment', 'true');
        if (sort.value) url.searchParams.set('sort', sort.value);
        grid.setAttribute('aria-busy', 'true');
        try {
            const response = await fetch(url, { signal: controller.signal });
            if (!response.ok) throw new Error('Catalog request failed');
            const html = new DOMParser().parseFromString(await response.text(), 'text/html');
            if (controller.signal.aborted) return;
            grid.replaceChildren(...html.getElementById('pk-list-grid').children);
            document.querySelector('[data-catalog-pages]')?.remove();
            const pages = html.querySelector('[data-catalog-pages]');
            if (pages) grid.after(pages);
            document.getElementById('pk-list-count').textContent = html.getElementById('pk-list-count').textContent;
            status.textContent = html.getElementById('pk-catalog-status').textContent;
            history.replaceState(null, '', url);
            window.pkStore.syncFavorites();
        } catch (error) {
            if (error.name !== 'AbortError') status.textContent = 'دریافت محصولات انجام نشد.';
        } finally {
            if (pending === controller) grid.removeAttribute('aria-busy');
        }
    }

    function queueFilters() {
        setPriceLabel();
        clearTimeout(filterTimer);
        filterTimer = setTimeout(applyFilters, 250);
    }
    form.addEventListener('input', queueFilters);
    form.addEventListener('submit', event => { event.preventDefault(); queueFilters(); });
    form.addEventListener('reset', event => {
        event.preventDefault();
        form.elements.query.value = '';
        form.elements.category.value = 'all';
        form.elements.price.value = form.elements.price.max;
        form.elements.installment.checked = false;
        form.elements.available.checked = false;
        queueFilters();
    });
    sort.addEventListener('change', queueFilters);
    grid.addEventListener('click', function(event) {
        var button = event.target.closest('button');
        if (!button) return;
        window.pkStore.act(button, showToast);
    });
    setPriceLabel();
}());
