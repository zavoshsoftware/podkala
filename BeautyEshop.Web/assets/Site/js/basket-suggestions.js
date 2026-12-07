(() => {
    const section = document.querySelector("[data-basket-suggestions]");
    if (!section) return;
    const slider = section.querySelector(".preview-related-slider");
    if (!slider) return;
    const status = section.querySelector("[data-basket-suggestion-status]");
    const mobile = matchMedia("(max-width: 767.98px)");
    const count = slider.querySelectorAll(".swiper-slide").length;
    let swiper;
    let timeout;

    function syncSlider() {
        const shouldSlide = count > 0 && (mobile.matches || count > 4);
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
        window.pkStore.act(button, message => {
            status.textContent = message;
            status.classList.add("is-visible");
            clearTimeout(timeout);
            timeout = setTimeout(() => status.classList.remove("is-visible"), 3500);
            if (button.classList.contains("pk-list-add") && message === "به سبد خرید اضافه شد.")
                setTimeout(() => location.reload(), 700);
        });
    });
})();
