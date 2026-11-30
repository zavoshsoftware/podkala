// BASE URL
const BASE_URL = "https://zheenbeauty.com";


// Back to top button (in all pages)
document.addEventListener('DOMContentLoaded', function () {
    const backToTopButton = document.getElementById('backToTopButton');

    if (backToTopButton) {
        const handleScroll = function () {
            if (window.scrollY > 300) {
                backToTopButton.classList.add('show');
            } else {
                backToTopButton.classList.remove('show');
            }
        };

        window.addEventListener('scroll', handleScroll);

        backToTopButton.addEventListener('click', function (e) {
            e.preventDefault();
            window.scrollTo({
                top: 0,
                behavior: 'smooth'
            });
        });
    }
});


var desktopSliderSwiper = new Swiper(".desktop-slider-block", {
    loop: true,
    autoplay: {
        delay: 2500,
        disableOnInteraction: false,
    },
    speed: 1200,
    pagination: {
        el: ".desktop-swiper-pagination",
        clickable: true,
    },
    breakpoints: {
        320: {
            centeredSlides: true,
            slidesPerView: 1.1,
            spaceBetween: 10,
        },
        768: {
            centeredSlides: true,
            slidesPerView: 1.2,
            spaceBetween: 20,
        },
        1024: {
            slidesPerView: 1,
            spaceBetween: 0,
        },
    },
});


    var mobileSliderSwiper = new Swiper(".mobile-slider-block", {
        loop: true,
        autoplay: {
            delay: 2500,
            disableOnInteraction: false,
        },
        speed: 1200,
        pagination: {
            el: ".mobile-swiper-pagination",
            clickable: true,
        },
        breakpoints: {
            320: {
                centeredSlides: true,
                slidesPerView: 1.1,
                spaceBetween: 10,
            },
            768: {
                centeredSlides: true,
                slidesPerView: 1.2,
                spaceBetween: 20,
            },
            1024: {
                slidesPerView: 1,
                spaceBetween: 0,
            },
        },
    });



    var newProductsSwiper = new Swiper(".newProductsSwiper", {
        slidesPerView: 5, // Display 5 cards on desktop
        spaceBetween: 20, // Space between cards
        breakpoints: {
            320: {
                // For mobile screens
                slidesPerView: 2, // Display 2 cards
                spaceBetween: 10, // Smaller space
            },
            768: {
                // For tablet screens
                slidesPerView: 3, // Display 3 cards
                spaceBetween: 15, // Medium space
            },
            1024: {
                // For desktop and larger screens
                slidesPerView: 5, // Display 5 cards
                spaceBetween: 20, // Larger space
            },
        },
    });



    var bannerSwiper = new Swiper(".banner-swiper", {
        loop: true,
        slidesPerView: 1.1,
        spaceBetween: 1,
        pagination: {
            el: ".swiper-pagination",
            clickable: true,
        },
        navigation: {
            nextEl: ".swiper-button-next",
            prevEl: ".swiper-button-prev",
        },
        breakpoints: {
            992: {
                slidesPerView: 1, // Remove slider functionality on larger screens
                enabled: false, // Disable Swiper
            },
            0: {
                slidesPerView: 1.1, // Enable slider for mobile
                enabled: true, // Enable Swiper for small screens
            },
        },
    });


    (function initBeautyMagazineSwiper() {
        var beautyMagazineSwiper;

        function initSwiper() {
            if (!beautyMagazineSwiper) {
                beautyMagazineSwiper = new Swiper(".beauty-magazine-swiper", {
                    loop: false,
                    slidesPerView: 1.1, // For mobile view, default to 1
                    spaceBetween: 10,
                    pagination: {
                        el: ".swiper-pagination",
                        clickable: true,
                    },
                    breakpoints: {
                        320: {
                            loop: true,
                            centeredSlides: true,
                            slidesPerView: 1.3, // Show 2 slides on medium screens
                            spaceBetween: 15,
                        },
                        // When window width is >= 768px
                        768: {
                            loop: false,
                            centeredSlides: true,
                            slidesPerView: 2, // Show 2 slides on medium screens
                            spaceBetween: 20,
                        },
                        // When window width is >= 992px
                        992: {
                            slidesPerView: 3, // Show 3 slides on large screens
                            spaceBetween: 1,
                        },
                    },
                });
            }
        }
        // Initialize on page load
        initSwiper();
    })();

    document.addEventListener("DOMContentLoaded", function () {
        var swiper = new Swiper(".mobile-category-swiper", {
            slidesPerView: "auto",
            freeMode: true,
            loop: false,
            spaceBetween: 5,
        });
    });


        var swiper = new Swiper(".brandsSwiper", {
            slidesPerView: 3,
            spaceBetween: 30,
            loop: true,
            pagination: {
                el: ".swiper-pagination",
                clickable: true,
            },
            navigation: {
                nextEl: ".swiper-button-next",
                prevEl: ".swiper-button-prev",
            },
            breakpoints: {
                // when window width is >= 576px
                576: {
                    slidesPerView: 2,
                    spaceBetween: 5,
                },
                // when window width is >= 768px
                768: {
                    slidesPerView: 4,
                    spaceBetween: 30,
                },
                // when window width is >= 992px
                992: {
                    slidesPerView: 5,
                    spaceBetween: 30,
                },
                // when window width is >= 1200px
                1200: {
                    slidesPerView: 6,
                    spaceBetween: 30,
                },
            },
        });
    

