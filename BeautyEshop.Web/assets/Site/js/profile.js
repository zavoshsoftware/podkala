let originalContent = ""; // Variable to store the original tab content

function showOrderDetails(button) {
    // Save the current content of the container
    /*const container = document.querySelector(".tab-content .active");*/
    const container = document.querySelector("#orders");
    originalContent = container.innerHTML;

    // Get the order ID from the button
    var orderId = button.getAttribute("data-order-id");
    orderId = parseInt(orderId);
    // Simulate loading content (you can replace this with an API call)
    $.ajax({
        url: `/Accounts/GetOrderDetails`,
        type: 'GET',
        data: { orderId: orderId },
        success: function (data) {
            if (data.success != null && data.success == false) {
                ErrorToast(data.message);
            }
            else {
                container.innerHTML = data;
            }
        }
    });

    //// Replace the current content with order details
    //container.innerHTML = orderDetails;
}

function goBack() {
    // Restore the original content
    const container = document.querySelector("#orders");
    container.innerHTML = originalContent;
}

// Delete Favorite Card
function deleteFavoriteCard(deleteButton) {
    var productId = deleteButton.getAttribute("data-id");
    productId = parseInt(productId);
    $.ajax({
        url: '/Accounts/DeleteFavouriteProduct',
        type: 'GET',
        data: { productId: productId },
        success: function (response) {
            if (response === "true") {
                // Find the closest parent element with the class 'profile-favorite-cart'
                const favoriteCard = deleteButton.closest(".card");

                // Remove the favorite card from the DOM
                if (favoriteCard) {
                    favoriteCard.remove();
                }
            }
            else {
                ErrorToast('متاسفانه مشکلی در حذف محصول پیش آمده.');
            }
        },
        error: function () {
            ErrorToast('متاسفانه مشکلی در حذف محصول پیش آمده.');
        }
    });

}

// profile-address-edit-menu
function editMenuDropdown(button) {
    // Get the dropdown menu for this specific card
    const addressDrop = button.nextElementSibling;

    // Toggle display
    addressDrop.style.display =
        addressDrop.style.display === "block" ? "none" : "block";

    // Add event listener to close the dropdown when clicking outside
    document.addEventListener("click", function handleOutsideClick(event) {
        if (
            !addressDrop.contains(event.target) && // Not inside the dropdown
            !button.contains(event.target) // Not the button
        ) {
            addressDrop.style.display = "none"; // Hide the dropdown
            document.removeEventListener("click", handleOutsideClick); // Remove the listener
        }
    });
}

// Delete address button
function ConfirmDeleteAddress() {
    if (addressToDelete) {
        var addressId = addressToDelete.getAttribute("data-id");
        addressId = parseInt(addressId);
        $.ajax({
            url: '/Accounts/DeleteAddress',
            type: 'GET',
            data: { addressId: addressId },
            success: function (response) {
                if (response === "true") {
                    addressToDelete.remove();
                    addressToDelete = null; // Reset the reference
                }
                else {
                    ErrorToast('متاسفانه مشکلی در حذف آدرس پیش آمده.');
                }
            },
            error: function () {
                ErrorToast('متاسفانه مشکلی در حذف آدرس پیش آمده.');
            }
        });

    }

    // Hide the modal
    const deleteModal = bootstrap.Modal.getInstance(
        document.getElementById("deleteConfirmationModal")
    );
    deleteModal.hide();
}
// Delete Modal Confirm
let addressToDelete = null;

function showDeleteModal(deleteButton) {
    // Save the reference to the address card
    addressToDelete = deleteButton.closest(".profile-address-cart");

    // Show the modal
    const deleteModal = new bootstrap.Modal(
        document.getElementById("deleteConfirmationModal")
    );
    deleteModal.show();
}

// Birthdate DropDown
// Select elements
const yearDropdown = document.getElementById("birthYear");
const monthDropdown = document.getElementById("birthMonth");
const dayDropdown = document.getElementById("birthDay");

