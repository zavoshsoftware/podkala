(() => {
    const form = document.getElementById("pk-activate-form");
    if (!form) return;
    const input = form.elements.ActivationCode;
    const submit = form.querySelector('[type="submit"]');
    const resend = document.querySelector(".pk-activate-resend");
    const timer = resend.querySelector("[data-activate-timer]");
    const status = document.querySelector("[data-activate-status]");
    const key = "pk-activation-timer:" + form.elements.Code.value;
    const duration = 60000;
    let deadline = Date.now() + duration;
    let interval;
    let submitting = false;
    let resending = false;

    try {
        const saved = sessionStorage.getItem(key);
        if (saved && Number.isFinite(Number(saved))) deadline = Number(saved);
        else sessionStorage.setItem(key, String(deadline));
    } catch {}

    function updateTimer() {
        const left = Math.max(0, Math.ceil((deadline - Date.now()) / 1000));
        timer.hidden = left === 0;
        const text = String(Math.floor(left / 60)).padStart(2, "0") + ":" + String(left % 60).padStart(2, "0");
        timer.textContent = text.replace(/\d/g, digit => "۰۱۲۳۴۵۶۷۸۹"[digit]);
        resend.disabled = left > 0 || submitting || resending;
        if (!left) clearInterval(interval);
    }
    interval = setInterval(updateTimer, 250);
    updateTimer();

    input.addEventListener("input", () => {
        input.value = input.value.replace(/[۰-۹٠-٩]/g, digit => String(digit.charCodeAt(0) & 15)).replace(/\D/g, "");
        if (input.value.length === 5 && !resending && !submitting) form.requestSubmit();
    });
    form.addEventListener("submit", event => {
        if (submitting || resending) {
            event.preventDefault();
            return;
        }
        submitting = true;
        submit.disabled = true;
        resend.disabled = true;
        input.readOnly = true;
        submit.classList.add("is-loading");
        submit.setAttribute("aria-label", "در حال بررسی کد");
        submit.textContent = "";
        form.setAttribute("aria-busy", "true");
    });

    resend.addEventListener("click", async () => {
        resending = true;
        resend.disabled = true;
        submit.disabled = true;
        input.readOnly = true;
        status.hidden = true;
        try {
            const url = new URL(resend.dataset.resendUrl, location.href);
            url.searchParams.set("userCellNumber", form.elements.UserCellNumber.value);
            const response = await fetch(url, { cache: "no-store" });
            if (!response.ok || await response.json() !== "success") throw new Error("Resend failed");
            deadline = Date.now() + duration;
            try { sessionStorage.setItem(key, String(deadline)); } catch {}
            interval = setInterval(updateTimer, 250);
            input.value = "";
            status.textContent = "کد دوباره ارسال شد.";
        } catch {
            status.textContent = "ارسال مجدد انجام نشد. دوباره تلاش کنید.";
        } finally {
            resending = false;
            submit.disabled = false;
            input.readOnly = false;
            status.hidden = false;
            updateTimer();
            input.focus();
        }
    });
})();