// Footer Accordion
var acc = document.getElementsByClassName("footer-accordion");
var i;

for (i = 0; i < acc.length; i++) {
    acc[i].addEventListener("click", function () {
        this.classList.toggle("footer-active");
        var panel = this.nextElementSibling;
        if (panel.style.maxHeight) {
            panel.style.maxHeight = null;
        } else {
            panel.style.maxHeight = panel.scrollHeight + "px";
        }
    });
}


// Open the mobile menu-bar
document.getElementById("navbarOpenBtn").addEventListener("click", function (event) {
    // Prevent the event from propagating to the document click listener
    event.stopPropagation();

    document.querySelector(".mobile-navbar").classList.add("active");

    // Add a unique backdrop to detect clicks outside the menu-bar
    const backdrop = document.createElement("div");
    backdrop.classList.add("mobile-navbar-backdrop");
    document.body.appendChild(backdrop);
});

// Close the mobile menu-bar
document.querySelector(".close-btn").addEventListener("click", function (event) {
    // Prevent the event from propagating to the document click listener
    event.stopPropagation();

    closeMobileNavbar();
});

// Close the menu-bar when clicking outside of it
document.addEventListener("click", function (event) {
    const mobileNavbar = document.querySelector(".mobile-navbar");
    const isClickInsideMenu = mobileNavbar.contains(event.target);

    // Check if the click is outside the menu-bar and it's currently active
    if (!isClickInsideMenu && mobileNavbar.classList.contains("active")) {
        closeMobileNavbar();
    }
});

// Function to close the menu-bar
function closeMobileNavbar() {
    const mobileNavbar = document.querySelector(".mobile-navbar");
    mobileNavbar.classList.remove("active");

    // Remove the backdrop
    const backdrop = document.querySelector(".mobile-navbar-backdrop");
    if (backdrop) {
        backdrop.remove();
    }
}



