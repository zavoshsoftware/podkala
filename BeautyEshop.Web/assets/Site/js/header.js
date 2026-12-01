(function () {
    'use strict';
    var header = document.querySelector('.pk-header');
    var mobile = document.querySelector('.pk-mobile-toggle');
    var mobileSize = window.matchMedia('(max-width: 800px)');
    var menus = ['products', 'brands'].map(function (name) {
        return { panel: document.getElementById('pk-' + name), trigger: document.getElementById('pk-' + name + '-trigger') };
    });
    var timer;
    function closeAll() {
        clearTimeout(timer);
        menus.forEach(function (menu) { menu.panel.hidden = true; menu.trigger.setAttribute('aria-expanded', 'false'); });
    }
    function open(menu) {
        if (mobileSize.matches) return;
        closeAll();
        menu.panel.hidden = false;
        menu.trigger.setAttribute('aria-expanded', 'true');
    }
    menus.forEach(function (menu) {
        menu.trigger.addEventListener('click', function () { if (menu.panel.hidden) open(menu); else closeAll(); });
        menu.trigger.addEventListener('pointerenter', function (event) { if (event.pointerType === 'mouse') open(menu); });
        menu.panel.addEventListener('pointerenter', function () { clearTimeout(timer); });
    });
    header.addEventListener('pointerenter', function () { clearTimeout(timer); });
    header.addEventListener('pointerleave', function (event) { if (event.pointerType === 'mouse') timer = setTimeout(closeAll, 180); });
    header.addEventListener('focusout', function (event) { if (!header.contains(event.relatedTarget)) closeAll(); });
    document.addEventListener('click', function (event) { if (!header.contains(event.target)) closeAll(); });
    document.addEventListener('keydown', function (event) {
        if (event.key === 'Escape') {
            var active = menus.find(function (menu) { return !menu.panel.hidden; });
            if (active) { closeAll(); active.trigger.focus(); }
        }
    });

    var drawer = document.getElementById('pk-mobile-menu');
    var content = drawer.querySelector('.pk-mobile-content');
    var title = document.getElementById('pk-mobile-title');
    var back = drawer.querySelector('.pk-mobile-back');
    var titles = { root: 'منوی اصلی', products: 'محصولات', brands: 'برندها' };
    var stack = ['root'];
    function pageList(key) {
        var list = document.createElement('ul');
        list.className = 'pk-mobile-list';
        list.dataset.mobilePage = key;
        list.hidden = true;
        content.appendChild(list);
        return list;
    }
    function appendLink(list, source) {
        var li = document.createElement('li');
        var link = source.cloneNode(true);
        link.removeAttribute('class');
        li.appendChild(link);
        list.appendChild(li);
    }
    var productList = pageList('products');
    document.querySelectorAll('#pk-products .pk-column').forEach(function (column, index) {
        var key = 'category-' + index;
        titles[key] = column.querySelector('h2').textContent;
        var li = document.createElement('li');
        var button = document.createElement('button');
        button.type = 'button';
        button.dataset.mobileTarget = key;
        var label = document.createElement('span');
        label.textContent = titles[key];
        var arrow = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
        arrow.classList.add('pk-mobile-arrow');
        arrow.setAttribute('viewBox', '0 0 24 24');
        arrow.setAttribute('fill', 'none');
        arrow.setAttribute('stroke', 'currentColor');
        arrow.setAttribute('stroke-width', '1.8');
        arrow.setAttribute('stroke-linecap', 'round');
        arrow.setAttribute('stroke-linejoin', 'round');
        arrow.setAttribute('aria-hidden', 'true');
        var arrowPath = document.createElementNS('http://www.w3.org/2000/svg', 'path');
        arrowPath.setAttribute('d', 'm15 5-7 7 7 7');
        arrow.appendChild(arrowPath);
        button.appendChild(label);
        button.appendChild(arrow);
        li.appendChild(button);
        productList.appendChild(li);
        var list = pageList(key);
        column.querySelectorAll('.pk-item').forEach(function (link) { appendLink(list, link); });
    });
    var brandList = pageList('brands');
    document.querySelectorAll('#pk-brands .pk-brand-card').forEach(function (link) { appendLink(brandList, link); });
    function renderPage(focusTitle) {
        var key = stack[stack.length - 1];
        content.querySelectorAll('[data-mobile-page]').forEach(function (page) { page.hidden = page.dataset.mobilePage !== key; });
        title.textContent = titles[key];
        back.hidden = stack.length === 1;
        content.scrollTop = 0;
        if (focusTitle) title.focus();
    }
    mobile.addEventListener('click', function () {
        if (!mobileSize.matches) return;
        closeAll();
        stack = ['root'];
        renderPage(false);
        drawer.showModal();
        document.documentElement.classList.add('pk-menu-open');
        mobile.setAttribute('aria-expanded', 'true');
        title.focus();
    });
    content.addEventListener('click', function (event) {
        var button = event.target.closest('[data-mobile-target]');
        if (button) { stack.push(button.dataset.mobileTarget); renderPage(true); }
        else if (event.target.closest('a')) drawer.close();
    });
    back.addEventListener('click', function () { if (stack.length > 1) { stack.pop(); renderPage(true); } });
    drawer.querySelector('.pk-mobile-close').addEventListener('click', function () { drawer.close(); });
    drawer.addEventListener('close', function () {
        if (!document.getElementById('pk-mobile-search').open) document.documentElement.classList.remove('pk-menu-open');
        mobile.setAttribute('aria-expanded', 'false');
        if (mobileSize.matches) mobile.focus();
    });
    var searchDialog = document.getElementById('pk-mobile-search');
    var searchToggle = document.querySelector('.pk-search-toggle');
    var searchInput = document.getElementById('pk-overlay-search-input');
    var clearSearch = searchDialog.querySelector('.pk-search-clear');
    var emptySearch = searchDialog.querySelector('.pk-search-empty');
    var categoryResults = document.getElementById('pk-search-categories');
    var brandResults = document.getElementById('pk-search-brands');
    var productResults = document.getElementById('pk-search-products');
    var categorySources = Array.from(document.querySelectorAll('#pk-products .pk-column h2'));
    var brandSources = Array.from(document.querySelectorAll('#pk-brands .pk-brand-card'));
    var productSources = Array.from(document.querySelectorAll('#pk-products .pk-item'));
    function normalize(value) {
        return value.toLowerCase().replace(/ي/g, 'ی').replace(/ك/g, 'ک').replace(/\u200c/g, ' ').replace(/\s+/g, ' ').trim();
    }
    function searchUrl(value) { return '#'; }
    function fillResults(container, sources, query, limit, kind) {
        container.textContent = '';
        sources.filter(function (source) { return normalize(source.textContent).includes(query); }).slice(0, limit).forEach(function (source) {
            var li = document.createElement('li');
            var link = document.createElement('a');
            var text = kind === 'category' ? source.textContent : source.querySelector('strong').textContent;
            link.href = searchUrl(text);
            if (kind === 'product') {
                link.appendChild(source.querySelector('.pk-icon-tile').cloneNode(true));
            } else if (kind === 'category') {
                var arrow = document.createElement('span');
                arrow.className = 'pk-search-category-arrow';
                arrow.setAttribute('aria-hidden', 'true');
                arrow.textContent = '‹';
                link.appendChild(arrow);
            }
            var label = document.createElement('span');
            label.textContent = text;
            if (kind === 'brand') { label.lang = 'en'; label.dir = 'ltr'; }
            link.appendChild(label);
            li.appendChild(link);
            container.appendChild(li);
        });
        container.closest('section').hidden = !container.children.length;
        return container.children.length;
    }
    function updateSearch() {
        var value = searchInput.value.trim();
        var query = normalize(value);
        clearSearch.hidden = !value;
        var count = fillResults(categoryResults, categorySources, query, 4, 'category');
        count += fillResults(brandResults, brandSources, query, 4, 'brand');
        count += fillResults(productResults, productSources, query, 6, 'product');
        emptySearch.hidden = count > 0;
        searchDialog.querySelectorAll('.pk-search-view').forEach(function (link) { link.href = '#'; });
    }
    var desktopForm = document.querySelector('.pk-header .pk-search');
    var desktopInput = desktopForm.querySelector('input[type="search"]');
    var desktopResults = searchDialog.querySelector('.pk-search-results').cloneNode(true);
    desktopResults.querySelectorAll('[id]').forEach(function (element) { element.removeAttribute('id'); });
    desktopResults.id = 'pk-desktop-search-results';
    desktopResults.classList.add('pk-desktop-search-results');
    desktopResults.hidden = true;
    desktopInput.setAttribute('aria-controls', desktopResults.id);
    desktopForm.appendChild(desktopResults);
    function openDesktopSearch() {
        if (mobileSize.matches) return;
        closeAll();
        var query = normalize(desktopInput.value);
        var count = fillResults(desktopResults.querySelector('.pk-search-category-grid'), categorySources, query, 4, 'category');
        count += fillResults(desktopResults.querySelector('.pk-search-brand-grid'), brandSources, query, 4, 'brand');
        count += fillResults(desktopResults.querySelector('.pk-search-product-grid'), productSources, query, 6, 'product');
        desktopResults.querySelector('.pk-search-empty').hidden = count > 0;
        desktopResults.hidden = false;
        desktopResults.scrollTop = 0;
    }
    function closeDesktopSearch() { desktopResults.hidden = true; }
    desktopInput.addEventListener('focus', openDesktopSearch);
    desktopInput.addEventListener('click', function () { if (desktopResults.hidden) openDesktopSearch(); });
    desktopInput.addEventListener('input', openDesktopSearch);
    desktopForm.addEventListener('focusout', function (event) {
        if (!desktopForm.contains(event.relatedTarget)) closeDesktopSearch();
    });
    desktopForm.addEventListener('keydown', function (event) {
        if (event.key === 'Escape' && !desktopResults.hidden) {
            event.preventDefault();
            desktopInput.focus();
            closeDesktopSearch();
        }
    });
    document.addEventListener('pointerdown', function (event) {
        if (!desktopForm.contains(event.target)) closeDesktopSearch();
    });
    mobileSize.addEventListener('change', closeDesktopSearch);
    searchToggle.addEventListener('click', function () {
        if (!mobileSize.matches) return;
        closeAll();
        if (drawer.open) drawer.close();
        updateSearch();
        searchDialog.showModal();
        document.documentElement.classList.add('pk-menu-open');
        searchToggle.setAttribute('aria-expanded', 'true');
        searchInput.focus();
    });
    searchInput.addEventListener('input', updateSearch);
    clearSearch.addEventListener('click', function () { searchInput.value = ''; updateSearch(); searchInput.focus(); });
    searchDialog.querySelector('.pk-search-close').addEventListener('click', function () { searchDialog.close(); });
    searchDialog.addEventListener('close', function () {
        if (!drawer.open) document.documentElement.classList.remove('pk-menu-open');
        searchToggle.setAttribute('aria-expanded', 'false');
        if (mobileSize.matches) searchToggle.focus();
    });
    mobileSize.addEventListener('change', function () {
        closeAll();
        if (drawer.open) drawer.close();
        if (searchDialog.open) searchDialog.close();
    });
}());

