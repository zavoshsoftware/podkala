(() => {
    const section = document.querySelector("[data-basket-suggestions]");
    const slider = section.querySelector(".preview-related-slider");
    const status = section.querySelector("[data-basket-suggestion-status]");
    const mobile = matchMedia("(max-width: 767.98px)");
    const count = slider.querySelectorAll(".swiper-slide").length;
    let swiper;
    let timeout;

    function syncSlider() {
        const shouldSlide = mobile.matches || count > 4;
        if (!shouldSlide) {
            swiper?.destroy(true, true);
            swiper = null;
            return;
        }
        if (!swiper && typeof Swiper === "function") {
            swiper = new Swiper(slider, {
                slidesPerView: 1.65,
                spaceBetween: 14,
                grabCursor: true,
                breakpoints: { 768: { slidesPerView: 4 } }
            });
        }
    }

    mobile.addEventListener("change", syncSlider);
    syncSlider();
    slider.addEventListener("click", event => {
        const button = event.target.closest(".pk-list-action");
        if (!button) return;
        if (button.classList.contains("pk-list-add")) {
            status.textContent = "به سبد خرید اضافه شد.";
        } else {
            const active = button.getAttribute("aria-pressed") !== "true";
            button.setAttribute("aria-pressed", String(active));
            status.textContent = active ? "به علاقه‌مندی اضافه شد." : "از علاقه‌مندی حذف شد.";
        }
        status.classList.add("is-visible");
        clearTimeout(timeout);
        timeout = setTimeout(() => status.classList.remove("is-visible"), 3500);
    });
})();
