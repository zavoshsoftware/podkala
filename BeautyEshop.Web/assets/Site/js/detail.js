// Thumbnail Images
document.addEventListener("DOMContentLoaded", function () {

    // ==========================================
    // Elements
    // ==========================================

    const colorBoxes = document.querySelectorAll(".color-box");
    const colorNameSpan = document.getElementById("color-name");

    const thumbnails = document.querySelectorAll(".thumbnail");

    const mainImage = document.querySelector(".active-image");
    const mainImageContainer = document.querySelector(".main-image");
    const thumbnailContainer = document.querySelector(".thumbnail-images");

    const btnPrev = document.querySelector(".btn-prev");
    const btnNext = document.querySelector(".btn-next");

    const zoomOverlay = document.getElementById("zoomDisplay");
    const zoomedImage = document.getElementById("zoomedImage");

    let currentIndex = 0;


    // ==========================================
    // Sync image src / srcset / sizes
    // ==========================================

    function syncImageSources(sourceImage, targetImage) {
        if (!sourceImage || !targetImage) {
            return;
        }

        // src
        const src = sourceImage.getAttribute("src");

        if (src) {
            targetImage.setAttribute("src", src);
        }


        // srcset
        const srcset = sourceImage.getAttribute("srcset");

        if (srcset) {
            targetImage.setAttribute("srcset", srcset);
        } else {
            targetImage.removeAttribute("srcset");
        }


        // sizes
        const sizes = sourceImage.getAttribute("sizes");

        if (sizes) {
            targetImage.setAttribute("sizes", sizes);
        } else {
            targetImage.removeAttribute("sizes");
        }
    }


    // ==========================================
    // Thumbnail container height
    // ==========================================

    function updateThumbnailContainerHeight() {
        if (mainImageContainer && thumbnailContainer) {
            thumbnailContainer.style.height =
                `${mainImageContainer.offsetHeight}px`;
        }
    }


    if (mainImage) {
        // وقتی عکس Load شد
        mainImage.addEventListener("load", function () {
            updateThumbnailContainerHeight();
        });

        // اگر عکس قبلاً load شده بود
        if (mainImage.complete) {
            updateThumbnailContainerHeight();
        }
    }


    // ==========================================
    // Update Main Image
    // ==========================================

    function updateMainImage(index) {

        const selectedThumbnail = thumbnails[index];

        if (!selectedThumbnail || !mainImage) {
            return;
        }

        // عکس اصلی را کامل آپدیت کن
        syncImageSources(selectedThumbnail, mainImage);

        // عکس Zoom را هم همزمان آپدیت کن
        if (zoomedImage) {
            syncImageSources(selectedThumbnail, zoomedImage);
        }


        // Active thumbnail
        thumbnails.forEach((thumbnail, i) => {
            thumbnail.classList.toggle(
                "active-thumbnail",
                i === index
            );
        });
    }


    // ==========================================
    // Show Images For Selected Color
    // ==========================================

    function showImagesForColor(color) {

        const visibleThumbnails = [];

        thumbnails.forEach((thumbnail) => {

            if (color === null) {

                thumbnail.style.display = "block";
                visibleThumbnails.push(thumbnail);

            } else {

                if (thumbnail.dataset.color === color) {

                    thumbnail.style.display = "block";
                    visibleThumbnails.push(thumbnail);

                } else {

                    thumbnail.style.display = "none";
                }
            }
        });


        // اولین عکس رنگ انتخاب شده را نمایش بده
        if (visibleThumbnails.length > 0) {

            currentIndex =
                Array.from(thumbnails)
                    .indexOf(visibleThumbnails[0]);

            updateMainImage(currentIndex);
        }
    }


    // ==========================================
    // Color Box Click
    // ==========================================

    colorBoxes.forEach((box) => {

        box.addEventListener("click", function () {

            // اگر رنگ unavailable است کاری نکن
            if (box.classList.contains("color-box-unavailable")) {
                return;
            }


            // Active color
            colorBoxes.forEach((b) => {
                b.classList.remove("color-box-active");
            });

            box.classList.add("color-box-active");


            // Color name
            const colorName = box.getAttribute("data-name");

            if (colorNameSpan) {
                colorNameSpan.textContent = colorName ?? "";
            }


            // Product / child id
            const childId = box.getAttribute("data-id");

            showImagesForColor(childId);
        });
    });


    // ==========================================
    // Thumbnail Click
    // ==========================================

    thumbnails.forEach((thumbnail, index) => {

        thumbnail.addEventListener("click", function () {

            currentIndex = index;

            updateMainImage(currentIndex);
        });
    });


    // ==========================================
    // Previous Button
    // ==========================================

    if (btnPrev) {

        btnPrev.addEventListener("click", function () {

            const visibleThumbnails =
                Array.from(thumbnails).filter(
                    (thumbnail) =>
                        thumbnail.style.display !== "none"
                );


            if (visibleThumbnails.length === 0) {
                return;
            }


            const currentThumbnail =
                thumbnails[currentIndex];


            let currentVisibleIndex =
                visibleThumbnails.indexOf(
                    currentThumbnail
                );


            // اگر به هر دلیلی عکس فعلی داخل visibleها نبود
            if (currentVisibleIndex === -1) {
                currentVisibleIndex = 0;
            }


            const newVisibleIndex =
                currentVisibleIndex > 0
                    ? currentVisibleIndex - 1
                    : visibleThumbnails.length - 1;


            currentIndex =
                Array.from(thumbnails).indexOf(
                    visibleThumbnails[newVisibleIndex]
                );


            updateMainImage(currentIndex);
        });
    }


    // ==========================================
    // Next Button
    // ==========================================

    if (btnNext) {

        btnNext.addEventListener("click", function () {

            const visibleThumbnails =
                Array.from(thumbnails).filter(
                    (thumbnail) =>
                        thumbnail.style.display !== "none"
                );


            if (visibleThumbnails.length === 0) {
                return;
            }


            const currentThumbnail =
                thumbnails[currentIndex];


            let currentVisibleIndex =
                visibleThumbnails.indexOf(
                    currentThumbnail
                );


            // اگر عکس فعلی visible نبود
            if (currentVisibleIndex === -1) {
                currentVisibleIndex = 0;
            }


            const newVisibleIndex =
                currentVisibleIndex <
                    visibleThumbnails.length - 1
                    ? currentVisibleIndex + 1
                    : 0;


            currentIndex =
                Array.from(thumbnails).indexOf(
                    visibleThumbnails[newVisibleIndex]
                );


            updateMainImage(currentIndex);
        });
    }


    // ==========================================
    // Zoom
    // ==========================================

    if (
        mainImage &&
        zoomOverlay &&
        zoomedImage
    ) {

        // Show Zoom
        mainImage.addEventListener(
            "mouseenter",
            function () {

                // خیلی مهم:
                // فقط src را کپی نمی‌کنیم،
                // srcset و sizes هم کپی می‌شوند
                syncImageSources(
                    mainImage,
                    zoomedImage
                );

                zoomOverlay.classList.remove(
                    "d-none"
                );
            }
        );


        // Hide Zoom
        mainImage.addEventListener(
            "mouseleave",
            function () {

                zoomOverlay.classList.add(
                    "d-none"
                );

                zoomedImage.style.transform = "none";

                zoomedImage.style.left = "";
                zoomedImage.style.top = "";
            }
        );


        // Zoom Movement
        mainImage.addEventListener(
            "mousemove",
            function (e) {

                const rect =
                    mainImage.getBoundingClientRect();


                const mouseX =
                    e.clientX - rect.left;

                const mouseY =
                    e.clientY - rect.top;


                const imageWidth =
                    rect.width;

                const imageHeight =
                    rect.height;


                if (
                    imageWidth === 0 ||
                    imageHeight === 0
                ) {
                    return;
                }


                const naturalWidth =
                    mainImage.naturalWidth;

                const naturalHeight =
                    mainImage.naturalHeight;


                const zoomX =
                    (mouseX / imageWidth) *
                    naturalWidth;

                const zoomY =
                    (mouseY / imageHeight) *
                    naturalHeight;


                zoomedImage.style.transformOrigin =
                    `${(mouseX / imageWidth) * 100}% ${(mouseY / imageHeight) * 100}%`;


                zoomedImage.style.transform =
                    "scale(1.5)";


                zoomedImage.style.left =
                    `-${zoomX - zoomOverlay.offsetWidth / 2}px`;


                zoomedImage.style.top =
                    `-${zoomY - zoomOverlay.offsetHeight / 2}px`;
            }
        );
    }


    // ==========================================
    // Initialize
    // ==========================================

    showImagesForColor(null);
});
// -------------------------------------------------------------