// Mobile navbar accordion
document.addEventListener("click", function (event) {
    // Handle top-level accordion toggling
    if (event.target.matches(".mobile-nav-header")) {
        const header = event.target;
        const panel = header.nextElementSibling;
        const isOpen = header.getAttribute("aria-expanded") === "true";

        // Close all other top-level panels
        document.querySelectorAll(".mobile-nav-header[aria-expanded='true']").forEach(openHeader => {
            if (openHeader !== header) {
                openHeader.setAttribute("aria-expanded", "false");
                openHeader.nextElementSibling.style.display = "none";
            }
        });

        // Toggle the current panel
        header.setAttribute("aria-expanded", !isOpen);
        panel.style.display = isOpen ? "none" : "block";
    }

    // Handle nested accordion toggling
    if (event.target.matches(".sub-accordion-header")) {
        const header = event.target;
        const panel = header.nextElementSibling;
        const isOpen = header.getAttribute("aria-expanded") === "true";

        // Toggle the current sub-panel
        header.setAttribute("aria-expanded", !isOpen);
        panel.style.display = isOpen ? "none" : "block";
    }
});


// Increase the quantity
function increaseQuantity() {
    const quantityDisplay = document.getElementById("quantity-display");
    let quantity = parseInt(quantityDisplay.innerText, 10); // Get current quantity as a number
    quantity += 1; // Increase quantity by 1
    quantityDisplay.innerText = quantity; // Update the display
}

// Decrease the quantity, ensuring it doesn’t go below 1
function decreaseQuantity() {
    const quantityDisplay = document.getElementById("quantity-display");
    let quantity = parseInt(quantityDisplay.innerText, 10); // Get current quantity as a number
    if (quantity > 1) { // Ensure minimum is 1
        quantity -= 1; // Decrease quantity by 1
        quantityDisplay.innerText = quantity; // Update the display
    }
}

// footer/service detection for mobile dynamic add-to-basket
// document.addEventListener("DOMContentLoaded", function() {
//   const fixedPriceContainer = document.querySelector(".fixed-price-container");
//   const footer = document.querySelector(".services");

//   function handleScroll() {
//       const footerRect = footer.getBoundingClientRect();

//       if (footerRect.top <= window.innerHeight) {
//           // If the footer is in view, remove fixed positioning and apply absolute positioning above the footer
//           fixedPriceContainer.style.position = "static";
//           fixedPriceContainer.style.bottom = `${footer.offsetHeight}px`;
//       } else {
//           // When the footer is out of view, return the price container to fixed position at the bottom
//           fixedPriceContainer.style.position = "fixed";
//           fixedPriceContainer.style.bottom = "0";
//       }
//   }

//   window.addEventListener("scroll", handleScroll);
// });
/*document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll('.mega-column').forEach(column => {
        var text = column.querySelector('ul');
        if (text === null) {
            column.classList.add('no-subtitle');
        }
    });
})
*/



//custom error
/* Error and Success Alert*/
function showAlert(type, message) {
    const alertContainer = document.getElementById('alertContainer');
    const alertDiv = document.createElement('div');

    alertDiv.classList.add('floating-alert');
    alertDiv.classList.add(type === 'success' ? 'alert-success' : 'alert-danger');
    alertDiv.textContent = message;

    alertContainer.appendChild(alertDiv);
    alertContainer.style.display = 'block';

    setTimeout(() => {
        alertDiv.classList.add('fade-out');
        alertDiv.addEventListener('animationend', () => {
            alertDiv.remove();
            if (!alertContainer.children.length) {
                alertContainer.style.display = 'none';
            }
        });
    }, 3000);
}

function SuccessToast(message) {
    showAlert('success', message);
}

function ErrorToast(message) {
    showAlert('danger', message);
}
//end custom error