if (yearDropdown != null && yearDropdown != undefined && monthDropdown != null && monthDropdown != undefined) {
    // Populate Year Dropdown (1330 to 1400)
    function populateYears(startYear, endYear) {
        for (let year = startYear; year <= endYear; year++) {
            const option = document.createElement("option");
            option.value = year;
            option.textContent = year;
            yearDropdown.appendChild(option);
        }
    }

    // Populate Month Dropdown
    function populateMonths() {
        const months = [
            "فروردین",
            "اردیبهشت",
            "خرداد",
            "تیر",
            "مرداد",
            "شهریور",
            "مهر",
            "آبان",
            "آذر",
            "دی",
            "بهمن",
            "اسفند",
        ];
        months.forEach((month, index) => {
            const option = document.createElement("option");
            option.value = index + 1; // Month values from 1 to 12
            option.textContent = month;
            monthDropdown.appendChild(option);
        });
    }

    // Populate Day Dropdown based on selected month and year
    function populateDays(year, month) {
        dayDropdown.innerHTML = '<option value="">انتخاب کنید</option>'; // Clear previous options

        let daysInMonth;
        if (month <= 6) {
            daysInMonth = 31; // First 6 months have 31 days
        } else if (month <= 11) {
            daysInMonth = 30; // Months 7 to 11 have 30 days
        } else {
            // For Esfand (12th month), check if it's a leap year
            daysInMonth = isJalaliLeapYear(year) ? 30 : 29;
        }

        for (let day = 1; day <= daysInMonth; day++) {
            const option = document.createElement("option");
            option.value = day;
            option.textContent = day;
            dayDropdown.appendChild(option);
        }
    }

    // Function to check if a Jalali year is a leap year
    function isJalaliLeapYear(year) {
        const mod = (year - (year > 0 ? 474 : 473)) % 2820;
        const leap = mod % 128 >= 29;
        return leap;
    }

    // Event Listeners
    yearDropdown.addEventListener("change", () => {
        const selectedYear = parseInt(yearDropdown.value);
        const selectedMonth = parseInt(monthDropdown.value);

        if (selectedYear && selectedMonth) {
            populateDays(selectedYear, selectedMonth);
        }
    });

    monthDropdown.addEventListener("change", () => {
        const selectedYear = parseInt(yearDropdown.value);
        const selectedMonth = parseInt(monthDropdown.value);

        if (selectedYear && selectedMonth) {
            populateDays(selectedYear, selectedMonth);
        }
    });

    // Initialize Dropdowns
    populateYears(1330, 1400); // Populate years from 1330 to 1400
    populateMonths(); // Populate months
}


$(document).ready(function () {
    function loadTabContent(tab) {
        $.ajax({
            url: `/Accounts/${tab}`,
            type: 'GET',
            success: function (data) {
                $('#profileTabContent').html(data);
                if (tab === "orders") {
                    document.querySelectorAll('.nav-link.order-link').forEach(function (tab) {
                        tab.addEventListener('click', function () {
                            let status = this.id.split('-')[0];
                            localStorage.setItem('selectedTab', status);
                            loadOrders();
                        });
                    });
                    loadOrders();
                }
                if (tab === "invite-friends") {
                    // Invite Copy Link
                    var copyButton = document.getElementById("copyButton");
                    if (copyButton != null && copyButton != undefined) {
                        copyButton.addEventListener("click", function () {
                            // Get the link from the data attribute
                            const link = this.getAttribute("data-link");

                            // Copy the link to the clipboard
                            navigator.clipboard.writeText(link).then(
                                function () {
                                    const buttonText = document.getElementById("copyButtonText");
                                    buttonText.textContent = "کـد کپی شد!";
                                    setTimeout(() => {
                                        buttonText.textContent = link;
                                    }, 2000);
                                },
                                function (err) {
                                    console.error("مشکلی در کپی کردن پیش آمد...", err);
                                }
                            );
                        });
                    }
                }
            }
        });
    }

    var activeTab = window.location.search.split('tab=')[1] || 'userInfo';
    loadTabContent(activeTab);

    $('.profile-link').on('click', function (e) {
        if ($(this).attr('href') == "#") {
            return;
        }
        e.preventDefault();
        $('.profile-link').removeClass('active');

        $(this).addClass('active');
        var tab = $(this).attr('href').split('tab=')[1];
        history.pushState(null, '', $(this).attr('href'));
        loadTabContent(tab);
        if (tab === 'orders') {
            let savedTab = localStorage.getItem('selectedTab');
            let defaultTab = savedTab ? savedTab : 'waitForPayment';
            if (defaultTab !== "waitForPayment") {
                localStorage.setItem('selectedTab', defaultTab);
            }
        }

    });
});


