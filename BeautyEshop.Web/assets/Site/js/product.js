document.addEventListener("DOMContentLoaded", setSelectedOptionFromURL);

// filter accordian
function toggleAccordion(element) {
  var accordion = element.parentElement;
  var content = accordion.querySelector(".accordion-content");

  // Toggle active class
  accordion.classList.toggle("active");

  // Adjust the height based on the content
  if (accordion.classList.contains("active")) {
    content.style.maxHeight = content.scrollHeight + "px";
  } else {
    content.style.maxHeight = "0";
  }
}
//price filter
var inputLeft = document.getElementById("input-left");
var inputRight = document.getElementById("input-right");

var thumbLeft = document.querySelector(".slider > .thumb.left");
var thumbRight = document.querySelector(".slider > .thumb.right");
var range = document.querySelector(".slider > .range");

function setLeftValue() {
  var _this = inputLeft,
    min = parseInt(_this.min),
    max = parseInt(_this.max);

  _this.value = Math.min(parseInt(_this.value), parseInt(inputRight.value) - 1);

  var percent = ((_this.value - min) / (max - min)) * 100;

  thumbLeft.style.left = percent + "%";
  range.style.left = percent + "%";
}
if (inputLeft && inputRight && thumbLeft && thumbRight && range) {
setLeftValue();
}

function setRightValue() {
  var _this = inputRight,
    min = parseInt(_this.min),
    max = parseInt(_this.max);

  _this.value = Math.max(parseInt(_this.value), parseInt(inputLeft.value) + 1);

  var percent = ((_this.value - min) / (max - min)) * 100;

  thumbRight.style.right = 100 - percent + "%";
  range.style.right = 100 - percent + "%";
}
if (inputLeft && inputRight && thumbLeft && thumbRight && range) {
setRightValue();

inputLeft.addEventListener("input", setLeftValue);
inputRight.addEventListener("input", setRightValue);

inputLeft.addEventListener("mouseover", function () {
  thumbLeft.classList.add("hover");
});
inputLeft.addEventListener("mouseout", function () {
  thumbLeft.classList.remove("hover");
});
inputLeft.addEventListener("mousedown", function () {
  thumbLeft.classList.add("active");
});
inputLeft.addEventListener("mouseup", function () {
  thumbLeft.classList.remove("active");
});

inputRight.addEventListener("mouseover", function () {
  thumbRight.classList.add("hover");
});
inputRight.addEventListener("mouseout", function () {
  thumbRight.classList.remove("hover");
});
inputRight.addEventListener("mousedown", function () {
  thumbRight.classList.add("active");
});
inputRight.addEventListener("mouseup", function () {
  thumbRight.classList.remove("active");
});

}

// sortToggleDropdown
function sortToggleDropdown() {
  const dropdown = document.getElementById("dropdownMenu");
  dropdown.style.display =
    dropdown.style.display === "block" ? "none" : "block";
}

function selectOption(event) {
    const selectedText = event.target.innerText;
    const button = document.querySelector(".hamburger-icon span");
    button.innerText = selectedText;

    // Map options to sort values
    const sortMap = {
        'بیشترین بازدید': 'most-viewed',
        'ارزان‌ترین': 'cheapest',
        'گران‌ترین': 'most-expensive',
        'جدیدترین': 'newest'
    };

    const selectedSort = sortMap[selectedText] || '';

    // Get the current URL and its search params
    const url = new URL(window.location.href);
    const params = new URLSearchParams(url.search);

    // Add or update the 'sort' parameter
    params.set('sort', selectedSort);

    // Update the URL with the new params
    window.location.href = url.pathname + '?' + params.toString();
}

