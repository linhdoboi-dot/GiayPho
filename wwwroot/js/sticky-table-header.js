(() => {
    const records = new Map();
    let frame;
    const schedule = () => {
        if (!frame) frame = requestAnimationFrame(update);
    };
    const resize = new ResizeObserver(schedule);

    function update() {
        frame = null;
        for (const [table, record] of records) {
            if (!table.isConnected) {
                record.overlay.remove();
                resize.unobserve(table);
                resize.unobserve(record.wrapper);
                records.delete(table);
            }
        }
        document.querySelectorAll(".table-responsive > .admin-table").forEach(table => {
            const head = table.tHead;
            if (!head) return;
            const wrapper = table.parentElement;
            const bounds = table.getBoundingClientRect();
            const header = head.getBoundingClientRect();
            let record = records.get(table);
            // Pin only after the original table heading leaves the viewport.
            const visible = header.top < 0 && bounds.bottom > 0 && header.height > 0;
            if (!visible) {
                if (record) record.overlay.hidden = true;
                return;
            }
            if (!record) {
                const overlay = document.createElement("div");
                overlay.className = "sticky-table-header";
                overlay.setAttribute("aria-hidden", "true");
                overlay.inert = true;
                const viewport = document.createElement("div");
                viewport.className = "sticky-table-header-viewport";
                overlay.append(viewport);
                document.body.append(overlay);
                record = { overlay, viewport, wrapper, signature: "" };
                records.set(table, record);
                resize.observe(table);
                resize.observe(wrapper);
            }
            if (record.signature !== head.outerHTML) {
                const copy = document.createElement("table");
                copy.className = table.className;
                copy.append(head.cloneNode(true));
                copy.querySelectorAll("[id]").forEach(element => element.removeAttribute("id"));
                record.viewport.replaceChildren(copy);
                record.signature = head.outerHTML;
            }
            const area = wrapper.getBoundingClientRect();
            const left = Math.max(0, area.left + wrapper.clientLeft);
            const right = Math.min(document.documentElement.clientWidth, area.left + wrapper.clientLeft + wrapper.clientWidth);
            const content = table.closest(".admin-layout-content")?.getBoundingClientRect();
            const contentLeft = Math.max(0, content?.left ?? 0);
            const contentRight = Math.min(document.documentElement.clientWidth, content?.right ?? document.documentElement.clientWidth);
            const overlay = record.overlay;
            overlay.hidden = right <= left;
            overlay.style.left = `${contentLeft}px`;
            overlay.style.width = `${Math.max(0, contentRight - contentLeft)}px`;
            overlay.style.top = `${Math.min(0, bounds.bottom - header.height)}px`;
            record.viewport.style.marginLeft = `${left - contentLeft}px`;
            record.viewport.style.width = `${Math.max(0, right - left)}px`;
            const copy = record.viewport.firstElementChild;
            copy.style.width = `${bounds.width}px`;
            copy.style.transform = `translateX(${bounds.left - left}px)`;
            const cells = head.querySelectorAll("th, td");
            copy.querySelectorAll("th, td").forEach((cell, index) => {
                cell.style.width = `${cells[index].getBoundingClientRect().width}px`;
            });
        });
    }
    document.addEventListener("scroll", schedule, { capture: true, passive: true });
    window.addEventListener("resize", schedule);
    const mutations = new MutationObserver(changes => {
        if (changes.some(change => !change.target.closest?.(".sticky-table-header"))) schedule();
    });
    mutations.observe(document.body, { childList: true, subtree: true, characterData: true });
    schedule();
})();