// Account DropDown FUNCTION
// Get the elements
const accountDropdownButton = document.getElementById("accountDropdownButton");
const accountDropdownMenu = document.querySelector(".account-dropdown-menu");
if (accountDropdownMenu) {
    // Function to toggle dropdown visibility
    function toggleDropdown(event) {
        event.preventDefault(); // Prevent default anchor behavior

        // Check if the menu is currently visible
        const isDropdownOpen = accountDropdownMenu.classList.contains("show-drop");

        // Close the dropdown if it's open
        if (isDropdownOpen) {
            accountDropdownMenu.classList.remove("show-drop");
            accountDropdownButton.setAttribute("aria-expanded", "false");
        } else {
            // Open the dropdown
            accountDropdownMenu.classList.add("show-drop");
            accountDropdownButton.setAttribute("aria-expanded", "true");
        }

    }

    // Function to close dropdown when clicking outside
    function closeDropdownOnOutsideClick(event) {
        if (
            !accountDropdownMenu.contains(event.target) && // Click is outside the menu
            !accountDropdownButton.contains(event.target) // Click is outside the toggle button
        ) {
            accountDropdownMenu.classList.remove("show-drop");
            accountDropdownButton.setAttribute("aria-expanded", "false");
        }
    }

    if (accountDropdownButton) {
        // Add click event listener to the toggle button
        accountDropdownButton.addEventListener("click", toggleDropdown);
    }

    // Add click event listener to the document for closing the dropdown
    document.addEventListener("click", closeDropdownOnOutsideClick);
}

// Optional: Add ESC key functionality to close the dropdown
document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") {
        accountDropdownMenu.classList.remove("show-drop");
        accountDropdownButton.setAttribute("aria-expanded", "false");
    }
});

const searchInput = document.querySelector(".search-input");
// Live Search Input
document.addEventListener("DOMContentLoaded", () => {
    const searchResults = document.getElementById("searchResults");

    // Debounce function to limit API calls
    let debounceTimeout;
    const debounce = (callback, delay) => {
        clearTimeout(debounceTimeout);
        debounceTimeout = setTimeout(callback, delay);
    };

    // Utility function to construct the full URL for images
    const getFullImageUrl = (relativePath) => {
        if (!relativePath) return ""; // Handle cases where no image URL is provided
        return BASE_URL + relativePath.replace(/\\/g, "/"); // Replace backslashes with forward slashes
    };

    // Fetch results from the API
    const fetchSearchResults = async (query) => {
        try {
            if (query.trim() === "") {
                searchResults.innerHTML = "";
                searchResults.classList.remove("show");
                return;
            }

            const response = await fetch("/Home/LiveSearch", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
                body: JSON.stringify({
                    searchParam: query,
                    totalCount: 6,
                }),
            });

            // Check if the response is OK and parse the JSON
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            const data = await response.json();
            displayResults(data);
            viewAllResultButtons()
        } catch (error) {
            console.error("مشکلی در دریافت اطلاعات پیش آمده:", error);
        }
    };

    // Display results dynamically
    const displayResults = (results) => {
        if (!results || results.length === 0) {
            searchResults.innerHTML = "<p style='padding: 10px; text-align: center; margin-bottom:0;'>نتیجـه‌ای پیـدا نشـد!</p>";
            searchResults.classList.add("show");
            return;
        }

        let resultsHTML = '';

        // Define the desired order of search types
        const searchTypeOrder = [1, 2, 3]; // 1: Categories, 2: Brands, 3: Products

        // Iterate through the search types in the desired order
        searchTypeOrder.forEach((searchType) => {
            const result = results.find(r => r.SearchType === searchType);
            if (result) {
                resultsHTML += `<div class="search-results-section">`;
                if (searchType === 1) {
                    // Categories
                    resultsHTML += `<div class="search-results-section-title search-result-category">
                    <strong>دستـه‌بندی‌ها</strong>
                    <div><a href="#" class="view-all-products-link">مشاهده  نتایـج</a></div>
                    </div>`;
                } else if (searchType === 2) {
                    // Brands
                    resultsHTML += `<div class="search-results-section-title"><strong>برنـدها</strong></div>`;
                } else if (searchType === 3) {
                    // Products
                    resultsHTML += `<div class="search-results-section-title search-result-title-product">
                    <strong>محصـولات</strong>
                    </div>`;
                }

                resultsHTML += `<div class="search-results-items-order">`;
                result.SearchItems.forEach((item) => {
                    resultsHTML += `
                <div class="search-result-item">
                    ${item.ImageUrl ? `<img src="${getFullImageUrl(item.ImageUrl)}" alt="${item.Title}" onClick="window.location.href='${item.Url}'" />` : ''}
                    <a href="${item.Url}" class="search-result-link${searchType === 1 ? ' search-result-link-category' :
                            searchType === 3 ? ' search-result-link-product' :
                                ''
                        }">${item.Title}</a>
                </div>
                `;
                });
                resultsHTML += `</div></div>`;
            }
        });

        resultsHTML += `
    <div class="view-all-results-container">
        <button class="view-all-results-button">مشاهده همه نتایـج</button>
    </div>
    `;

        searchResults.innerHTML = resultsHTML;
        searchResults.classList.add("show");
    };

    // Event listener for input
    searchInput.addEventListener("input", (e) => {
        debounce(() => fetchSearchResults(e.target.value), 300);
        // Delay API call by 300ms
    });

    // Hide results when clicking outside
    document.addEventListener("click", (e) => {
        if (!searchResults.contains(e.target) && e.target !== searchInput) {
            searchResults.classList.remove("show");
        }
    });
});



