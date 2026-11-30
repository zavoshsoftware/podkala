// Select all day cards
const dayCards = document.querySelectorAll(".day-card");
dayCards.forEach((card) => {
    card.addEventListener("click", () => {
        dayCards.forEach((c) => c.classList.remove("selected"));
        card.classList.add("selected");
    });
});

//saved address modal
document
    .querySelectorAll('input[type="checkbox"][name="address"]')
    .forEach((checkbox) => {
        checkbox.addEventListener("change", (event) => {
            document
                .querySelectorAll('input[type="checkbox"][name="address"]')
                .forEach((box) => {
                    if (box !== event.target) {
                        box.checked = false;
                    }
                });
        });
    });

//checkout delivery type
document
    .querySelectorAll('input[type="checkbox"][name="delivery-type"]')
    .forEach((checkbox) => {
        checkbox.addEventListener("change", (event) => {
            document
                .querySelectorAll('input[type="checkbox"][name="delivery-type"]')
                .forEach((box) => {
                    if (box !== event.target) {
                        box.checked = false;
                    }
                });
        });
    });

//checkout delivery day slider (mobile)



//checkout delivery time
document
    .querySelectorAll('input[type="checkbox"][name="delivery-time"]')
    .forEach((checkbox) => {
        checkbox.addEventListener("change", (event) => {
            document
                .querySelectorAll('input[type="checkbox"][name="delivery-time"]')
                .forEach((box) => {
                    if (box !== event.target) {
                        box.checked = false;
                    }
                });
        });
    });

// banks section
function selectBank(element) {
    document.querySelectorAll('.bank-container').forEach(el => {
        el.classList.remove('selected');
    });

    element.classList.add('selected');
}

function getSelectedBankValue() {
    var selectedBank = $('.bank-container.selected');
    if (selectedBank != null) {
        if (selectedBank.length > 0) {
            var bankValue = selectedBank.data('value');
            console.log("Selected bank value:", bankValue);
            return bankValue;
        } else {
            console.log("No bank is selected");
            return null;
        }
    }
    else {
        return null;
    }
}


var isImmediateDelivery = false;
function finalizeOrder(button) {
    button.classList.add('is-loading');
    button.disabled = true;

    //DisappearButton();
    var email = $('#email').val();
    var cellnumber = $('#cellnumber').val();
    var fname = $('#fname').val();
    var lname = $('#lname').val();



    var postalCode = $('#postalCode').val().trim();
    var addressPhone = $('#address-phone').val().trim();
    var address = $('#address').val().trim();
    var customerDesc = $('#customerDesc').val().trim();
    var city = $('#ddlcity option:selected').val();
    //  var gateway = $('input[name="payment_method"]:checked').val();

    var bank = getSelectedBankValue();
    if (city === undefined || city === '0' || city === 0)
        city = "";




    if (fname !== "" && lname !== "" && cellnumber !== "" && address !== "" && city !== "") {
        if (bank != null) {

            var isUseWalletCheckbox = $("#isUseWalletCheckbox").is(":checked");
            $.ajax(
                {
                    url: "/Orders/Finalize",
                    data: {
                        email: email,
                        cellnumber: cellnumber,
                        postal: postalCode,
                        address: address,
                        city: city,
                        firstName: fname,
                        lastName: lname,
                        /*bank: "zarinpal",*/
                        bank: bank,
                        phoneNumber: addressPhone,
                        /*immediateDelivery: isImmediateDelivery,*/
                        immediateDelivery: $("#immediateDeliveryRadio").is(":checked"),
                        isUseWalletCheckbox: isUseWalletCheckbox,
                        customerDesc: customerDesc
                    },
                    type: "POST"
                }).done(function (result) {
                    if (result === "noAddress") {
                        ErrorToast('لطفا آدرس خود را وارد کنید.');
                        button.classList.remove('is-loading');
                        button.disabled = false;
                        return;
                    }
                    if (result === "unavailable-with-wallet") {
                        ErrorToast('کاربر گرامی لطفا برای استفاده از اعتبار لطفا درگاه دیگری را انتخاب کنید..');
                        button.classList.remove('is-loading');
                        button.disabled = false;
                        return;
                    }
                    if (result === "unavailable-with-discount") {
                        ErrorToast('کاربر گرامی درگاه انتخابی شما با کد تخفیف همخوانی ندارد لطفا درگاه دیگری را انتخاب کنید.');
                        button.classList.remove('is-loading');
                        button.disabled = false;
                        return;
                    }
                    if (result === 'false') {
                        ErrorToast('خطایی رخ داده است. لطفا دوباره تلاش کنید ');
                    }
                    if (result.includes('nonstock')) {
                        var products = result.split('|');
                        var productNames = "";
                        for (var i = 1; i < products.length - 1; i++) {
                            productNames = productNames + "\"" + products[i] + "\"";
                        }
                        ErrorToast('کاربر گرامی موجودی کالای ' +
                            productNames +
                            'از موجودی کالا انتخابی شما کمتر می باشد. لطفا به ' +
                            '<a href="/basket">سبد خرید </a>' +
                            ' خود مراجعه کنید و موجودی را تغییر دهید.');
                        /*AppearButton();*/

                    }

                    //else if (result.includes('notonline')) {

                    //    var orderId = result.split('|')[1];
                    //    window.location = "/thank-you?orderid=" + orderId;
                    //    //$('#error-box').css('display', 'none');
                    //    //$('#success-checkout-box').css('display', 'block');
                    //    //$('#success-checkout-box').html('با تشکر از خرید شما. همکاران ما جهت هماهنگی ارسال با شما تماس خواهند گرفت');
                    //    //AppearButton();

                    //}
                    else if (result === 'emptyBasket') {

                        window.location = "/checkout";

                    }
                    else if (result !== "false") {
                        //if (gateway === "pec" || gateway === "zarinpal" || gateway === "snapp") {
                        window.location = result;
                        //} else if (gateway === "tally") {
                        //    var token = result.split('true*')[1];

                        //    postToken(token);
                        //}
                    } else {
                        ErrorToast("خطایی رخ داده است لطفا دوباره تلاش کنید");

                        //AppearButton();

                    }
                    button.classList.remove('is-loading');
                    button.disabled = false;
                });
        }
        else {
            ErrorToast("کاربر گرامی لطفا درگاه پرداخت مورد نظر خود را انتخاب کنید.");
            button.classList.remove('is-loading');
            button.disabled = false;
        }
    }
    else {
        ErrorToast("کاربر گرامی لطفا فیلدهای ستاره دار را تکمیل کنید");
        //AppearButton();
        button.classList.remove('is-loading');
        button.disabled = false;
    }



}