// Validation function
function validateForm() {
    const email = document.querySelector("input[type='email']").value;
    const nationalCode = document.querySelector("input[type='number'][id='nationalCode']").value;
    const gender = document.querySelector("#userGender").value;
    const birthYear = document.querySelector("#birthYear").value;
    const birthMonth = document.querySelector("#birthMonth").value;
    const birthDay = document.querySelector("#birthDay").value;

    // Email validation
    if (email && !validateEmail(email)) {
        ErrorToast("ایمیل باید معتبر باشد");
        return false;
    }

    // National Code validation
    if (nationalCode && (!/^\d{10}$/.test(nationalCode))) {
        ErrorToast("کد ملی باید 10 رقم و فقط عدد باشد.");
        return false;
    }

    // Gender validation (true for male, false for female)
    if (gender === "مرد") {
        genderValue = true;
    } else if (gender === "زن") {
        genderValue = false;
    } else {
        genderValue = null;
    }

    // Birthdate validation (if one dropdown is filled, all should be filled)
    if (birthYear || birthMonth || birthDay) {
        if (!birthYear || !birthMonth || !birthDay) {
            ErrorToast("لطفا هر سه فیلد سال، ماه و روز تولد را پر کنید.");
            return false;
        }
    }

    return true;
}
function submitProfileUserInfo() {
    /*e.preventDefault();*/

    if (!validateForm()) {
        return;
    }

    const data = {
        firstName: document.querySelector("input[type='text'][id='firstName']").value,
        lastName: document.querySelector("input[type='text'][id='lastName']").value,
        phoneNumber: document.querySelector("input[type='number'][id='phoneNumber']").value,
        email: document.querySelector("input[type='email']").value,
        nationalCode: document.querySelector("input[type='number'][id='nationalCode']").value,
        isMale: genderValue,
        birthYear: birthYear.value,
        birthMonth: birthMonth.value,
        birthDay: birthDay.value
    };


    $.ajax({
        url: '/Accounts/SaveUserInfo',
        method: 'POST',
        data: JSON.stringify(data),
        contentType: 'application/json',
        success: function (response) {
            if (response === "true") {
                SuccessToast("اطلاعات با موفقیت ذخیره شد.");
            }
            else {
                ErrorToast("کاربری با این شماره یافت نشد.");
            }
        },
        error: function (error) {
            ErrorToast("خطایی در ذخیره‌سازی اطلاعات رخ داد.");
        }
    });
}

// Email format validation function
function validateEmail(email) {
    const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return re.test(email);
}



//orders

function loadOrders() {
    let savedTab = localStorage.getItem('selectedTab');
    let defaultTab = savedTab ? savedTab : 'waitForPayment';
    if (defaultTab !== "waitForPayment") {
        localStorage.setItem('selectedTab', defaultTab);
    }
    var status = defaultTab;
    $.ajax({
        url: '/Accounts/GetOrdersByStatus',
        type: 'GET',
        data: { status: status },
        success: function (response) {
            $('#orderTabsContent').html(response);
            $('.nav-link.order-link').removeClass('active');

            $(`#${status}-tab`).addClass('active');
        },
        error: function () {
            ErrorToast('خطا در بارگذاری سفارشات');
        }
    });
}

function showAddressForm(addressId = 0) {
    if (addressId > 0) {
        $.ajax({
            url: '/Accounts/GetAddress',
            type: 'GET',
            data: { id: addressId },
            success: function (response) {
                $('#addressId').val(response.Id);
                $('#title').val(response.Title);
                $('#userAddress').val(response.Address);
                $('#postalCode').val(response.PostalCode);
                $('#phoneNumber').val(response.PhoneNumber);
                $('#province').val(response.ProvinceId);
                loadCities(response.ProvinceId, response.CityId);
            }
        });
        $('#addressFormLabel').text('ویرایش آدرس');
    } else {
        $('#addressForm')[0].reset();
        $('#addressId').val(0);
        $('#addressFormLabel').text('افزودن آدرس');
    }

    $('#addressFormModal').modal('show');
}

