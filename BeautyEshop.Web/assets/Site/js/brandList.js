document.addEventListener('DOMContentLoaded', function () {
    // Get references to the search input and brand list items
    const searchInput = document.querySelector('.brandlist-search-input');
    const brandItems = document.querySelectorAll('.brandlist-item');

    // Add an event listener to the search input for real-time filtering
    searchInput.addEventListener('input', function () {
        const searchTerm = searchInput.value.toLowerCase().trim();

        brandItems.forEach(item => {
            const brandName = item.querySelector('.brandlist-item-title').innerText.toLowerCase();

            // Check if the brand name includes the search term
            if (brandName.includes(searchTerm)) {
                item.style.display = 'flex'; // Show matching items
            } else {
                item.style.display = 'none'; // Hide non-matching items
            }
        });

        // Show or hide entire brand sections based on item visibility
        const brandSections = document.querySelectorAll('.brandlist-section');
        brandSections.forEach(section => {
            const itemsInSection = section.querySelectorAll('.brandlist-item');
            const hasVisibleItems = Array.from(itemsInSection).some(item => item.style.display === 'flex');

            // Show section if it has at least one visible item
            section.style.display = hasVisibleItems ? 'block' : 'none';
        });
    });
});