$('#ddlcity').on('change', function () {
    var selectedText = $("#ddlcity option:selected").text().trim();
    if (selectedText === "تهران") {
        $("#immediateDeliveryRadio").prop("disabled", false);
        $("#immediateDeliveryText").css("color", "#000");
        $("#immediateDeliveryRadio").css("border-color", "#81998C");
        $("#immediateDeliveryDescription").css("color", "#5e5e5e");
        $("#immediateDeliveryCost").css("color", "red");
    } else {
        $("#immediateDeliveryRadio").prop("disabled", true);
        $("#immediateDeliveryRadio").prop("checked", false);
        $("#immediateDeliveryText").css("color", "#d6d6d6");
        $("#immediateDeliveryRadio").css("border-color", "#5e5e5e");
        $("#immediateDeliveryDescription").css("color", "#d6d6d6");
        $("#immediateDeliveryCost").css("color", "#d6d6d6");
        $("#postalDeliveryRadio").prop("checked", true);

        isImmediateDelivery = false;
        updateInvoice(isImmediateDelivery);
    }
});

//$('#immediateDeliveryCheckbox').on('change', function () {
//    isImmediateDelivery = $(this).is(":checked");
//    var isUseWalletCheckbox = $("#isUseWalletCheckbox").is(":checked");
//    updateInvoice(isImmediateDelivery, isUseWalletCheckbox);
//});
$('input[name="delivery-type-radio"]').on('change', function () {
    var isImmediateDelivery = $(this).val() === 'immediate';
    var isUseWalletCheckbox = $("#isUseWalletCheckbox").is(":checked");
    updateInvoice(isImmediateDelivery, isUseWalletCheckbox);
});

$('#isUseWalletCheckbox').on('change', function () {
    isUseWalletCheckbox = $(this).is(":checked");
    //var isImmediateDelivery = $("#immediateDeliveryCheckbox").is(":checked");
    var isImmediateDelivery = $("#immediateDeliveryRadio").is(":checked");
    updateInvoice(isImmediateDelivery, isUseWalletCheckbox);
});

function updateInvoice(immediateDelivery, isUseWalletCheckbox) {
    $.ajax({
        url: "/Orders/UpdateInvoice",
        type: "POST",
        data: { immediateDelivery: immediateDelivery, isUseWalletCheckbox: isUseWalletCheckbox },
        success: function (data) {
            $("#invoiceSubTotal").text(data.SubTotal);
            $("#invoiceDiscount").text(data.DiscountAmount);
            $("#invoiceShipment").text(data.ShipmentAmount);
            $("#invoiceWallet").text(data.WalletAmount);
            $("#invoiceTotal").text(data.Total);
            var snappPanel = document.getElementById("snappPanel");
            if (snappPanel != null) {
                $.ajax(
                    {
                        cache: false,
                        type: "Post",
                        url: '/PaymentSnapp/GetSnappPayDescription',
                        data: {
                            "total": data.Total,

                        },
                        success: function (data) {
                            var obj = JSON.parse(data);
                            if (obj.successful != false) {
                                $("#snappTitle").html(obj.response.title_message);
                                $("#snappDescription").html(obj.response.description);


                                var snappTitle = document.getElementById("snappTitle").innerText;

                                if (snappTitle === '') {
                                    snappPanel.style.display = "none";
                                }
                            }
                            else {
                                snappPanel.style.display = "none";
                            }

                        },
                        error: function (reponse) {
                            snappPanel.style.display = "none";
                        }
                    });
            }
        },
        error: function (err) {
            console.error("خطا در به‌روزرسانی جزئیات فاکتور:", err);
        }

    });

}


document.addEventListener("DOMContentLoaded", function () {
    var snappPanel = document.getElementById("snappPanel");
    if (snappPanel != null) {
        var paymentAmount = document.getElementById("invoiceTotal");
        $.ajax(
            {
                cache: false,
                type: "Post",
                url: '/PaymentSnapp/GetSnappPayDescription',
                data: {
                    "total": paymentAmount.innerHTML,

                },
                success: function (data) {
                    var obj = JSON.parse(data);
                    if (obj.successful != false) {
                        $("#snappTitle").html(obj.response.title_message);
                        $("#snappDescription").html(obj.response.description);


                        var snappTitle = document.getElementById("snappTitle").innerText;

                        if (snappTitle === '') {
                            snappPanel.style.display = "none";
                        }
                    }
                    else {
                        snappPanel.style.display = "none";
                    }

                },
                error: function (reponse) {
                    snappPanel.style.display = "none";
                }
            });
    }
});
