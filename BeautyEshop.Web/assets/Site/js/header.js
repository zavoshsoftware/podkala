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
    function searchUrl(value) {
        return desktopForm.action + (value ? '?searchParam=' + encodeURIComponent(value) : '');
    }
    function fillResults(container, sources, query, limit, kind) {
        container.textContent = '';
        sources.filter(function (source) { return normalize(source.textContent).includes(query); }).slice(0, limit).forEach(function (source) {
            var li = document.createElement('li');
            var link = document.createElement('a');
            var text = kind === 'category' ? source.textContent : source.querySelector('strong').textContent;
            link.href = source.href || searchUrl(text);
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
    var runningSearch;
    function fetchResults(value, root) {
        runningSearch?.abort();
        if (!value) return;
        var controller = new AbortController();
        runningSearch = controller;
        var endpoint = document.getElementById('pk-store-actions').dataset.search;
        var url = new URL(endpoint, location.href);
        url.searchParams.set('searchParam', value);
        url.searchParams.set('totalCount', '6');
        fetch(url, { signal: controller.signal }).then(function (response) {
            if (!response.ok) throw new Error('Search failed');
            return response.json();
        }).then(function (groups) {
            if (controller.signal.aborted) return;
            var count = 0;
            ['category', 'brand', 'product'].forEach(function (kind, index) {
                var container = root.querySelector('.pk-search-' + kind + '-grid');
                var group = groups.find(function (result) { return result.SearchType === index + 1; });
                container.replaceChildren();
                (group?.SearchItems || []).forEach(function (item) {
                    var li = document.createElement('li');
                    var link = document.createElement('a');
                    var label = document.createElement('span');
                    link.href = item.Url;
                    label.textContent = item.Title;
                    if (kind === 'product' && item.ImageUrl) {
                        var image = document.createElement('img');
                        image.className = 'pk-icon-tile';
                        image.src = item.ImageUrl;
                        image.alt = '';
                        link.appendChild(image);
                    }
                    if (kind === 'category') {
                        var arrow = document.createElement('span');
                        arrow.className = 'pk-search-category-arrow';
                        arrow.setAttribute('aria-hidden', 'true');
                        arrow.textContent = '‹';
                        link.appendChild(arrow);
                    }
                    link.appendChild(label);
                    li.appendChild(link);
                    container.appendChild(li);
                });
                container.closest('section').hidden = !container.children.length;
                count += container.children.length;
            });
            root.querySelector('.pk-search-empty').hidden = count > 0;
        }).catch(function () {});
    }
    function updateSearch() {
        var value = searchInput.value.trim();
        var query = normalize(value);
        clearSearch.hidden = !value;
        var count = fillResults(categoryResults, categorySources, query, 4, 'category');
        count += fillResults(brandResults, brandSources, query, 4, 'brand');
        count += fillResults(productResults, productSources, query, 6, 'product');
        emptySearch.hidden = count > 0;
        searchDialog.querySelectorAll('.pk-search-view').forEach(function (link) { link.href = searchUrl(value); });
        fetchResults(value, searchDialog);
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
        desktopResults.querySelectorAll('.pk-search-view').forEach(function (link) { link.href = searchUrl(desktopInput.value.trim()); });
        desktopResults.hidden = false;
        desktopResults.scrollTop = 0;
        fetchResults(desktopInput.value.trim(), desktopResults);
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
    var status = document.getElementById('pk-newsletter-status');
    var submit = form.querySelector('button[type="submit"]');
    form.addEventListener('submit', async function (event) {
        event.preventDefault();
        if (submit.disabled) return;
        submit.disabled = true;
        try {
            var result = await window.pkStore.post(form.action, new FormData(form));
            status.textContent = result.message;
            if (result.success) form.reset();
        } catch (_) {
            status.textContent = 'ثبت انجام نشد. دوباره تلاش کنید.';
        } finally {
            submit.disabled = false;
        }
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

(() => {
    const endpoints = document.getElementById("pk-store-actions");
    if (!endpoints) return;
    const token = endpoints.querySelector("input");
    const favoriteSelector = ".pk-list-favorite, .pk-product-favorite, .preview-heart";

    async function post(url, fields) {
        const response = await fetch(url, { method: "POST", body: new URLSearchParams(fields) });
        if (!response.ok) throw new Error("Store request failed");
        return response.json();
    }

    function syncFavorite(id, selected) {
        document.querySelectorAll(favoriteSelector).forEach(button => {
            if (button.closest("[data-product-id]")?.dataset.productId === id)
                button.setAttribute("aria-pressed", String(selected));
        });
    }

    function syncFavorites() {
        if (!token || !document.querySelector(favoriteSelector)) return;
        fetch(endpoints.dataset.favorites).then(response => response.json()).then(ids => {
            if (Array.isArray(ids)) ids.forEach(id => syncFavorite(id, true));
        }).catch(() => {});
    }

    let cartDialog;
    function openCartDialog() {
        if (!cartDialog) {
            cartDialog = document.createElement("dialog");
            cartDialog.className = "pk-cart-dialog";
            cartDialog.setAttribute("aria-labelledby", "pk-cart-dialog-title");
            cartDialog.innerHTML =
                '<div class="pk-cart-dialog-icon" aria-hidden="true"><svg viewBox="0 0 24 24"><path d="m5 12.5 4.5 4.5L19 7.5" /></svg></div>' +
                '<h2 id="pk-cart-dialog-title">محصول به سبد خرید اضافه شد</h2>' +
                '<div class="pk-cart-dialog-actions">' +
                '<button type="button" class="pk-cart-continue">ادامه خرید</button>' +
                '<a class="pk-cart-checkout" href="' + endpoints.dataset.basket + '">پرداخت سفارش</a>' +
                '</div>';
            cartDialog.querySelector(".pk-cart-continue").addEventListener("click", () => cartDialog.close());
            cartDialog.addEventListener("click", event => { if (event.target === cartDialog) cartDialog.close(); });
            document.body.appendChild(cartDialog);
        }
        if (!cartDialog.open) cartDialog.showModal();
        cartDialog.querySelector(".pk-cart-checkout").focus();
    }

    syncFavorites();
    window.pkStore = {
        post,
        syncFavorites,
        async act(button, showMessage, options = {}) {
            const item = button.closest("[data-product-id]");
            if (!item || button.disabled) return;
            const productId = item.dataset.productId;
            const favorite = button.matches(favoriteSelector);
            const selected = button.getAttribute("aria-pressed") !== "true";
            if (favorite && !token) {
                showMessage("برای ثبت علاقه‌مندی وارد حساب کاربری شوید.");
                return;
            }
            button.setAttribute("aria-busy", "true");
            button.disabled = true;
            try {
                if (favorite) {
                    const result = await post(endpoints.dataset.like, {
                        productId, isLike: selected, __RequestVerificationToken: token.value
                    });
                    if (result !== "true") throw new Error("Favorite request failed");
                    syncFavorite(productId, selected);
                    showMessage(selected ? "به علاقه‌مندی‌ها اضافه شد." : "از علاقه‌مندی‌ها حذف شد.");
                } else {
                    const result = await post(endpoints.dataset.add, {
                        productId, quantity: options.quantity || 1, colorId: options.colorId || 0
                    });
                    if (result === "noColor") {
                        const link = item.querySelector("h3 a");
                        if (link) location.assign(link.href);
                        else showMessage("رنگ محصول را انتخاب کنید.");
                        return;
                    }
                    const basket = result.basketProducts?.[0];
                    if (!basket) {
                        showMessage("تعداد درخواستی در انبار موجود نیست.");
                        return;
                    }
                    document.querySelectorAll("[data-basket-count]").forEach(badge => {
                        badge.textContent = Number(basket.BasketCount).toLocaleString("fa-IR");
                    });
                    if (location.pathname.toLowerCase().startsWith("/basket")) showMessage("به سبد خرید اضافه شد.");
                    else openCartDialog();
                }
            } catch (_) {
                showMessage("عملیات انجام نشد. دوباره تلاش کنید.");
            } finally {
                button.removeAttribute("aria-busy");
                button.disabled = false;
            }
        }
    };
})();
(function () {
    'use strict';
    var errorNumber = 0;
    function requiredMessage(field) {
        if (field.dataset.requiredMessage) return field.dataset.requiredMessage;
        var names = {
            activationcode: 'کد تأیید', verificationcode: 'کد تأیید',
            firstname: 'نام', fname: 'نام', lastname: 'نام خانوادگی', lname: 'نام خانوادگی',
            fullname: 'نام و نام خانوادگی', usercellnumber: 'شماره موبایل',
            phonenumber: 'شماره موبایل', mobile: 'شماره موبایل',
            address: 'نشانی کامل', postal: 'کد پستی', postalcode: 'کد پستی',
            city: 'شهر', bank: 'روش پرداخت', coupon: 'کد تخفیف'
        };
        var key = (field.name || field.id || '').split('.').pop().replace(/[-_]/g, '').toLowerCase();
        var name = names[key];
        if (!name && field.labels && field.labels.length) {
            var label = field.labels[0].cloneNode(true);
            label.querySelectorAll('input, select, textarea, button, .pk-ss, .pk-field-error').forEach(function (child) { child.remove(); });
            name = label.textContent.replace(/[:：*]/g, '').replace(/\s+/g, ' ').trim();
        }
        name = name || field.getAttribute('aria-label') || 'اطلاعات خواسته‌شده';
        var action = field.tagName === 'SELECT' || field.type === 'radio' || field.type === 'checkbox' ? ' را انتخاب کنید.' : ' را وارد کنید.';
        return name + action;
    }
    function prepare(field) {
        if (!field.matches('input, select, textarea')) return;
        if (field.required) {
            field.dataset.pkRequired = 'true';
            field.setAttribute('aria-required', 'true');
            field.required = false;
        }
        field.setCustomValidity('');
    }
    function update(field, showError) {
        if (!field.matches('input, select, textarea') || !field.willValidate) return;
        prepare(field);
        var validity = field.validity;
        var message = '';
        var missing = !field.value;
        if (field.type === 'checkbox') missing = !field.checked;
        if (field.type === 'radio') missing = !Array.from((field.form || document).querySelectorAll('input[type="radio"]')).some(function (radio) { return radio.name === field.name && radio.checked; });
        if (field.dataset.pkRequired === 'true' && missing) message = requiredMessage(field);
        else if (validity.typeMismatch && field.type === 'email') message = 'نشانی ایمیل معتبر وارد کنید.';
        else if (validity.tooShort) message = 'تعداد کاراکترهای واردشده کافی نیست.';
        else if (validity.tooLong) message = 'تعداد کاراکترهای واردشده بیش از حد مجاز است.';
        else if (validity.rangeUnderflow || validity.rangeOverflow) message = 'مقدار واردشده خارج از محدودهٔ مجاز است.';
        else if (!validity.valid) message = 'لطفاً مقدار این فیلد را درست وارد کنید.';
        var error = field.dataset.pkValidationError && document.getElementById(field.dataset.pkValidationError);
        if (!message) {
            if (error) error.hidden = true;
            field.removeAttribute('aria-invalid');
            return true;
        }
        if (!showError && (!error || error.hidden)) return false;
        if (!error) {
            error = document.createElement('span');
            error.id = 'pk-field-error-' + (++errorNumber);
            error.className = 'pk-field-error';
            error.setAttribute('aria-live', 'polite');
            field.dataset.pkValidationError = error.id;
            field.setAttribute('aria-describedby', ((field.getAttribute('aria-describedby') || '') + ' ' + error.id).trim());
            var anchor = field.classList.contains('pk-ss-native') && field.nextElementSibling ? field.nextElementSibling : field;
            anchor.after(error);
        }
        error.textContent = message;
        error.hidden = false;
        field.setAttribute('aria-invalid', 'true');
        return false;
    }
    document.querySelectorAll('form').forEach(function (form) { form.noValidate = true; });
    document.addEventListener('submit', function (event) {
        var invalidFields = Array.from(event.target.elements).filter(function (field) { return update(field, true) === false; });
        if (!invalidFields.length) return;
        event.preventDefault();
        event.stopImmediatePropagation();
        var first = invalidFields[0];
        var focusTarget = first.classList.contains('pk-ss-native') && first.nextElementSibling ? first.nextElementSibling.querySelector('button') : first;
        if (focusTarget) focusTarget.focus();
    }, true);
    document.addEventListener('invalid', function (event) {
        event.preventDefault();
        update(event.target, true);
    }, true);
    ['input', 'change'].forEach(function (name) {
        document.addEventListener(name, function (event) { update(event.target, false); });
    });
    document.querySelectorAll('input, select, textarea').forEach(prepare);
    document.addEventListener('mouseover', function (event) { prepare(event.target); }, true);
}());
