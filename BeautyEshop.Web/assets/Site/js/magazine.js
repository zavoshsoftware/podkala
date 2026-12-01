(() => {
    const input = document.getElementById("magazine-search");
    const cards = [...document.querySelectorAll("[data-magazine-entry]")];
    const empty = document.querySelector("[data-magazine-empty]");
    const normalize = value => value.toLocaleLowerCase("fa").replace(/ي/g, "ی").replace(/ك/g, "ک").trim();
    function filter() {
        const query = normalize(input.value);
        cards.forEach(card => {
            const text = [...card.querySelectorAll("h2, time, .pk-magazine-excerpt")].map(node => node.textContent).join(" ");
            card.hidden = !normalize(text).includes(query);
        });
        empty.hidden = cards.some(card => !card.hidden);
    }
    input.value = new URLSearchParams(location.search).get("q") || "";
    input.addEventListener("input", filter);
    filter();
})();
