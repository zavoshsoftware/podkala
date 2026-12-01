(() => {
    const defaults = { "xros-mini": 1, "xros-nano": 1 };
    const number = new Intl.NumberFormat("fa-IR");
    const page = document.querySelector(".pk-basket-page");
    const badges = document.querySelectorAll("[data-basket-count]");
    const quantities = { ...defaults };
    let discountRate = 0;
    let checkout = false;
    const money = amount => number.format(amount) + " تومان";
    const cards = page ? [...page.querySelectorAll("[data-basket-item]")] : [];
    const invoice = page ? [...page.querySelectorAll("[data-checkout-item]")] : [];
    function render() {
        const count = Object.values(quantities).reduce((sum, quantity) => sum + quantity, 0);
        badges.forEach(badge => {
            badge.textContent = number.format(count);
            badge.closest("a").setAttribute("aria-label", "سبد خرید، " + number.format(count) + " کالا");
        });
        if (!page) return;

        let total = 0;
        cards.forEach(card => {
            const quantity = quantities[card.dataset.basketItem];
            const lineTotal = quantity * Number(card.dataset.price);
            total += lineTotal;
            card.hidden = !quantity;
            card.querySelector("[data-item-quantity]").value = number.format(quantity);
            card.querySelector("[data-item-total]").textContent = money(lineTotal);
            card.querySelector('[data-quantity="-1"]').disabled = quantity <= 1;
            card.querySelector('[data-quantity="1"]').disabled = quantity >= 99;
        });
        invoice.forEach((row, index) => {
            const quantity = quantities[row.dataset.checkoutItem];
            row.hidden = quantity === 0;
            row.querySelector("[data-checkout-quantity]").textContent = quantity > 1 ? "× " + number.format(quantity) : "";
            row.querySelector("[data-checkout-price]").textContent = money(quantity * Number(cards[index].dataset.price));
        });
        if (count === 0) checkout = false;
        page.querySelector("[data-basket-empty]").hidden = count > 0;
        page.querySelector("[data-basket-filled]").hidden = count === 0 || checkout;
        page.querySelector("[data-basket-checkout]").hidden = !checkout;
        page.querySelector("[data-basket-suggestions]").hidden = checkout;
        const basketStep = page.querySelector('[data-step="basket"]');
        const checkoutStep = page.querySelector('[data-step="checkout"]');
        basketStep.classList.toggle("is-complete", checkout);
        basketStep.querySelector(".pk-basket-check").hidden = !checkout;
        basketStep.removeAttribute("aria-current");
        checkoutStep.removeAttribute("aria-current");
        (checkout ? checkoutStep : basketStep).setAttribute("aria-current", "step");

        const discount = Math.round(total * discountRate);
        const payable = total - discount;
        page.querySelector("[data-checkout-discount-row]").hidden = discount === 0;
        page.querySelector("[data-checkout-discount]").textContent = money(discount);
        page.querySelector("[data-checkout-total]").textContent = money(payable);
        page.querySelector("[data-basket-subtotal]").textContent = money(total);
        page.querySelector("[data-basket-discount-total]").textContent = money(discount);
        page.querySelector("[data-basket-total]").textContent = money(payable);
        page.querySelector("[data-basket-installment]").textContent = "۴ قسط " + money(Math.round(payable / 4));
    }

    render();
    if (!page) return;

    page.addEventListener("click", event => {
        const button = event.target.closest("[data-remove], [data-quantity]");
        if (!button) return;
        const id = button.closest("[data-basket-item]").dataset.basketItem;
        const remove = button.matches("[data-remove]");
        quantities[id] = remove ? 0 : Math.max(1, Math.min(99, quantities[id] + Number(button.dataset.quantity)));
        render();
        if (remove) {
            (page.querySelector("[data-basket-item]:not([hidden]) [data-remove]") ||
                page.querySelector("[data-basket-empty] a")).focus({ preventScroll: true });
        }
    });
    const status = page.querySelector(".pk-basket-status");
    page.querySelector(".pk-basket-discount").addEventListener("submit", event => {
        event.preventDefault();
        const code = page.querySelector("#basket-discount").value.trim().toUpperCase();
        if (code !== "POD10") {
            status.textContent = "کد تخفیف معتبر نیست.";
            return;
        }
        discountRate = 0.1;
        render();
        status.textContent = "کد تخفیف اعمال شد.";
    });
    const continueButton = page.querySelector("[data-basket-continue]");
    continueButton.addEventListener("click", () => {
        checkout = true;
        render();
        page.querySelector("#basket-checkout-title").focus();
    });
    const cities = {
        "تهران": ["تهران", "شهریار", "اسلامشهر"],
        "البرز": ["کرج", "فردیس", "نظرآباد"],
        "اصفهان": ["اصفهان", "کاشان", "نجف‌آباد"],
        "خراسان رضوی": ["مشهد", "نیشابور", "سبزوار"],
        "فارس": ["شیراز", "مرودشت", "جهرم"]
    };
    const province = page.querySelector("#checkout-province");
    const city = page.querySelector("#checkout-city");
    Object.keys(cities).forEach(name => province.add(new Option(name, name)));
    function syncCities() {
        const selected = city.value;
        const options = cities[province.value] || [];
        city.replaceChildren(new Option(options.length ? "انتخاب شهر" : "ابتدا استان را انتخاب کنید", ""));
        options.forEach(name => city.add(new Option(name, name)));
        city.value = options.includes(selected) ? selected : "";
        city.disabled = options.length === 0;
    }
    province.addEventListener("change", syncCities);
    syncCities();
    page.querySelector(".pk-checkout-form").addEventListener("submit", event => {
        event.preventDefault();
    });
})();