function viewAllResultButtons() {
    const viewAllProductsLink = document.querySelector('.view-all-products-link');
    const viewAllButton = document.querySelector('.view-all-results-button');
    viewAllButton.addEventListener('click', function () {
        const currentSearchValue = searchInput.value.trim();
        if (currentSearchValue) {
            const searchUrl = `/search/${encodeURIComponent(currentSearchValue)}`;
            window.location.href = searchUrl;
        }
    });
    viewAllProductsLink.addEventListener('click', function (event) {
        event.preventDefault();
        const currentSearchValue = searchInput.value.trim();
        if (currentSearchValue) {
            const searchUrl = `/search/${encodeURIComponent(currentSearchValue)}`;
            window.location.href = searchUrl;
        }
    });
}


// Mobile Live Search Functionality
document.addEventListener('DOMContentLoaded', function () {
    const searchModal = document.getElementById('searchModal');
    const closeSearchModal = document.getElementById('closeSearchModal');
    const searchInputModal = document.querySelector('#searchBoxModal .search-input');
    const searchResultsMobile = document.getElementById('searchResultsMobile');

    let debounceTimeout;

    // Open modal functionality
    document.getElementById('openSearchModal').addEventListener('click', () => {
        document.body.style.overflow = 'hidden';
        searchModal.classList.add('open');
    });

    // Close modal
    closeSearchModal.addEventListener('click', () => {
        document.body.style.overflow = '';
        searchModal.classList.remove('open');
        searchResultsMobile.innerHTML = '';
        searchInputModal.value = '';
    });

    // Debounce function
    const debounce = (callback, delay) => {
        clearTimeout(debounceTimeout);
        debounceTimeout = setTimeout(callback, delay);
    };

    // Fetch search results
    const fetchSearchResults = async (query) => {
        if (query.trim() === '') {
            searchResultsMobile.innerHTML = '';
            return;
        }

        try {
            const response = await fetch('/Home/LiveSearch', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ searchParam: query, totalCount: 6 })
            });

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            const data = await response.json();
            displayResults(data);
        } catch (error) {
            console.error('Error fetching search results:', error);
        }
    };

    // Display results
    const displayResults = (results) => {
        if (!results || results.length === 0) {
            searchResultsMobile.innerHTML = "<p style='padding: 10px; text-align: center;'>نتیجـه‌ای پیـدا نشـد!</p>";
            return;
        }

        let resultsHTML = '';

        // Define the desired order of search types
        const searchTypeOrder = [1, 2, 3]; // 1: Categories, 2: Brands, 3: Products

        // Iterate through the search types in the desired order
        searchTypeOrder.forEach((searchType) => {
            const result = results.find(r => r.SearchType === searchType);
            if (result) {
                resultsHTML += `<div class="search-results-section">`;
                if (searchType === 1) {
                    // Categories
                    resultsHTML += `<div class="search-results-section-title search-result-category">
                    <strong>دستـه‌بندی‌ها</strong>
                    <div><a href="#" class="view-all-products-link">مشاهده  نتایـج</a></div>
                    </div>`;
                } else if (searchType === 2) {
                    // Brands
                    resultsHTML += `<div class="search-results-section-title"><strong>برنـدها</strong></div>`;
                } else if (searchType === 3) {
                    // Products
                    resultsHTML += `<div class="search-results-section-title search-result-title-product">
                    <strong>محصـولات</strong>
                    </div>`;
                }

                resultsHTML += `<div class="search-results-items-order">`;
                result.SearchItems.forEach((item) => {
                    resultsHTML += `
                    <div class="search-result-item">
                        ${item.ImageUrl ? `<img src="${getFullImageUrl(item.ImageUrl)}" onClick="window.location.href='${item.Url}'" alt="${item.Title}" />` : ''}
                        <a href="${item.Url}" class="search-result-link${searchType === 1 ? ' search-result-link-category' :
                            searchType === 3 ? ' search-result-link-product' : ''
                        }">${item.Title}</a>
                    </div>
                `;
                });
                resultsHTML += `</div></div>`;
            }
        });

        resultsHTML += `
        <div class="view-all-results-container">
            <button class="view-all-results-button">مشاهده همه نتایـج</button>
        </div>
    `;

        searchResultsMobile.innerHTML = resultsHTML;
        addViewAllEventListeners();
    };

    // Utility function to get full image URL
    const getFullImageUrl = (relativePath) => {
        if (!relativePath) return '';
        return BASE_URL + relativePath.replace(/\\/g, '/');
    };

    // Add event listeners to "View All" buttons
    const addViewAllEventListeners = () => {
        const viewAllProductsLink = searchResultsMobile.querySelector('.view-all-products-link');
        const viewAllResultsButton = searchResultsMobile.querySelector('.view-all-results-button');

        if (viewAllProductsLink) {
            viewAllProductsLink.addEventListener('click', (event) => {
                event.preventDefault();
                navigateToSearchResults();
            });
        }

        if (viewAllResultsButton) {
            viewAllResultsButton.addEventListener('click', navigateToSearchResults);
        }
    };

    // Navigate to search results page
    const navigateToSearchResults = () => {
        const currentSearchValue = searchInputModal.value.trim();
        if (currentSearchValue) {
            window.location.href = `/search/${encodeURIComponent(currentSearchValue)}`;
        }
    };

    // Event listener for input
    searchInputModal.addEventListener('input', (e) => {
        debounce(() => fetchSearchResults(e.target.value), 300);
    });

    //delete local storage for orders tab in profile if user exit from orders profile page
    if (window.location.pathname !== '/profile' || window.location.search !== '?tab=orders') {
        localStorage.removeItem('selectedTab');
    }
});



        // Initialize the new products swiper

            var blogProductSwiper = new Swiper(".blogProductSwiper", {
                slidesPerView: 3, // Display 4 cards on desktop
                spaceBetween: 5, // Space between cards
                breakpoints: {
                    0: {
                        // For mobile screens
                        slidesPerView: 1, // Display 2 cards
                        spaceBetween: 0, // Smaller space
                    },
                    320: {
                        // For mobile screens
                        slidesPerView: 2, // Display 2 cards
                        spaceBetween: 2, // Smaller space
                    },
                    768: {
                        // For tablet screens
                        slidesPerView: 3, // Display 3 cards
                        spaceBetween: 3, // Medium space
                    },
                    1024: {
                        // For desktop and larger screens
                        slidesPerView: 3,
                        spaceBetween: 5,
                    },
                },
            });

        
