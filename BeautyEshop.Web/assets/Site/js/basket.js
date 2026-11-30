document.querySelectorAll(".close-icon").forEach((icon) => {
    icon.addEventListener("click", function () {
        // Find the closest basket card and remove it
        const basketCard = this.closest(".basket-card");
        if (basketCard) {
            var productId = this.getAttribute('data-productId');
            $.ajax({
                url: "/Orders/RemoveProductFromCookie",
                type: "POST",
                data: { code: productId },
                dataType: "json",
                success: function (response) {
                    var product = response[0];
                    UpdateBasketView(product)
                    //remove product
                    basketCard.remove();

                },
                error: function () {
                    // Handle network errors
                    ErrorToast("خطا : دوباره تلاش کنید");
                }
            });

        }
    });
});

//quantity function
document.addEventListener("click", function (event) {
    // Check if the clicked element or its parent is an increase or decrease button
    const target = event.target.classList.contains("order-quantity-btn")
        ? event.target
        : event.target.closest(".order-quantity-btn");

    if (target && target.classList.contains("order-quantity-btn")) {
        const quantityContainer = target.closest(".pricing-order-box");

        // Get the hidden productId input
        const productIdInput = quantityContainer.querySelector(".productId");
        const productId = productIdInput.value;

        const quantityDisplay = quantityContainer.querySelector(".quantity-display");
        let quantity = parseInt(quantityDisplay.innerText, 10);

        if (target.classList.contains("increase-quantity")) {
            // Increase quantity
            quantity += 1;
        } else if (target.classList.contains("decrease-quantity") && quantity > 1) {
            // Decrease quantity, ensuring it doesn’t go below 1
            quantity -= 1;
        }
        //ajax for update quantity
        $.ajax({
            url: "/Orders/UpdateQuantity",
            type: "POST",
            data: { productId, qty: quantity },
            dataType: "json",
            success: function (response) {
                if (response !== "invalid") {
                    // Update the display
                    quantityDisplay.innerText = quantity;
                    var product = response[0];
                    UpdateBasketView(product)
                } else {
                    // Handle error
                    ErrorToast("موجودی کافی نمیباشد");
                }
            },
            error: function () {
                // Handle network errors
                ErrorToast("مشکلی هنگام آپدیت تعداد به وجود آمده لطفا دوباره تلاش کنید");
            }
        });

    }
});
// range
const rangeInput = document.querySelector(".custom-range");
if (rangeInput) {
    function updateRangeBackground() {
        const value =
            ((rangeInput.value - rangeInput.min) / (rangeInput.max - rangeInput.min)) *
            100;
        rangeInput.style.setProperty("--value", `${value}%`);
    }

    rangeInput.addEventListener("input", updateRangeBackground);
    updateRangeBackground(); // Initialize on load

}

function addDiscountCode() {
    //ErrorToast("امکان استفاده از کد تخفیف وجود ندارد.");

    var coupon = $(".discount-code-input").val();
    if (coupon !== "") {
        $.ajax(
            {
                url: "/Orders/DiscountRequestPost",
                data: { coupon: coupon },
                type: "GET"
            }).done(function (result) {
                if (result !== "Invald" && result !== "Used" && result !== "Expired" && result !== "underLimit") {
                    var product = result.basketProducts[0];
                    UpdateBasketView(product);
                    SuccessToast("کد تخفیف با موفقیت ثبت شد.");
                    //show remove discount button
                    if (document.getElementById("removeDiscountBtn") != null) {
                        document.getElementById("removeDiscountBtn").style.display = "block";
                    }
                }
                else if (result !== true) {
                    $('#errorDiv-discount').css('display', 'block');
                    if (result.toLowerCase() === "used") {
                        ErrorToast("این کد تخفیف قبلا استفاده شده است.");
                    }
                    else if (result.toLowerCase() === "expired") {
                        ErrorToast("کد تخفیف شما منقضی شده است.");
                    }
                    else if (result.toLowerCase() === "underlimit") {
                        ErrorToast("مبلغ فاکتور باید بالای 2 میلیون تومان باشد.");
                    }
                    //else if (result.toLowerCase() === "notfirstorder") {
                    //    ErrorToast("این کد مخصوص خرید اول از سایت ژین می باشد.");
                    //}

                    else if (result.toLowerCase() === "invald") {
                        ErrorToast("کد تخفیف نامعتبر است.");
                    }
                }
            });

    } else {
        ErrorToast('کد تخفیف را وارد نمایید.');
    }
}


function UpdateBasketView(product) {
    if (product != null) {
        document.getElementById("basket-sub-total").innerHTML = "";
        document.getElementById("basket-sub-total").innerHTML = product.SubTotal;
        document.getElementById("basket-discount").innerHTML = "";
        document.getElementById("basket-discount").innerHTML = product.DiscountAmount;
        document.getElementById("basket-shipment").innerHTML = "";
        document.getElementById("basket-shipment").innerHTML = product.ShipmentAmount;
        document.getElementById("basket-total").innerHTML = "";
        document.getElementById("basket-total").innerHTML = product.TotalAmount;
        var newRangeValue = $('#rangeInput').attr('max') - product.remailToFreeShipmentAmount;
        $('#rangeInput').val(newRangeValue);
        updateRangeBackground();
        if (product.remailToFreeShipmentAmount <= 0) {
            $('#shipmentStatus').html('ارسال رایگان');
        }
        // در غیر این صورت، مقدار جدید مانده تا ارسال رایگان را نمایش می‌دهیم
        else {
            var formattedAmount = product.remailToFreeShipmentAmount.toLocaleString() + ' تومان';
            $('#shipmentStatus').html('<span>' + formattedAmount + '</span> مانده تا ارسال رایگان');
        }
        const basketBadge = document.querySelector('.basket-badge');

        const existingIcon = basketBadge.querySelector('i');
        if (existingIcon) {
            basketBadge.removeChild(existingIcon);
        }
        const newIcon = document.createElement('i');
        newIcon.textContent = product.BasketCount;

        basketBadge.appendChild(newIcon);
        document.getElementById("total-price").innerHTML = "";
        document.getElementById("total-price").innerHTML = product.TotalAmount;

    }
    else {
        const basketSections = document.querySelectorAll('.range-container, .basket-payment-container, .fixed-price-container');
        basketSections.forEach(section => section.remove());
        const emptyBasketSection = document.querySelector("#empty-basket-section");
        if (emptyBasketSection) {
            emptyBasketSection.style.display = "block";
        }
        const basketBadge = document.querySelector('.basket-badge');

        const existingIcon = basketBadge.querySelector('i');
        if (existingIcon) {
            basketBadge.removeChild(existingIcon);
        }
    }
}


function RemoveDiscount() {
        $.ajax(
            {
                url: "/Orders/RemoveDiscount",
                type: "POST"
            }).done(function (result) {
                UpdateBasketView(result);
                SuccessToast("کد تخفیف با موفقیت حذف شد.");
                if (document.getElementById("removeDiscountBtn") != null) {
                    document.getElementById("removeDiscountBtn").style.display = "none";
                }
            });
}