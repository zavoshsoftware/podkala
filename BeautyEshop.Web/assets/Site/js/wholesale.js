const wholesaleForm = document.getElementById("pk-wholesale-form");
const wholesaleFeedback = wholesaleForm.querySelector(".pk-wholesale-feedback");
const wholesaleSubmit = wholesaleForm.querySelector('button[type="submit"]');
wholesaleForm.addEventListener("submit", async event => {
    event.preventDefault();
    if (wholesaleSubmit.disabled) return;
    wholesaleSubmit.disabled = true;
    try {
        const result = await window.pkStore.post(wholesaleForm.action, new FormData(wholesaleForm));
        wholesaleFeedback.textContent = result.message;
        if (result.success) wholesaleForm.reset();
    } catch (_) {
        wholesaleFeedback.textContent = "ثبت انجام نشد. دوباره تلاش کنید.";
    } finally {
        wholesaleFeedback.hidden = false;
        wholesaleSubmit.disabled = false;
    }
});
