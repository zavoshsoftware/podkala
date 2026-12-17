(() => {
    "use strict";

    // نرمال‌سازی متن فارسی برای جست‌وجو: ی/ک عربی، نیم‌فاصله، فاصله‌های اضافه و حروف بزرگ و کوچک
    const normalize = text => (text || "")
        .replace(/ي/g, "ی").replace(/ك/g, "ک").replace(/[‌‏‎]/g, "")
        .replace(/\s+/g, " ").trim().toLowerCase();

    function enhance(select) {
        if (select.dataset.searchable === "ready") return;
        select.dataset.searchable = "ready";
        select.classList.add("pk-ss-native");
        select.tabIndex = -1;

        const root = document.createElement("div");
        root.className = "pk-ss";
        const button = document.createElement("button");
        button.type = "button";
        button.className = "pk-ss-button";
        button.setAttribute("aria-haspopup", "listbox");
        button.setAttribute("aria-expanded", "false");
        const panel = document.createElement("div");
        panel.className = "pk-ss-panel";
        panel.hidden = true;
        const search = document.createElement("input");
        search.type = "search";
        search.className = "pk-ss-search";
        search.placeholder = "جست‌وجو...";
        search.setAttribute("aria-label", "جست‌وجو در گزینه‌ها");
        search.autocomplete = "off";
        const list = document.createElement("ul");
        list.className = "pk-ss-list";
        list.setAttribute("role", "listbox");
        const empty = document.createElement("p");
        empty.className = "pk-ss-empty";
        empty.textContent = "موردی پیدا نشد.";
        empty.hidden = true;
        panel.append(search, list, empty);
        root.append(button, panel);
        select.after(root);

        let items = [];
        let active = -1;

        function syncButton() {
            const option = select.selectedOptions[0];
            button.textContent = option ? option.textContent : "";
            button.classList.toggle("is-placeholder", !select.value);
            button.disabled = select.disabled;
            root.classList.toggle("is-disabled", select.disabled);
        }

        function visibleItems() { return items.filter(item => !item.hidden); }

        function setActive(index) {
            const visible = visibleItems();
            visible.forEach(item => item.classList.remove("is-active"));
            if (!visible.length) { active = -1; return; }
            active = Math.max(0, Math.min(visible.length - 1, index));
            visible[active].classList.add("is-active");
            visible[active].scrollIntoView({ block: "nearest" });
        }

        function filter() {
            const query = normalize(search.value);
            items.forEach(item => { item.hidden = !!query && !normalize(item.textContent).includes(query); });
            empty.hidden = visibleItems().length > 0;
            setActive(0);
        }

        function build() {
            list.replaceChildren();
            items = [...select.options].filter(option => option.value !== "").map(option => {
                const item = document.createElement("li");
                item.setAttribute("role", "option");
                item.dataset.value = option.value;
                item.textContent = option.textContent;
                item.setAttribute("aria-selected", String(option.value === select.value));
                list.appendChild(item);
                return item;
            });
            syncButton();
            filter();
        }

        function open() {
            if (select.disabled) return;
            panel.hidden = false;
            button.setAttribute("aria-expanded", "true");
            search.value = "";
            filter();
            const selectedIndex = visibleItems().findIndex(item => item.dataset.value === select.value);
            setActive(selectedIndex >= 0 ? selectedIndex : 0);
            search.focus();
        }

        function close(focusButton) {
            if (panel.hidden) return;
            panel.hidden = true;
            button.setAttribute("aria-expanded", "false");
            if (focusButton) button.focus();
        }

        function choose(item) {
            if (!item) return;
            select.value = item.dataset.value;
            select.dispatchEvent(new Event("change", { bubbles: true }));
            syncButton();
            items.forEach(other => other.setAttribute("aria-selected", String(other === item)));
            close(true);
        }

        button.addEventListener("click", event => {
            event.preventDefault();
            panel.hidden ? open() : close(true);
        });
        panel.addEventListener("click", event => {
            event.preventDefault();
            const item = event.target.closest("li");
            if (item) choose(item);
        });
        search.addEventListener("input", filter);
        search.addEventListener("keydown", event => {
            if (event.key === "ArrowDown") { event.preventDefault(); setActive(active + 1); }
            else if (event.key === "ArrowUp") { event.preventDefault(); setActive(active - 1); }
            else if (event.key === "Enter") { event.preventDefault(); choose(visibleItems()[active]); }
            else if (event.key === "Escape") { event.preventDefault(); close(true); }
            else if (event.key === "Tab") close(false);
        });
        button.addEventListener("keydown", event => {
            if (event.key === "ArrowDown" || event.key === "ArrowUp") { event.preventDefault(); open(); }
        });
        document.addEventListener("click", event => { if (!root.contains(event.target)) close(false); });
        select.addEventListener("change", syncButton);
        // گزینه‌های شهر بعد از انتخاب استان با جاوااسکریپت پر می‌شوند
        new MutationObserver(build).observe(select, { childList: true, attributes: true, attributeFilter: ["disabled"] });
        select.addEventListener("invalid", () => root.classList.add("is-invalid"));
        select.addEventListener("change", () => root.classList.remove("is-invalid"));
        build();
    }

    document.querySelectorAll("select[data-searchable], #checkout-province, #checkout-city").forEach(enhance);
})();
