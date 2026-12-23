(() => {
    const form = document.querySelector("#revenue-filters");
    if (!form) return;
    const date = form.elements.namedItem("date");
    const results = document.querySelector("#revenue-results");
    const status = document.querySelector("#revenue-filter-status");
    let request, revision = 0;

    async function load(url, updateHistory = true) {
        request?.abort();
        const current = ++revision;
        results.removeAttribute("aria-busy");
        if (!date.value || !date.validity.valid) {
            status.textContent = "Chọn ngày để xem thống kê.";
            return;
        }
        if (!url) {
            url = new URL(form.action);
            url.search = new URLSearchParams(new FormData(form)).toString();
        }
        request = new AbortController();
        results.setAttribute("aria-busy", "true");
        status.textContent = "Đang cập nhật…";
        try {
            const response = await fetch(url, { signal: request.signal });
            if (!response.ok) throw new Error("Unable to load revenue");
            const html = new DOMParser().parseFromString(await response.text(), "text/html");
            const next = html.querySelector("#revenue-results");
            const nextOrders = html.querySelector("#revenue-orders-link");
            if (!next || !nextOrders) throw new Error("Invalid response or expired session");
            if (current !== revision) return;
            results.querySelectorAll("canvas[data-revenue-chart]").forEach(canvas => window.GiayPhoRevenueCharts?.destroy(canvas));
            results.replaceChildren(...next.childNodes);
            window.GiayPhoRevenueCharts?.init(results);
            status.textContent = "";
            if (updateHistory) history.pushState(null, "", url);
        } catch (error) {
            if (error.name !== "AbortError" && current === revision)
                status.textContent = "Chưa tải được thống kê. Bấm Xem báo cáo hoặc nhấn Enter để thử lại; nếu phiên đăng nhập đã hết hạn, hãy tải lại trang.";
        } finally {
            if (current === revision) results.removeAttribute("aria-busy");
        }
    }
    // Date changes remain drafts until the user submits the form.
    form.addEventListener("submit", event => { event.preventDefault(); load(); });
    window.addEventListener("popstate", () => {
        const url = new URL(location.href);
        const today = new Date();
        const localDate = `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, "0")}-${String(today.getDate()).padStart(2, "0")}`;
        date.value = url.searchParams.get("date") || localDate;
        date.classList.toggle("date-empty", !date.value);
        load(url, false);
    });
})();