// This function runs when the page loads
function setSelectedOptionFromURL() {
    const url = new URL(window.location.href);
    const params = new URLSearchParams(url.search);
    const selectedSort = params.get('sort');

    const reverseSortMap = {
        'most-viewed': 'بیشترین بازدید',
        'cheapest': 'ارزان‌ترین',
        'most-expensive': 'گران‌ترین',
        'newest': 'جدیدترین'
    };

    const selectedText = reverseSortMap[selectedSort] || '';

    if (selectedText) {
        const button = document.querySelector(".hamburger-icon span");
        button.innerText = selectedText;

        const dropdownItems = document.querySelectorAll('#dropdownMenu p');
        dropdownItems.forEach(item => {
            if (item.innerText === selectedText) {
                item.style.fontWeight = 'bold';
            } else {
                item.style.fontWeight = 'normal';
            }
        });
    }
}


// mobile menubar - open
document
  .getElementById("navbar-open-btn")
  .addEventListener("click", function () {
    document.querySelector(".mobile-navbar").classList.add("active");
  });

// mobile menubar - close
document.querySelector(".close-btn").addEventListener("click", function () {
  document.querySelector(".mobile-navbar").classList.remove("active");
});

// filter menubar - open
document
  .getElementById("filter-toggle-btn")
  .addEventListener("click", function () {
    document.querySelector(".filter-container").classList.add("active");
  });

// filter menubar - close
document
  .querySelector(".filter-close-btn")
  .addEventListener("click", function () {
    document.querySelector(".filter-container").classList.remove("active");
  });


  // Function to add filter tag
function addFilterTag(filterText) {
  const filterTagsContainer = document.querySelector('.filter-tags');
  const filterTag = document.createElement('div');
  filterTag.classList.add('filter-tag');
  filterTag.innerHTML = `
      <button class="close-btn">&times;</button>
      <span class="filter-text">${filterText}</span>
  `;
  filterTagsContainer.appendChild(filterTag);
}

// Function to clear all filter tags
function clearFilterTags() {
  const filterTagsContainer = document.querySelector('.filter-tags');
  filterTagsContainer.innerHTML = `
      <div class="clear-filters">
          <i class="trash-icon"></i>
          <span>حذف همه فیلتر ها</span>
      </div>
  `;
}

// Event listener for clear filters button
document.querySelector('.clear-filters').addEventListener('click', clearFilterTags);

// Event listener for close buttons in filter tags
document.querySelector('.filter-tags').addEventListener('click', function(event) {
  if (event.target.classList.contains('close-btn')) {
      event.target.parentElement.remove();
  }
});

// Event listener for checkbox
document.querySelector('.checkbox').addEventListener('change', function() {
  if (this.checked) {
      addFilterTag('فقط کالاهای موجود');
  } else {
      const filterTag = document.querySelector('.filter-tag .filter-text:contains("فقط کالاهای موجود")');
      if (filterTag) {
          filterTag.parentElement.remove();
      }
  }
});

// Event listener for price range inputs
document.querySelectorAll('.price-number-input').forEach(function(input) {
  input.addEventListener('input', function() {
      const minPrice = document.getElementById('min-price').value;
      const maxPrice = document.getElementById('max-price').value;
      addFilterTag(`قیمت: ${minPrice} - ${maxPrice} تومان`);
  });
});

// Event listener for color boxes
document.querySelectorAll('.color-box').forEach(function(colorBox) {
  colorBox.addEventListener('click', function() {
      addFilterTag(`رنگ: ${colorBox.classList[1]}`);
  });
});

// Event listener for checkboxes in accordion content
document.querySelectorAll('.accordion-content input[type="checkbox"]').forEach(function(checkbox) {
  checkbox.addEventListener('change', function() {
      if (this.checked) {
          const optionText = this.parentElement.querySelector('span').textContent;
          addFilterTag(optionText);
      } else {
          const filterTag = document.querySelector(`.filter-tag .filter-text:contains("${this.parentElement.querySelector('span').textContent}")`);
          if (filterTag) {
              filterTag.parentElement.remove();
          }
      }
  });
});

// Event listener for submit button
document.querySelector('.filter-submit-btn').addEventListener('click', function() {
  // Clear existing filter tags
  clearFilterTags();

  // Add filter tags for desktop users
  document.querySelectorAll('.filter-tag .filter-text').forEach(function(filterText) {
      addFilterTag(filterText.textContent);
  });
});