// add to cart modal
let addToCart = document.getElementById("addToCartBtn");
let addToCartMobile = document.getElementById("addToCartBtnMobile"); // دکمه موبایل
let addToCartModal = document.getElementById("addToCartModal");
let cartCloseBtn = document.getElementById("cartCloseBtn");
let conShopBtn = document.getElementById("conShopBtn");

function handleAddToCart(button) {

    button.classList.add('is-loading');
    button.disabled = true;

    const selectedColorBox = document.querySelector('.color-box-active');

    var selectedColorId = null;
    if (selectedColorBox != null) {
        selectedColorId = selectedColorBox.id;
    }

    const quantityDisplay = document.getElementById('quantity-display');
    const selectedQuantity = parseInt(quantityDisplay.textContent);

    const productId = button.getAttribute('data-product-id');

    $.ajax({
        url: "/Orders/AddToBasket",
        type: "POST",
        data: {
            productId: productId,
            quantity: selectedQuantity,
            colorId: selectedColorId || ""
        },
        dataType: "json",
        success: function (result) {
            button.classList.remove('is-loading');
            button.disabled = false;

            if (result === "invalid") {
                ErrorToast("محصول انتخابی شما موجود نمیباشد");
            } else {
                if (result === "noColor") {
                    ErrorToast("کاربر گرامی لطفا یکی از رنگ ها را انتخاب کنید.");
                }
                else if (result.basketProducts.length > 0) {
                    var product = result.basketProducts[0];

                    /*                    document.querySelector('#addToCartModal .cart-modal-img').src = product.ImageUrl; */
                    const modalImage = document.querySelector('#addToCartModal .cart-modal-img');
                    if (product.ImageUrl && product.ImageUrl.trim() !== '') {
                        modalImage.src = product.ImageUrl;
                    } else {
                        modalImage.src = '/assets/Site/images/ZheenLogoProduct.png';
                    }
                    document.querySelector('#addToCartModal label.product-title').textContent = product.Title;
                    document.querySelector('#addToCartModal p.product-title').textContent = product.TitleEn;
                    document.querySelector('#addToCartModal .add-to-cart-color-box').style.backgroundColor = product.HexCode;
                    document.querySelector('#brand-title').textContent = product.Brand;
                    document.querySelector('#brand-english-title').textContent = product.BrandEn;
                    const basketBadge = document.querySelector('.basket-badge');

                    const existingIcon = basketBadge.querySelector('i');
                    if (existingIcon) {
                        basketBadge.removeChild(existingIcon);
                    }
                    const newIcon = document.createElement('i');
                    newIcon.textContent = product.BasketCount;

                    basketBadge.appendChild(newIcon);


                    addToCartModal.style.display = "block";
                    window.onclick = function (event) {
                        if (event.target == addToCartModal) {
                            addToCartModal.style.display = "none";
                        }
                    }
                }
            }
        },
        error: function () {
            button.classList.remove('is-loading');
            button.disabled = false;
            ErrorToast("مشکلی در برقراری ارتباط با سرور به وجود آمده");
        }
    });
}

