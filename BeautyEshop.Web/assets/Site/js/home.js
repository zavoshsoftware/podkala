(function () {
    'use strict';
    var element = document.getElementById('pk-home-slider');
    if (!element || typeof Swiper === 'undefined') return;
    var reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
    var slider = new Swiper(element, {
        slidesPerView: 1,
        loop: true,
        speed: reducedMotion.matches ? 0 : 650,
        autoplay: { delay: 5000, disableOnInteraction: false, pauseOnMouseEnter: true },
        navigation: false,
        pagination: false,
        scrollbar: false,
        a11y: { enabled: true, containerRoleDescriptionMessage: 'اسلایدر', itemRoleDescriptionMessage: 'اسلاید', slideLabelMessage: '{{index}} از {{slidesLength}}' }
    });
    function updateMotion() {
        slider.params.speed = reducedMotion.matches ? 0 : 650;
        if (reducedMotion.matches || element.contains(document.activeElement)) slider.autoplay.stop();
        else slider.autoplay.start();
    }
    element.addEventListener('focusin', function () { slider.autoplay.stop(); });
    element.addEventListener('focusout', function (event) {
        if (!element.contains(event.relatedTarget) && !reducedMotion.matches) slider.autoplay.start();
    });
    reducedMotion.addEventListener('change', updateMotion);
    updateMotion();
}());

(function () {
    'use strict';
    var element = document.getElementById('pk-category-slider');
    if (!element || typeof Swiper === 'undefined') return;
    var mobile = window.matchMedia('(max-width: 767.98px)');
    var reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
    var slider = null;
    function updateCategories() {
        if (mobile.matches && !slider) {
            element.classList.add('swiper');
            slider = new Swiper(element, {
                slidesPerView: 1,
                spaceBetween: 14,
                speed: reducedMotion.matches ? 0 : 350,
                allowTouchMove: true,
                loop: false,
                autoplay: false,
                navigation: {
                    prevEl: document.querySelector('.pk-category-prev'),
                    nextEl: document.querySelector('.pk-category-next')
                },
                pagination: false,
                a11y: { enabled: true, prevSlideMessage: 'دسته‌بندی‌های قبلی', nextSlideMessage: 'دسته‌بندی‌های بعدی', slideLabelMessage: 'صفحه {{index}} از {{slidesLength}}' }
            });
        } else if (!mobile.matches && slider) {
            slider.destroy(true, true);
            slider = null;
            element.classList.remove('swiper');
        }
    }
    mobile.addEventListener('change', updateCategories);
    updateCategories();
}());

(function () {
    'use strict';
    document.querySelectorAll('.pk-products-section').forEach(function (section) {
    var cards = Array.from(section.querySelectorAll('.pk-product-card'));
    var filters = Array.from(section.querySelectorAll('[data-product-filter]'));
    var status = section.querySelector('.pk-products-status');
    var filter = 'all';
    var productSlider = null;
    var sliderElement = section.querySelector('.pk-products-grid');
    if (!sliderElement) return;
    var wrapper = sliderElement.querySelector('.swiper-wrapper');
    if (!wrapper) return;
    var currentSize = 0;
    function visibleCount() { return window.innerWidth >= 1100 ? 4 : window.innerWidth >= 768 ? 3 : window.innerWidth >= 360 ? 2 : 1; }
    function render() {
        if (productSlider) { productSlider.destroy(true, true); productSlider = null; }
        var matches = cards.filter(function (card) {
            if (card.dataset.tabs) return card.dataset.tabs.split(' ').indexOf(filter) !== -1;
            return filter === 'all' || (filter === 'new' ? card.dataset.new === 'true' : card.dataset.installment === 'true');
        });
        wrapper.replaceChildren();
        matches.forEach(function (card) { card.hidden = false; wrapper.appendChild(card); });
        currentSize = visibleCount();
        var useSlider = matches.length > currentSize && typeof Swiper !== 'undefined';
        sliderElement.classList.toggle('pk-products-static', !useSlider);
        section.querySelectorAll('.pk-products-prev, .pk-products-next').forEach(function (button) { button.hidden = !useSlider; });
        var perView = currentSize;
        if (useSlider) {
            productSlider = new Swiper(sliderElement, {
                slidesPerView: perView,
                slidesPerGroup: 1,
                spaceBetween: window.innerWidth < 768 ? 10 : 16,
                loop: false,
                rewind: true,
                watchOverflow: true,
                speed: window.matchMedia('(prefers-reduced-motion: reduce)').matches ? 0 : 400,
                allowTouchMove: true,
                autoplay: false,
                pagination: false,
                scrollbar: false,
                navigation: { prevEl: section.querySelector('.pk-products-prev'), nextEl: section.querySelector('.pk-products-next') },
                a11y: { enabled: true, prevSlideMessage: 'کارت‌های قبلی', nextSlideMessage: 'کارت‌های بعدی', slideLabelMessage: '{{index}} از {{slidesLength}}' }
            });
        }
    }
    window.addEventListener('resize', function () { if (visibleCount() !== currentSize) render(); });
    filters.forEach(function (button) {
        button.addEventListener('click', function () {
            filter = button.dataset.productFilter;
            filters.forEach(function (other) { other.setAttribute('aria-pressed', String(other === button)); });
            render();
        });
    });
    section.addEventListener('click', function (event) {
        var button = event.target.closest('.pk-product-favorite, .pk-product-add');
        if (button) window.pkStore.act(button, function (message) {
            status.textContent = message;
            status.classList.remove('visually-hidden');
            status.classList.add('alert', 'alert-secondary');
            clearTimeout(status.dismissTimer);
            status.dismissTimer = setTimeout(function () {
                status.classList.add('visually-hidden');
            }, 3500);
        });
    });
    render();
    });
}());

(function () {
    'use strict';
    var element = document.getElementById('pk-articles-slider');
    if (!element || typeof Swiper === 'undefined') return;
    new Swiper(element, {
        slidesPerView: 1.15,
        spaceBetween: 12,
        speed: window.matchMedia('(prefers-reduced-motion: reduce)').matches ? 0 : 350,
        watchOverflow: true,
        grabCursor: true,
        navigation: false,
        pagination: { el: element.querySelector('.pk-articles-pagination'), clickable: true },
        breakpoints: {
            480: { slidesPerView: 1.6, spaceBetween: 12 },
            768: { slidesPerView: 3, spaceBetween: 16 },
            1024: { slidesPerView: 4, spaceBetween: 16, pagination: { enabled: false } }
        },
        a11y: { enabled: true, containerRoleDescriptionMessage: 'اسلایدر مقالات', slideLabelMessage: '{{index}} از {{slidesLength}}' }
    });
}());