(function () {
    'use strict';
    var form = document.querySelector('.pk-newsletter-form');
    if (!form) return;
    form.addEventListener('submit', function (event) {
        event.preventDefault();
    });
}());

(function () {
    'use strict';
    var dialog = document.getElementById('pk-age-dialog');
    if (!dialog) return;
    var key = 'pk-age-decision-v1';
    var decision;
    try { decision = sessionStorage.getItem(key); } catch (_) {}
    if (decision === 'allow') return;

    var title = dialog.querySelector('h2');
    var description = dialog.querySelector('p');
    function denyAccess() {
        title.textContent = 'دسترسی به فروشگاه محدود است';
        description.textContent = 'مشاهده محصولات فقط برای افراد ۱۸ سال یا بیشتر امکان‌پذیر است.';
        dialog.querySelector('.pk-age-actions').hidden = true;
        title.tabIndex = -1;
        title.focus();
    }
    function remember(value) {
        try { sessionStorage.setItem(key, value); } catch (_) {}
    }
    dialog.addEventListener('cancel', function (event) { event.preventDefault(); });
    dialog.querySelector('[data-age-allow]').addEventListener('click', function () {
        remember('allow');
        dialog.close();
        document.documentElement.classList.remove('pk-age-locked');
    });
    dialog.querySelector('[data-age-deny]').addEventListener('click', function () {
        remember('deny');
        denyAccess();
    });
    dialog.showModal();
    document.documentElement.classList.add('pk-age-locked');
    if (decision === 'deny') denyAccess();
}());