addToCart.onclick = function () {
    handleAddToCart(this); // ارسال دکمه به تابع
}
if (addToCartMobile != null) {
    addToCartMobile.onclick = function () {
        handleAddToCart(this); // ارسال دکمه به تابع
    }
}
cartCloseBtn.onclick = function () {
    addToCartModal.style.display = "none";
}
conShopBtn.onclick = function () {
    addToCartModal.style.display = "none";
}




// add comment modal
let addComment = document.getElementById("add-comment-btn");
let addCommentModal = document.getElementById("add-comment-modal");
let commentCloseBtn = document.getElementById("comment-close-btn");
addComment.onclick = function () {
    addCommentModal.style.display = "block";
    // When the user clicks anywhere outside of the modal, close it
    window.onclick = function (event) {
        if (event.target == addCommentModal) {
            addCommentModal.style.display = "none";
        }
    }
}

// When the user clicks on (x), close the modal
commentCloseBtn.onclick = function () {
    addCommentModal.style.display = "none";
}


// Share modal
let shareBtn = document.getElementById("share-btn");
let shareModal = document.getElementById("share-modal");
let shareCloseBtn = document.getElementById("share-close-btn");

// Open the modal
shareBtn.onclick = function () {
    shareModal.style.display = "block";
};

// Close the modal when the close button is clicked
shareCloseBtn.onclick = function () {
    shareModal.style.display = "none";
};

// Close the modal when clicking outside of it
window.onclick = function (event) {
    if (event.target == shareModal) {
        shareModal.style.display = "none";
    }
};

// Copy URL path functionality
const copyButton = document.querySelector(".share-btn");

