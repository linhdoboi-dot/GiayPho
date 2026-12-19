(() => {
    const form = document.querySelector("#admin-list-filters");
    if (!form) return;
    const search = form.elements.namedItem("search");
    const results = document.querySelector("#admin-list-results");
    const summary = document.querySelector("#admin-result-summary");
    const reset = document.querySelector("#admin-reset-filters");
    const status = document.querySelector("#admin-filter-status");
    let timer, request;
    let revision = 0, composing = false;

    function cancel() {
        clearTimeout(timer);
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
        status.textContent = "Đang tìm sản phẩm…";
        try {
            const response = await fetch(url, { signal: request.signal });
            if (!response.ok) throw new Error("Unable to load products");
            const html = new DOMParser().parseFromString(await response.text(), "text/html");
            const nextResults = html.querySelector("#admin-list-results");
            const nextSummary = html.querySelector("#admin-result-summary");
            const nextReset = html.querySelector("#admin-reset-filters");
            if (!nextResults || !nextSummary || !nextReset) throw new Error("Invalid response or expired session");
            if (current !== revision) return;
            results.replaceChildren(...nextResults.childNodes);
            summary.textContent = nextSummary.textContent;
            reset.hidden = nextReset.hidden;
            status.textContent = "";
            if (updateHistory) history.pushState(null, "", url);
        } catch (error) {
            if (error.name !== "AbortError" && current === revision)
                status.textContent = "Chưa tải được sản phẩm. Nhấn Enter để thử lại; nếu phiên đăng nhập đã hết hạn, hãy tải lại trang.";
        } finally {
            if (current === revision) results.removeAttribute("aria-busy");
        }
    }
    function schedule() {
        cancel();
        if (!composing) timer = setTimeout(() => load(), 350);
    }
    search.addEventListener("input", schedule);
    search.addEventListener("compositionstart", () => { composing = true; cancel(); });
    search.addEventListener("compositionend", () => { composing = false; schedule(); });
    form.querySelectorAll("select").forEach(select => select.addEventListener("change", () => {
        if (!composing) load();
    }));
    form.addEventListener("submit", event => {
        event.preventDefault();
        if (!composing) load();
    });
    function plainClick(event) {
        return event.button === 0 && !event.ctrlKey && !event.metaKey && !event.shiftKey && !event.altKey;
    }
    function restore(url) {
        for (const name of ["search", "brand", "category"]) form.elements.namedItem(name).value = url.searchParams.get(name) ?? "";
    }
    function clear(event) {
        if (!plainClick(event)) return;
        event.preventDefault();
        const url = new URL(form.action);
        url.search = "";
        restore(url);
        search.focus();
        load(url);
    }
    reset.addEventListener("click", clear);
    results.addEventListener("click", event => {
        const link = event.target.closest("a");
        if (!link || !plainClick(event)) return;
        if (link.closest(".admin-empty-row")) { clear(event); return; }
        if (!link.closest(".pagination")) return;
        event.preventDefault();
        load(new URL(link.href));
    });
    window.addEventListener("popstate", () => {
        const url = new URL(location.href);
        restore(url);
        load(url, false);
    });
})();
