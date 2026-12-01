const contactForm = document.querySelector(".pk-contact-form");
contactForm.addEventListener("submit", event => {
    event.preventDefault();
    contactForm.querySelector('[role="status"]').textContent = "ارسال پیام از این فرم فعال نیست. لطفاً با شماره بالا تماس بگیرید.";
});
