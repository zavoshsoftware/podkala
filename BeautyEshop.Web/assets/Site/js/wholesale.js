const wholesaleForm = document.getElementById("pk-wholesale-form");
wholesaleForm.addEventListener("submit", event => {
    event.preventDefault();
    wholesaleForm.querySelector(".pk-wholesale-feedback").hidden = false;
});
