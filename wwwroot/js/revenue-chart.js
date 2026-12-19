(() => {
    const instances = new WeakMap();
    const money = value => `${new Intl.NumberFormat("vi-VN").format(value)} đ`;
    const fullDate = date => date.split("-").reverse().join("/");
    function destroy(canvas) {
        const instance = instances.get(canvas);
        if (!instance) return;
        instance.events.abort();
        instance.chart.destroy();
        instances.delete(canvas);
    }
    function create(canvas, points, options = {}) {
        if (!window.Chart || !points.length) return null;
        destroy(canvas);
        const styles = getComputedStyle(document.documentElement);
        const accent = styles.getPropertyValue("--lime").trim() || "#d3f457";
        const ink = styles.getPropertyValue("--ink").trim() || "#1d201c";
        const muted = styles.getPropertyValue("--muted").trim() || "#60675e";
        const line = styles.getPropertyValue("--line").trim() || "#dfe3d8";
        const reducedMotion = window.matchMedia?.("(prefers-reduced-motion: reduce)").matches;
        const font = { family: getComputedStyle(document.body).fontFamily, size: 12 };
        const selected = options.selectedDate || canvas.dataset.selectedDate;
        let keyboardIndex = Math.max(0, points.findIndex(point => point.date === selected));
        let pointerType = "", touchIndex = -1;
        const events = new AbortController();
        const onSelect = options.onSelect || (point => {
            const url = new URL(point.ordersUrl, location.href);
            if (url.origin === location.origin) location.assign(url.href);
        });
        const chart = new Chart(canvas, {
            type: "bar",
            plugins: [{
                id: "revenueKeyboardFocus",
                afterDatasetsDraw(chart) {
                    if (document.activeElement !== canvas || !canvas.matches(":focus-visible")) return;
                    const bar = chart.getDatasetMeta(0).data[keyboardIndex];
                    if (!bar) return;
                    const height = Math.max(8, Math.abs(bar.base - bar.y));
                    const top = Math.min(bar.y, bar.base - height);
                    const context = chart.ctx;
                    context.save();
                    context.strokeStyle = ink;
                    context.lineWidth = 2;
                    context.beginPath();
                    context.roundRect(bar.x - bar.width / 2 - 4, top - 4, bar.width + 8, height + 8, 8);
                    context.stroke();
                    context.restore();
                }
            }],
            data: {
                labels: points.map(point => fullDate(point.date).slice(0, 5)),
                datasets: [{ label: "Doanh thu", data: points.map(point => point.amount),
                    backgroundColor: points.map(point => point.date === selected ? accent : "#dfeabb"),
                    hoverBackgroundColor: points.map(point => point.date === selected ? "#bedc3f" : "#c7dda0"),
                    borderRadius: 8, borderSkipped: "bottom", borderWidth: 0,
                    maxBarThickness: 64, categoryPercentage: .8, barPercentage: .75 }]
            },
            options: {
                responsive: true, maintainAspectRatio: false, locale: "vi-VN",
                animation: reducedMotion ? false : { duration: 400 },
                interaction: { mode: "index", axis: "x", intersect: false },
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        backgroundColor: ink, titleColor: "#fff", bodyColor: "#fff",
                        padding: 12, cornerRadius: 12, displayColors: false, titleFont: { ...font, weight: "700" }, bodyFont: font,
                        callbacks: {
                            title: items => fullDate(points[items[0].dataIndex].date),
                            label: item => `Doanh thu: ${money(item.parsed.y)}`
                        }
                    }
                },
                scales: {
                    x: {
                        grid: { display: false }, border: { color: line },
                        ticks: {
                            color: context => points[context.index]?.date === selected ? ink : muted,
                            font: context => ({ ...font, weight: points[context.index]?.date === selected ? "700" : "400" }),
                            maxRotation: 0, autoSkip: false
                        }
                    },
                    y: {
                        beginAtZero: true, grid: { color: line }, border: { display: false },
                        ticks: { color: muted, font, precision: 0, maxTicksLimit: 5,
                            callback: value => new Intl.NumberFormat("vi-VN", { notation: "compact", maximumFractionDigits: 1 }).format(value) + " đ" }
                    }
                },
                onHover: (event, elements) => canvas.style.cursor = elements.length ? "pointer" : "default",
                onClick: (event, elements) => {
                    if (!elements.length) return;
                    const index = elements[0].index;
                    if (pointerType === "touch" && touchIndex !== index) {
                        touchIndex = index;
                        preview(index);
                        return;
                    }
                    onSelect(points[index]);
                }
            }
        });
        function preview(index) {
            keyboardIndex = index;
            const active = [{ datasetIndex: 0, index }];
            const element = chart.getDatasetMeta(0).data[index];
            chart.setActiveElements(active);
            chart.tooltip.setActiveElements(active, { x: element.x, y: element.y });
            chart.update("none");
            const status = canvas.closest("[data-revenue-panel]")?.querySelector("[data-revenue-status]");
            if (status) status.textContent = `${fullDate(points[index].date)}: ${money(points[index].amount)}. Nhấn Enter để xem đơn hàng.`;
        }
        function clearPreview() {
            touchIndex = -1;
            chart.setActiveElements([]);
            chart.tooltip.setActiveElements([], { x: 0, y: 0 });
            chart.update("none");
        }
        canvas.addEventListener("pointerdown", event => pointerType = event.pointerType, { signal: events.signal });
        canvas.addEventListener("focus", () => preview(keyboardIndex), { signal: events.signal });
        canvas.addEventListener("blur", clearPreview, { signal: events.signal });
        canvas.addEventListener("keydown", event => {
            if (["ArrowLeft", "ArrowRight", "Home", "End"].includes(event.key)) {
                event.preventDefault();
                const next = event.key === "Home" ? 0 : event.key === "End" ? points.length - 1
                    : Math.max(0, Math.min(points.length - 1, keyboardIndex + (event.key === "ArrowRight" ? 1 : -1)));
                preview(next);
            } else if (event.key === "Enter" || event.key === " ") {
                event.preventDefault();
                onSelect(points[keyboardIndex]);
            } else if (event.key === "Escape") clearPreview();
        }, { signal: events.signal });
        document.addEventListener("pointerdown", event => {
            if (touchIndex !== -1 && event.target !== canvas) clearPreview();
        }, { signal: events.signal });
        instances.set(canvas, { chart, events });
        return chart;
    }
    function init(root = document) {
        root.querySelectorAll("canvas[data-revenue-chart]").forEach(canvas => {
            const data = canvas.closest("[data-revenue-panel]")?.querySelector("script[data-revenue-points]");
            if (data && !instances.has(canvas)) create(canvas, JSON.parse(data.textContent));
        });
    }
    window.GiayPhoRevenueCharts = { create, destroy, init };
    init();
})();
