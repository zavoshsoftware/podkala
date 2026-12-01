(() => {
    const page = document.querySelector(".preview-product");
    if (!page) return;

    const thumbnails = [...page.querySelectorAll("[data-thumb]")];
    const colors = [...page.querySelectorAll("[data-color]")];
    const colorName = page.querySelector(".preview-color-name");
    const status = page.querySelector(".preview-status");
    let toastTimer;
    function showToast(message) {
        clearTimeout(toastTimer);
        status.textContent = message;
        status.classList.add("is-visible");
        toastTimer = setTimeout(() => {
            status.classList.remove("is-visible");
            status.textContent = "";
        }, 3500);
    }
    page.querySelector(".preview-review-form").addEventListener("submit", event => {
        event.preventDefault();
        showToast("نظر شما ثبت شد");
    });

    const [main] = [...page.querySelectorAll("[data-gallery]")].map(stage => {
        const track = stage.querySelector(".preview-track");
        const buttons = [...stage.querySelectorAll("[data-move]")];
        const index = () => Math.round(Math.abs(track.scrollLeft) / (track.clientWidth || 1));
        function move(target, immediate = false) {
            const next = Math.max(0, Math.min(track.children.length - 1, target));
            track.scrollTo({
                left: -next * track.clientWidth,
                behavior: immediate || matchMedia("(prefers-reduced-motion: reduce)").matches ? "auto" : "smooth"
            });
        }
        buttons.forEach(button => button.addEventListener("click", () => move(index() + Number(button.dataset.move))));
        return { track, index, move };
    });

    main.track.addEventListener("scroll", () => {
        thumbnails.forEach(button => button.setAttribute("aria-pressed", String(Number(button.dataset.thumb) === main.index())));
    }, { passive: true });
    thumbnails.forEach(button => button.addEventListener("click", () => main.move(Number(button.dataset.thumb))));
    const more = page.querySelector(".preview-more");
    more.addEventListener("click", () => {
        more.parentElement.classList.add("is-expanded");
        more.setAttribute("aria-expanded", "true");
        const extra = thumbnails[3];
        extra.focus({ preventScroll: true });
        more.hidden = true;
        extra.scrollIntoView({ block: "nearest", inline: "nearest" });
    });

    main.track.addEventListener("pointermove", event => {
        if (event.pointerType !== "mouse") return;
        const slide = event.target.closest(".preview-slide");
        if (!slide) return;
        const bounds = slide.getBoundingClientRect();
        slide.style.setProperty("--zoom-x", ((event.clientX - bounds.left) / bounds.width * 100) + "%");
        slide.style.setProperty("--zoom-y", ((event.clientY - bounds.top) / bounds.height * 100) + "%");
    });

    let selected = colors[0];
    function showColor(button) {
        colorName.textContent = button.getAttribute("aria-label");
        colorName.classList.toggle("is-preview", button !== selected);
    }
    colors.forEach(button => {
        button.addEventListener("pointerenter", () => showColor(button));
        button.addEventListener("pointerleave", () => showColor(selected));
        button.addEventListener("focus", () => showColor(button));
        button.addEventListener("blur", () => showColor(selected));
        button.addEventListener("click", () => {
            selected = button;
            colors.forEach(option => option.setAttribute("aria-pressed", String(option === selected)));
            showColor(selected);
            main.move(Number(selected.dataset.color));
        });
    });

    const quantity = page.querySelector(".preview-quantity output");
    let count = 1;
    page.querySelectorAll("[data-step]").forEach(button => button.addEventListener("click", () => {
        count = Math.max(1, count + Number(button.dataset.step));
        quantity.value = count.toLocaleString("fa-IR");
    }));
    page.querySelector(".preview-add").addEventListener("click", () => {
        showToast("به سبد خرید اضافه شد.");
    });
    const heart = page.querySelector(".preview-heart");
    heart.addEventListener("click", () => {
        const active = heart.getAttribute("aria-pressed") !== "true";
        heart.setAttribute("aria-pressed", String(active));
        showToast(active ? "به علاقه‌مندی اضافه شد." : "از علاقه‌مندی حذف شد.");
    });
    const related = page.querySelector(".preview-related-slider");
    const mobile = matchMedia("(max-width: 767.98px)");
    const cardCount = related.querySelectorAll(".swiper-slide").length;
    let relatedSwiper;
    function syncRelatedSlider() {
        const shouldSlide = mobile.matches || cardCount > 4;
        if (shouldSlide && !relatedSwiper && typeof Swiper === "function") {
            relatedSwiper = new Swiper(related, {
                slidesPerView: mobile.matches ? 1.65 : 4,
                spaceBetween: 14,
                grabCursor: true,
                a11y: { slideLabelMessage: "{{index}} از {{slidesLength}}" }
            });
        } else if (shouldSlide && relatedSwiper) {
            relatedSwiper.params.slidesPerView = mobile.matches ? 1.65 : 4;
            relatedSwiper.update();
        } else if (relatedSwiper) {
            relatedSwiper.destroy(true, true);
            relatedSwiper = null;
        }
    }
    mobile.addEventListener("change", syncRelatedSlider);
    syncRelatedSlider();
    related.addEventListener("click", event => {
        const button = event.target.closest(".pk-list-action");
        if (!button) return;
        if (button.classList.contains("pk-list-add")) {
            showToast("به سبد خرید اضافه شد.");
            return;
        }
        const active = button.getAttribute("aria-pressed") !== "true";
        button.setAttribute("aria-pressed", String(active));
        showToast(active ? "به علاقه‌مندی اضافه شد." : "از علاقه‌مندی حذف شد.");
    });
})();
