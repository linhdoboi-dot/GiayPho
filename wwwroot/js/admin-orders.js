(() => {
    const form = document.querySelector("#order-filters");
    if (!form) return;
    const results = document.querySelector("#order-results");
    const status = document.querySelector("#order-filter-status");
    const composing = new Set();
    let request, revision = 0;

    function cancel() {
        request?.abort();
        revision++;
        results.removeAttribute("aria-busy");
    }
    function currentUrl() {
        const url = new URL(form.action);
        url.search = new URLSearchParams(new FormData(form)).toString();
        return url;
    }
    async function load(url = currentUrl(), updateHistory = true) {
        cancel();
        const current = revision;
        request = new AbortController();
        results.setAttribute("aria-busy", "true");
        status.textContent = "Đang tìm đơn hàng…";
        try {
            const response = await fetch(url, { signal: request.signal });
            if (!response.ok) throw new Error("Unable to load orders");
            const html = new DOMParser().parseFromString(await response.text(), "text/html");
            const nextResults = html.querySelector("#order-results");
            if (!nextResults) throw new Error("Invalid response or expired session");
            if (current !== revision) return;
            results.replaceChildren(...nextResults.childNodes);
            status.textContent = "";
            if (updateHistory) history.pushState(null, "", url);
        } catch (error) {
            if (error.name !== "AbortError" && current === revision)
                status.textContent = "Chưa tải được đơn hàng. Bấm Áp dụng hoặc nhấn Enter để thử lại; nếu phiên đăng nhập đã hết hạn, hãy tải lại trang.";
        } finally {
            if (current === revision) results.removeAttribute("aria-busy");
        }
    }
    // Field changes are drafts until Apply or Enter submits the form.
    form.addEventListener("search:clear", event => {
        composing.delete(event.target);
        load();
    });
    form.querySelectorAll('input[type="search"]').forEach(input => {
        input.addEventListener("compositionstart", () => { composing.add(input); });
        input.addEventListener("compositionend", () => { composing.delete(input); });
    });
    form.addEventListener("submit", event => {
        event.preventDefault();
        if (composing.size) return;
        const focused = document.activeElement;
        if (focused?.matches('input[type="search"]') && focused.form === form) focused.blur();
        load();
    });
    function restore(url) {
        for (const name of ["orderNumber", "customerName", "date", "status"])
            form.elements.namedItem(name).value = url.searchParams.get(name) ?? "";
        const date = form.elements.namedItem("date");
        date.classList.toggle("date-empty", !date.value);
        form.querySelectorAll('input[type="search"]').forEach(input => input.dispatchEvent(new Event("input", { bubbles: true })));
    }
    results.addEventListener("click", event => {
        const link = event.target.closest("a");
        if (!link || event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
        if (link.id !== "order-reset-filters" && !link.closest(".pagination")) return;
        event.preventDefault();
        const url = new URL(link.href);
        if (link.id === "order-reset-filters") {
            restore(url);
            form.elements.namedItem("orderNumber").focus();
        }
        load(url);
    });
    window.addEventListener("popstate", () => {
        const url = new URL(location.href);
        restore(url);
        load(url, false);
    });
})();