copyButton.addEventListener("click", function () {
    const currentPath = window.location.href; // Get the full URL of the current page

    navigator.clipboard.writeText(currentPath) // Copy the URL to the clipboard
        .then(() => {
            // Store the original button text
            const originalText = copyButton.innerHTML;

            // Change the button text to show success
            copyButton.innerHTML = "لینک کپی شد!";

            // Revert the button text back to the original after 2 seconds
            setTimeout(() => {
                copyButton.innerHTML = originalText;
            }, 2000);
        })
        .catch(() => {
            // Show error alert
            alert("مشکلی پیش آمده است. لطفا دوباره تلاش کنید.");
        });
});



/*// color box and color name
document.addEventListener('DOMContentLoaded', function () {
    const colorBoxes = document.querySelectorAll('.color-box');
    const colorNameSpan = document.getElementById('color-name');

    colorBoxes.forEach(box => {
        box.addEventListener('click', function () {
            // Check if the box is unavailable
            if (box.classList.contains('color-box-unavailable')) {
                // Optional: Show a custom alert or tooltip (handled by CSS in this case)
                return;
            }

            // Remove active class from any other color box
            colorBoxes.forEach(b => b.classList.remove('color-box-active'));

            // Add active class to the clicked box
            box.classList.add('color-box-active');

            // Update the color name
            const colorName = box.getAttribute('data-name');
            colorNameSpan.textContent = colorName;
        });
    });
});*/

// Rating star function
document.addEventListener("DOMContentLoaded", function () {
    const stars = document.querySelectorAll(".comment-rating-star");
    let currentRating = 0; // Holds the user's rating

    // Add mouse events to each star
    stars.forEach(star => {
        star.addEventListener("mouseover", () => highlightStars(star.dataset.star));
        star.addEventListener("click", () => setRating(star.dataset.star));
        star.addEventListener("mouseout", resetStars);
    });

    function highlightStars(rating) {
        // Highlight stars up to the hovered one
        stars.forEach(star => {
            star.classList.toggle("active", parseInt(star.dataset.star) <= parseInt(rating));
        });
    }

    function setRating(rating) {
        currentRating = rating; // Save the rating
        highlightStars(rating); // Show the current rating as active
    }

    function resetStars() {
        // Reset stars to show only the selected rating after mouseout
        highlightStars(currentRating);
    }


    var submitCommentBtn = document.getElementById("submitCommentBtn");
    submitCommentBtn.addEventListener("click", () => {
        var comment = document.getElementById("comment-area");
        var fullname = document.getElementById("comment-fullname");
        var email = document.getElementById("comment-email");
        var phoneNumber = document.getElementById("comment-phone");
        var productId = submitCommentBtn.getAttribute('data-product-id');
        if (fullname.value.length > 0 && comment.value.length > 0) {
            $.ajax({
                url: "/Products/SubmitComment",
                type: "POST",
                data: {
                    comment: comment.value,
                    fullname: fullname.value,
                    productId: productId,
                    email: email.value,
                    phoneNumber: phoneNumber.value
                },
                dataType: "json",
                success: function (result) {
                    SuccessToast("دیدگاه شما با موفقیت ثبت شد و پس از تایید در سایت قرار میگیرد.");
                    comment.value = '';
                    addCommentModal.style.display = "none";
                },
                error: function () {
                    ErrorToast("خطایی در برقراری ارتباط با سرور پیش آمده.")
                }
            });
        }
        else {
            ErrorToast("کاربر گرامی لطفا نام و نظر خود را وارد کنید.")
        }
    });


    const favoriteIcon = document.querySelector(".favorite-icon");
    const isFavorite = favoriteIcon.classList.contains("favorite-active");
    if (isFavorite) {
        favoriteIcon.style.backgroundImage = "url('/assets/site/images/favorite-icon.png')";
    } else {
        favoriteIcon.style.backgroundImage = "url('/assets/site/images/favorite-icon-empty.png')";
    }
});
function toggleFavorite(productId, element) {
    let isLike = element.getAttribute('data-liked') === 'true';

    $.ajax({
        url: "/Products/LikeProduct",
        type: "POST",
        data: {
            productId: productId,
            isLike: isLike
        },
        dataType: "json",
        success: function (result) {
            if (result === "true") {
                const icon = element.querySelector(".favorite-icon");
                const isFavorite = icon.classList.toggle("favorite-active");
                isLike = !isLike;

                element.setAttribute('data-liked', isLike.toString());

                if (isFavorite) {
                    icon.style.backgroundImage = "url('/assets/site/images/favorite-icon.png')";
                } else {
                    icon.style.backgroundImage = "url('/assets/site/images/favorite-icon-empty.png')";
                }
            } else {
                ErrorToast("لطفا ابتدا وارد سایت شوید.");
            }
        },
        error: function () {
            ErrorToast("خطایی در برقراری ارتباط با سرور پیش آمده.");
        }
    });
}

