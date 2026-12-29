(() => {
    const page = document.querySelector(".pk-basket-page");
    if (!page) return;

    const number = new Intl.NumberFormat("fa-IR");
    const money = amount => number.format(amount) + " تومان";
    const cards = [...page.querySelectorAll("[data-basket-item]")];
    const form = page.querySelector(".pk-checkout-form");
    const basketStatus = page.querySelector(".pk-basket-status");
    const checkoutStatus = form.querySelector("[data-checkout-status]");
    let checkout = page.dataset.customer === "true" && new URLSearchParams(location.search).get("step") === "checkout";
    let basketBusy = false;
    let invoiceRequest = 0;
    const snapp = form.querySelector('[name="bank"][value="snapp"]');
    const submit = form.querySelector('button[type="submit"]');
    let submitting = false;

    function updatePaymentButton() {
        const available = form.querySelector('[name="bank"]:enabled');
        submit.disabled = submitting || !available || (snapp && snapp.disabled && snapp.checked);
    }

    function showSnappOffer(offer) {
        const title = offer?.title_message?.trim();
        const description = offer?.description?.trim();
        const eligible = offer?.eligible === true && !!title && !!description;
        snapp.disabled = !eligible;
        snapp.closest("label").hidden = !eligible;
        page.querySelector(".pk-basket-installment").hidden = !eligible;
        if (eligible) {
            setText("[data-snapp-title]", title);
            setText("[data-snapp-checkout-title]", title);
            setText("[data-snapp-url]", description);
            setText("[data-basket-installment]", description);
        } else if (snapp.checked) {
            snapp.checked = false;
            const fallback = form.querySelector('[name="bank"]:enabled');
            if (fallback) fallback.checked = true;
        }
        if (!form.querySelector('[name="bank"]:checked') && eligible) snapp.checked = true;
        form.querySelector("[data-no-gateway]").hidden = !!form.querySelector('[name="bank"]:enabled');
        updatePaymentButton();
    }

    async function updateSnappOffer(amount, request) {
        try {
            const note = form.querySelector("[data-snapp-url]");
            const response = await fetch(note.dataset.snappUrl, {
                method: "POST",
                body: new URLSearchParams({ total: amount })
            });
            if (!response.ok) throw new Error("Snapp request failed");
            const data = await response.json();
            const result = typeof data === "string" ? JSON.parse(data) : data;
            if (request === invoiceRequest) showSnappOffer(result?.successful === true ? result.response : null);
        } catch (_) {
            if (request === invoiceRequest) showSnappOffer(null);
        }
    }

    function setText(selector, text) {
        const element = page.querySelector(selector);
        if (element) element.textContent = text;
    }

    async function updateInvoice() {
        const request = ++invoiceRequest;
        if (snapp) {
            snapp.disabled = true;
            snapp.closest("label").hidden = true;
            page.querySelector(".pk-basket-installment").hidden = true;
            form.querySelector("[data-no-gateway]").hidden = true;
            updatePaymentButton();
        }
        try {
            const url = new URL(page.dataset.invoice, location.href);
            url.searchParams.set("immediateDelivery", form.elements.immediateDelivery.value);
            url.searchParams.set("isUseWalletCheckbox", "false");
            const response = await fetch(url);
            if (!response.ok) throw new Error("Invoice request failed");
            const invoice = await response.json();
            if (request !== invoiceRequest) return;
            setText("[data-basket-subtotal]", invoice.SubTotal);
            setText("[data-basket-discount-total]", invoice.DiscountAmount);
            setText("[data-basket-total]", invoice.Total);
            setText("[data-checkout-discount]", invoice.DiscountAmount);
            setText("[data-checkout-total]", invoice.Total);
            if (snapp) updateSnappOffer(invoice.PayableAmount, request);
            page.querySelector("[data-checkout-discount-row]").hidden = !Number(invoice.DiscountAmount.replace(/[^0-9]/g, ""));
        } catch (_) {
            if (request !== invoiceRequest) return;
            if (snapp) showSnappOffer(null);
            (checkout ? checkoutStatus : basketStatus).textContent = "دریافت مبلغ سفارش انجام نشد.";
        }
    }

    function render() {
        let count = 0;
        cards.forEach((card, index) => {
            const quantity = Number(card.dataset.quantityValue);
            if (quantity) count++;
            card.hidden = !quantity;
            const total = money(quantity * Number(card.dataset.price));
            card.querySelector("[data-item-quantity]").value = number.format(quantity);
            card.querySelector("[data-item-total]").textContent = total;
            card.querySelector('[data-quantity="-1"]').disabled = quantity <= 1;
            card.querySelector('[data-quantity="1"]').disabled = quantity >= Number(card.dataset.stock);
            const row = page.querySelectorAll("[data-checkout-item]")[index];
            row.hidden = !quantity;
            row.querySelector("[data-checkout-quantity]").textContent = quantity > 1 ? "× " + number.format(quantity) : "";
            row.querySelector("[data-checkout-price]").textContent = total;
            const swatch = card.querySelector("[data-swatch]");
            if (swatch && /^#?[a-f0-9]{3}([a-f0-9]{3})?$/i.test(swatch.dataset.swatch))
                swatch.style.backgroundColor = "#" + swatch.dataset.swatch.replace(/^#/, "");
        });
        document.querySelectorAll("[data-basket-count]").forEach(badge => { badge.textContent = number.format(count); });
        if (!count) checkout = false;
        page.querySelector("[data-basket-empty]").hidden = count > 0;
        page.querySelector("[data-basket-filled]").hidden = !count || checkout;
        page.querySelector("[data-basket-checkout]").hidden = !checkout;
        page.querySelector("[data-basket-suggestions]").hidden = checkout;
        const basketStep = page.querySelector('[data-step="basket"]');
        const checkoutStep = page.querySelector('[data-step="checkout"]');
        basketStep.classList.toggle("is-complete", checkout);
        basketStep.querySelector(".pk-basket-check").hidden = !checkout;
        basketStep.removeAttribute("aria-current");
        checkoutStep.removeAttribute("aria-current");
        (checkout ? checkoutStep : basketStep).setAttribute("aria-current", "step");
        if (count) updateInvoice();
    }

    page.querySelector(".pk-basket-items").addEventListener("click", async event => {
        const button = event.target.closest("[data-remove], [data-quantity]");
        if (!button || basketBusy) return;
        const card = button.closest("[data-basket-item]");
        const id = card.dataset.basketItem;
        const remove = button.matches("[data-remove]");
        const quantity = remove ? 0 : Number(card.dataset.quantityValue) + Number(button.dataset.quantity);
        basketBusy = true;
        try {
            const result = await window.pkStore.post(remove ? page.dataset.removeUrl : page.dataset.update,
                remove ? { code: id } : { productId: id, qty: quantity });
            if (!Array.isArray(result)) throw new Error("Basket update failed");
            card.dataset.quantityValue = quantity;
            basketStatus.textContent = "";
            render();
        } catch (_) {
            basketStatus.textContent = "تغییر سبد خرید انجام نشد. موجودی کالا را بررسی کنید.";
        } finally {
            basketBusy = false;
        }
    });

    page.querySelector(".pk-basket-discount").addEventListener("submit", async event => {
        event.preventDefault();
        if (basketBusy) return;
        basketBusy = true;
        try {
            const result = await window.pkStore.post(page.dataset.coupon, new FormData(event.currentTarget));
            basketStatus.textContent = result.basketProducts?.length
                ? "کد تخفیف اعمال شد." : "کد تخفیف برای این سفارش قابل استفاده نیست.";
            updateInvoice();
        } catch (_) {
            basketStatus.textContent = "بررسی کد تخفیف انجام نشد.";
        } finally {
            basketBusy = false;
        }
    });

    page.querySelector("[data-basket-continue]").addEventListener("click", () => {
        if (basketBusy) return;
        if (page.dataset.customer !== "true") {
            location.assign(page.dataset.login);
            return;
        }
        checkout = true;
        render();
        page.querySelector("#basket-checkout-title").focus();
    });
    page.querySelector('[data-step="basket"]').addEventListener("click", () => {
        checkout = false;
        render();
    });

    const province = page.querySelector("#checkout-province");
    const city = page.querySelector("#checkout-city");
    const courier = form.querySelector('[name="immediateDelivery"][value="true"]');
    function updateCourierAvailability() {
        courier.disabled = city.disabled || city.selectedOptions[0]?.dataset.courier !== "true";
        if (courier.disabled && courier.checked) {
            form.elements.immediateDelivery.value = "false";
            updateInvoice();
        }
    }

    city.addEventListener("input", updateCourierAvailability);
    city.addEventListener("change", updateCourierAvailability);
    window.addEventListener("pageshow", updateCourierAvailability);
    let cityRequest = 0;
    province.addEventListener("change", async () => {
        const request = ++cityRequest;
        city.disabled = true;
        city.replaceChildren(new Option("انتخاب شهر", ""));
        updateCourierAvailability();
        if (!province.value) return;
        try {
            const url = new URL(page.dataset.cities, location.href);
            url.searchParams.set("id", province.value);
            const response = await fetch(url);
            if (!response.ok) throw new Error("City request failed");
            const options = await response.json();
            if (request !== cityRequest) return;
            options.forEach(item => {
                const option = new Option(item.Text, item.Value);
                option.dataset.courier = String(item.CanUseCourier);
                city.add(option);
            });
            city.value = "";
            city.disabled = !options.length;
            updateCourierAvailability();
            checkoutStatus.textContent = options.length ? "" : "شهری برای این استان ثبت نشده است.";
        } catch (_) {
            checkoutStatus.textContent = "دریافت فهرست شهرها انجام نشد.";
        }
    });

    form.addEventListener("change", event => {
        if (event.target.name === "immediateDelivery") updateInvoice();
        if (event.target.name === "bank") updatePaymentButton();
    });
    form.addEventListener("submit", async event => {
        event.preventDefault();
        updateCourierAvailability();
        if (submit.disabled) return;
        if (!city.value || !form.querySelector('[name="bank"]:checked')) {
            checkoutStatus.textContent = "شهر و روش پرداخت را انتخاب کنید.";
            return;
        }
        submitting = true;
        updatePaymentButton();
        try {
            const result = await window.pkStore.post(form.action, new FormData(form));
            if (result.url) {
                location.assign(result.url);
                return;
            }
            if (typeof result === "string" && result.startsWith("nonstock|")) {
                checkoutStatus.textContent = "موجودی بعضی از کالاهای سبد تغییر کرده است.";
            } else if (result === "invalid-delivery") {
                checkoutStatus.textContent = "ارسال با پیک فقط برای شهر تهران امکان‌پذیر است.";
            } else if (result === "invalid-address") {
                checkoutStatus.textContent = "اطلاعات دریافت‌کننده و کد پستی را بررسی کنید.";
            } else if (result === "unavailable-with-discount") {
                checkoutStatus.textContent = "این روش پرداخت با کد تخفیف قابل استفاده نیست.";
            } else {
                checkoutStatus.textContent = "ثبت سفارش انجام نشد.";
            }
        } catch (_) {
            checkoutStatus.textContent = "ثبت سفارش انجام نشد. دوباره تلاش کنید.";
        } finally {
            submitting = false;
            updatePaymentButton();
        }
    });
    render();
})();