function loadCities(provinceId, selectedCityId = 0) {
    if (provinceId > 0) {
        $.ajax({
            url: '/Accounts/GetCities',
            type: 'GET',
            data: { provinceId: provinceId },
            success: function (response) {
                $('#city').empty();
                $('#city').append('<option value="0">انتخاب کنید</option>');
                $.each(response, function (index, city) {
                    $('#city').append('<option value="' + city.Id + '">' + city.Title + '</option>');
                });
                if (selectedCityId > 0) {
                    $('#city').val(selectedCityId);
                }
            }
        });
    }
}


function submitAddressForm() {
    var formData = {
        Id: $('#addressId').val(),
        Title: $('#title').val(),
        Address: $('#userAddress').val(),
        PostalCode: $('#postalCode').val(),
        PhoneNumber: $('#phoneNumber').val(),
        CityId: $('#city').val()
    };

    if (!formData.Title || !formData.Address || formData.CityId == 0) {
        ErrorToast('لطفاً تمامی فیلدهای ستاره دار را پر کنید.');
        return;
    }
    if (formData.PostalCode && formData.PostalCode.length > 10) {
        ErrorToast('کاربر گرامی لطفا کد پستی تا 10 رقم وارد کنید.');
        return;
    }
    if (formData.PhoneNumber && formData.PhoneNumber.length !== 11) {
        ErrorToast('کاربر گرامی لطفا شماره تلفن را درست وارد کنید.');
        return;
    }
    $.ajax({
        url: '/Accounts/SaveAddress',
        type: 'POST',
        data: formData,
        success: function (response) {
            if (response.success) {
                $('#addressFormModal').modal('hide');
                if (formData.Id == 0) {
                    $('#addresses').append(createAddressCard(response.addressesViewModel));
                } else {
                    var addressCard = $('div[data-id="' + formData.Id + '"]');
                    addressCard.replaceWith(createAddressCard(response.addressesViewModel));
                }
            } else {
                ErrorToast('خطا در ذخیره آدرس');
            }
        }
    });
}

function createAddressCard(address) {
    return `
        <div class="profile-address-cart" data-id="${address.Id}">
            <div class="profile-address-edit-menu">
                <button class="ellipsis-icon" onclick="editMenuDropdown(this)">
                    <i class="fa fa-ellipsis-v" aria-hidden="true"></i>
                </button>
                <div class="profile-address-dropdown">
                    <div role="button" class="mb-2" onclick="showAddressForm(${address.Id})">ویرایش آدرس</div>
                    <div role="button" onclick="showDeleteModal(this)">حـذف آدرس</div>
                </div>
            </div>
            <div class="profile-address-info">
                <div class="profile-address-name">
                     <i class="custom-icon-base profile-home-icon"></i>${address.Title}
                </div>
                <div class="d-inline-flex">
                    <i class="custom-icon-base profile-address-black-icon"></i>
                    <div class="mb-0">${address.Address}</div>
                </div>
                <div class="profile-address-post">
                    <i class="custom-icon-base profile-post-icon"></i>${address.PostalCode != null ? address.PostalCode : "-"}
                </div>
                <div class="profile-address-mobile">
                    <i class="custom-icon-base profile-mobile-icon"></i>${address.PhoneNumber != null ? address.PhoneNumber : "-"}
                </div>
            </div>
        </div>
    `;
}
function addToCartProfile(productId, quantity) {

    $.ajax({
        url: '/Accounts/AddToCart',
        type: 'POST',
        data: { productId: productId, quantity: quantity },
        success: function (response) {
            if (response === "true") {
                SuccessToast("محصول با موفقیت به سبد خرید اضافه شد.");
            }
            else if (response === "noStock") {
                ErrorToast("کاربر گرامی موجودی محصول فوق در حال حاضر کافی نمیباشد.");
            }
            else if (response === "invalid") {
                ErrorToast("متاسفانه محصول مورد نظر شما یافت نشد.");
            }
            else
            {
                ErrorToast("متاسفانه مشکلی در برقراری ارتباط با سرور به وجود آمده.");
            }
        }
    });

}