// Add click event listener for all custom tab buttons
document.querySelectorAll('.nav-link.custom-tab-item').forEach(tab => {
    tab.addEventListener('click', function () {
        document.querySelectorAll('.nav-link.custom-tab-item').forEach(btn => btn.classList.remove('active'));
        this.classList.add('active');

        // Scroll to the target section
        const targetId = this.getAttribute('data-scroll-to');
        const targetElement = document.querySelector(targetId);
        if (targetElement) {
            targetElement.scrollIntoView({ behavior: 'smooth' });
        }
    });
});

$(document).ready(function () {
    let selectedProductId = null;

    $('#notifAfterAvailableBtn').on('click', function () {
            selectedProductId = $(this).data('product-id');
            $('#mobileInput').val('');
            $('#unavailableNotifyModal').modal('show');
    });

    $('#cancelNotifyBtn').on('click', function () {
        $('#unavailableNotifyModal').modal('hide');
    });

    $('#submitNotifyBtn').on('click', function () {
        const mobile = $('#mobileInput').val().trim();
        if (validateMobile(mobile) == null) {
            ErrorToast('لطفاً شماره موبایل خود را وارد کنید');
            return;
        }
        if (validateMobile(mobile) == false) {
            ErrorToast('شماره موبایل وارد شده معتبر نمیباشد');
            return;
        }

        $.ajax({
            type: 'POST',
            url: '/product-api/SubmitUnavailableForm',
            data: {
                mobile: mobile,
                productId: selectedProductId
            },
            success: function (res) {
                if (res == "true") {

                    SuccessToast('کاربر گرامی، اطلاعات شما با موفقیت ثبت شد و به محض موجود شدن کالا به شما اطلاع داده خواهد شد');
                }
                else {
                    ErrorToast("کاربر گرامی درخواست افزایش موجودی شما برای این محصول قبلا ثبت شده لطفا منتظر پاسخ درخواست خود بمانید")
                }
                $('#unavailableNotifyModal').modal('hide');
            },
            error: function (err) {
                ErrorToast('خطایی در ثبت اطلاعات رخ داد. لطفاً مجدداً تلاش کنید.');
            }
        });
    });

    $('.color-box, .color-box-unavailable').on('click', function () {

        const productId = $(this).data('id');
        const mainProductId = $("mainProductId").val();
        const isAvailable = $(this).data('available') === true || $(this).data('available') === "true";
        var orderBoxUnavailableBadge = document.getElementById("orderBoxUnavailableBadge");
        var addToCartBtnMobile = document.getElementById("addToCartBtnMobile");
        var unavailableInDetailMobile = document.getElementById("unavailableInDetailMobile");
        if (!isAvailable) {
            $('#addToCartBtn').hide();

            $('#notifAfterAvailableBtn').show().attr('data-product-id', productId);
            orderBoxUnavailableBadge.style.display = 'block';
            addToCartBtnMobile.style.display = 'none';
            unavailableInDetailMobile.style.display = 'block';
        } else {
            $('#addToCartBtn').show().attr('data-product-id', mainProductId);

            $('#notifAfterAvailableBtn').hide();

            orderBoxUnavailableBadge.style.display = 'none';
            addToCartBtnMobile.style.display = 'block';
            unavailableInDetailMobile.style.display = 'none';
        }
    });
});

function validateMobile(mobile) {
    if (!mobile) {
        return null;
    }
    var iranMobileRegex = /^09\d{9}$/;

    if (!iranMobileRegex.test(mobile)) {
        return false;
    }
    return true;
}



document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".product-card").forEach(function (card) {
        const priceElement = card.querySelector(".price, .price1");
        const installmentElement = card.querySelector(".installment-price-number");

        if (!priceElement || !installmentElement) return;

        let priceText = priceElement.textContent;

        const persianDigits = ["۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹"];
        const arabicDigits = ["٠", "١", "٢", "٣", "٤", "٥", "٦", "٧", "٨", "٩"];

        priceText = priceText
            .replace(/[۰-۹]/g, function (digit) {
                return persianDigits.indexOf(digit);
            })
            .replace(/[٠-٩]/g, function (digit) {
                return arabicDigits.indexOf(digit);
            });

        const price = parseInt(priceText.replace(/[^\d]/g, ""), 10);

        if (isNaN(price)) return;

        const installment = Math.round(price / 4);

        installmentElement.textContent = installment.toLocaleString("fa-IR");
    });
});
