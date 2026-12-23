(() => {
    const form = document.querySelector("#catalog-form");
    const drawer = document.querySelector("#filter-drawer");
    if (!form || !drawer) return;
    const search = form.elements.namedItem("search");
    const min = form.elements.namedItem("minPrice");
    const max = form.elements.namedItem("maxPrice");
    const apply = document.querySelector("#apply-filters");
    const preview = document.querySelector("#filter-preview");
    const status = document.querySelector("#catalog-status");
    const results = document.querySelector("#catalog-results");
    const count = document.querySelector("#catalog-result-count");
    const badge = document.querySelector("#filter-count");
    const outside = document.querySelector("#applied-filter-chips");
    const draftChips = document.querySelector("#filter-chips");
    const selected = document.querySelector("#selected-filters");
    const reset = document.querySelector("#reset-catalog");
    let applied = new FormData(form);
    if (new URL(location.href).searchParams.has("page"))
        applied.set("page", new URL(location.href).searchParams.get("page"));
    let previewTimer, resultRequest, previewRequest;
    let resultRevision = 0, previewRevision = 0;
    let composing = false;

    function restore(data) {
        [...form.elements].filter(input => input.tagName === "INPUT").forEach(input => {
            if (input.type === "checkbox" || input.type === "radio")
                input.checked = data.getAll(input.name).includes(input.value)
                    || (input.type === "radio" && !data.has(input.name) && (input.value === "" || input.value === "false"));
            else input.value = data.get(input.name) ?? "";
        });
        max.setCustomValidity("");
        search.dispatchEvent(new Event("input", { bubbles: true }));
    }
    function urlFor(data) {
        const url = new URL(form.action);
        url.search = new URLSearchParams(data).toString();
        return url;
    }
    function entries(data) {
        const items = [];
        const add = (text, keys, value) => items.push({ text, keys, value });
        if (data.get("search")?.trim()) add(`Tìm: ${data.get("search").trim()}`, ["search"]);
        for (const [key, label] of [["brands", "Hãng"], ["types", "Loại"], ["sizes", "Size"]])
            data.getAll(key).forEach(value => add(`${label}: ${value}`, [key], value));
        const sort = data.get("sort");
        if (sort === "asc" || sort === "desc") add(sort === "asc" ? "Giá thấp đến cao" : "Giá cao đến thấp", ["sort"]);
        if (data.get("onSale") === "true") add("Đang giảm giá", ["onSale"]);
        const money = value => `${new Intl.NumberFormat("vi-VN").format(Number(value))} đ`;
        const low = data.get("minPrice"), high = data.get("maxPrice");
        if (low || high) add(low && high ? `${money(low)} – ${money(high)}` : low ? `Từ ${money(low)}` : `Đến ${money(high)}`, ["minPrice", "maxPrice"]);
        return items;
    }
    function remove(data, item) {
        item.keys.forEach(key => {
            const remaining = item.value === undefined ? [] : data.getAll(key).filter(value => value !== item.value);
            data.delete(key);
            remaining.forEach(value => data.append(key, value));
            if (key === "sort") data.set(key, "");
            if (key === "onSale") data.set(key, "false");
        });
    }
    function renderChips(container, data, onRemove) {
        container.replaceChildren();
        entries(data).filter(item => !item.keys.includes("search")).forEach(item => {
            const chip = document.createElement("span");
            chip.className = "badge rounded-pill bg-light text-dark border d-inline-flex align-items-center gap-2";
            const label = document.createElement("span");
            label.textContent = item.text;
            const close = document.createElement("button");
            close.type = "button";
            close.className = "btn-close";
            close.setAttribute("aria-label", `Xóa ${item.text}`);
            close.addEventListener("click", () => { remove(data, item); onRemove(data); });
            chip.append(label, close);
            container.append(chip);
        });
        container.hidden = container.children.length === 0;
    }
    function renderApplied() {
        renderChips(outside, FormDataCopy(applied), data => {
            data.delete("page");
            search.focus();
            loadResults(data);
        });
        const filterCount = entries(applied).filter(item => !item.keys.includes("search")).length;
        badge.textContent = filterCount;
        badge.hidden = filterCount === 0;
        reset.hidden = entries(applied).length === 0;
        reset.textContent = "Xóa bộ lọc";
        renderSummary();
    }
    function renderSummary() {
        const total = count.dataset.total;
        const hasFilters = entries(applied).length > 0;
        status.parentElement.hidden = !hasFilters;
        status.textContent = !hasFilters ? ""
            : Number(total) > 0 ? `Tìm thấy ${total} sản phẩm.` : "Không tìm thấy sản phẩm phù hợp.";
    }
    // FormData's constructor accepts a form, so copy entries explicitly.
    function FormDataCopy(source) {
        const copy = new FormData();
        for (const [key, value] of source) copy.append(key, value);
        return copy;
    }
    function stopResults() {
        resultRequest?.abort();
        resultRevision++;
        results.removeAttribute("aria-busy");
    }
    async function loadResults(data, url = urlFor(data), historyMode = "push", closeDrawer = false) {
        stopResults();
        const revision = resultRevision;
        resultRequest = new AbortController();
        results.setAttribute("aria-busy", "true");
        status.textContent = "Đang tìm sản phẩm…";
        status.parentElement.hidden = false;
        try {
            const response = await fetch(url, { signal: resultRequest.signal });
            if (!response.ok) throw new Error("Results unavailable");
            const html = new DOMParser().parseFromString(await response.text(), "text/html");
            const nextResults = html.querySelector("#catalog-results");
            const nextCount = html.querySelector("#catalog-result-count");
            if (!nextResults || !nextCount) throw new Error("Invalid results");
            if (revision !== resultRevision) return;
            results.replaceChildren(...nextResults.childNodes);
            count.textContent = nextCount.textContent;
            count.dataset.total = nextCount.dataset.total;
            applied = FormDataCopy(data);
            restore(applied);
            renderApplied();
            if (historyMode === "push") history.pushState(null, "", url);
            if (closeDrawer) bootstrap.Offcanvas.getOrCreateInstance(drawer).hide();
        } catch (error) {
            if (error.name !== "AbortError" && revision === resultRevision) {
                status.textContent = "Chưa tải được sản phẩm. Nhấn Enter trong ô tìm kiếm để thử lại.";
                if (closeDrawer) preview.textContent = "Chưa tải được sản phẩm. Nhấn Xem sản phẩm để thử lại.";
            }
        } finally {
            if (revision === resultRevision) results.removeAttribute("aria-busy");
        }
    }
    function stopPreview() {
        clearTimeout(previewTimer);
        previewRequest?.abort();
        previewRevision++;
    }
    function updateDraft() {
        stopPreview();
        const data = new FormData(form);
        renderChips(draftChips, data, changed => {
            restore(changed);
            updateDraft();
            document.querySelector("#clear-filters").focus();
        });
        selected.hidden = draftChips.children.length === 0;
        max.setCustomValidity(min.value !== "" && max.value !== "" && Number(min.value) > Number(max.value)
            ? "Giá đến phải lớn hơn hoặc bằng giá từ." : "");
        apply.disabled = !min.validity.valid || !max.validity.valid;
        if (apply.disabled) {
            preview.textContent = "Vui lòng kiểm tra khoảng giá đã nhập.";
            apply.textContent = "Xem sản phẩm";
            return;
        }
        preview.textContent = "Đang đếm sản phẩm…";
        apply.textContent = "Xem sản phẩm";
        const revision = previewRevision;
        previewTimer = setTimeout(async () => {
            previewRequest = new AbortController();
            try {
                const response = await fetch(urlFor(data), { signal: previewRequest.signal });
                if (!response.ok) throw new Error("Preview unavailable");
                const html = new DOMParser().parseFromString(await response.text(), "text/html");
                const total = html.querySelector("#catalog-result-count")?.dataset.total;
                if (total === undefined) throw new Error("Count unavailable");
                if (revision !== previewRevision) return;
                preview.textContent = `Tìm thấy ${total} sản phẩm`;
                apply.textContent = `Xem ${total} sản phẩm`;
            } catch (error) {
                if (error.name !== "AbortError" && revision === previewRevision)
                    preview.textContent = "Nhấn Xem sản phẩm để tải kết quả.";
            }
        }, 250);
    }
    // Typing only edits the draft keyword; Enter submits the search.
    search.addEventListener("search:clear", () => {
        composing = false;
        const data = FormDataCopy(applied);
        data.delete("page");
        data.set("search", "");
        loadResults(data);
    });
    reset.addEventListener("click", event => {
        if (event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
        event.preventDefault();
        search.focus();
        const data = new FormData();
        data.set("sort", "");
        data.set("onSale", "false");
        loadResults(data);
    });
    search.addEventListener("compositionstart", () => { composing = true; });
    search.addEventListener("compositionend", () => { composing = false; });
    form.addEventListener("submit", event => {
        event.preventDefault();
        if (composing) return;
        const open = drawer.classList.contains("show");
        if (open && (!min.reportValidity() || !max.reportValidity())) return;
        const data = open ? new FormData(form) : FormDataCopy(applied);
        data.delete("page");
        if (!open) data.set("search", search.value);
        if (document.activeElement === search) search.blur();
        loadResults(data, urlFor(data), "push", open);
    });
    drawer.addEventListener("show.bs.offcanvas", () => {
        stopResults();
        const currentSearch = search.value;
        restore(applied);
        search.value = currentSearch;
        renderSummary();
        updateDraft();
    });
    drawer.addEventListener("hidden.bs.offcanvas", () => {
        stopPreview();
        // Closing without applying discards draft choices.
        stopResults();
        restore(applied);
        document.querySelector("#open-filters").focus();
    });
    drawer.addEventListener("input", updateDraft);
    document.querySelector("#clear-filters").addEventListener("click", () => {
        const empty = new FormData();
        empty.set("search", search.value);
        empty.set("sort", "");
        empty.set("onSale", "false");
        restore(empty);
        updateDraft();
    });
    results.addEventListener("click", event => {
        const link = event.target.closest("a");
        if (!link || event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
        if (!link.closest(".pagination") && !link.closest(".alert")) return;
        event.preventDefault();
        const url = new URL(link.href);
        const data = new FormData();
        for (const [key, value] of url.searchParams) data.append(key, value);
        loadResults(data, url);
    });
    window.addEventListener("popstate", () => {
        const data = new FormData();
        for (const [key, value] of new URL(location.href).searchParams) data.append(key, value);
        loadResults(data, new URL(location.href), "none", drawer.classList.contains("show"));
    });
    renderApplied();
})();
