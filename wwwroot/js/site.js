const adminFeedbackToast = document.querySelector("#admin-feedback-toast");
if (adminFeedbackToast) bootstrap.Toast.getOrCreateInstance(adminFeedbackToast).show();

document.querySelectorAll("[data-clear-zero-on-focus]").forEach(input => {
    input.addEventListener("focus", () => {
        if (input.value === "0") input.value = "";
    });
});

const catalogForm = document.querySelector("#catalog-form");
const filterDrawer = document.querySelector("#filter-drawer");
if (catalogForm && filterDrawer) {
    const opener = document.querySelector("#open-filters");
    const chips = document.querySelector("#filter-chips");
    const selectedSection = document.querySelector("#selected-filters");
    const preview = document.querySelector("#filter-preview");
    const badge = document.querySelector("#filter-count");
    const apply = document.querySelector("#apply-filters");
    const minPrice = catalogForm.elements.namedItem("minPrice");
    const maxPrice = catalogForm.elements.namedItem("maxPrice");
    const formatPrice = value => `${new Intl.NumberFormat("vi-VN").format(Number(value))} đ`;
    let snapshot;
    let submitting = false;
    let timer;
    let request;
    let revision = 0;
    const filterInputs = () => [...catalogForm.elements].filter(element => element.tagName === "INPUT");

    function chip(text, clear) {
        const badge = document.createElement("span");
        badge.className = "badge rounded-pill bg-light text-dark border d-inline-flex align-items-center gap-2";
        const label = document.createElement("span");
        label.textContent = text;
        const button = document.createElement("button");
        button.type = "button";
        button.className = "btn-close";
        button.setAttribute("aria-label", `Xóa ${text}`);
        button.addEventListener("click", () => {
            clear();
            update();
            // Removing a chip removes its focused button, so return focus to the section.
            document.querySelector("#clear-filters").focus();
        });
        badge.append(label, button);
        chips.append(badge);
    }

    function renderSelections() {
        chips.replaceChildren();
        const search = catalogForm.elements.namedItem("search");
        if (search.value.trim()) chip(`Tìm: ${search.value.trim()}`, () => search.value = "");
        filterDrawer.querySelectorAll('input[type="checkbox"]:checked').forEach(input => {
            const prefix = { brands: "Hãng", types: "Loại", sizes: "Size" }[input.name];
            chip(`${prefix}: ${input.value}`, () => input.checked = false);
        });
        const sort = filterDrawer.querySelector('input[name="sort"]:checked');
        if (sort?.value) chip(filterDrawer.querySelector(`label[for="${sort.id}"]`).textContent.trim(), () => {
            filterDrawer.querySelector('input[name="sort"][value=""]').checked = true;
        });
        const sale = filterDrawer.querySelector('input[name="onSale"][value="true"]');
        if (sale.checked) chip("Đang giảm giá", () => {
            filterDrawer.querySelector('input[name="onSale"][value="false"]').checked = true;
        });
        if (minPrice.value !== "" || maxPrice.value !== "") {
            const text = minPrice.value !== "" && maxPrice.value !== ""
                ? `${formatPrice(minPrice.value)} – ${formatPrice(maxPrice.value)}`
                : minPrice.value !== "" ? `Từ ${formatPrice(minPrice.value)}` : `Đến ${formatPrice(maxPrice.value)}`;
            chip(text, () => { minPrice.value = ""; maxPrice.value = ""; });
        }
        selectedSection.hidden = chips.children.length === 0;
        badge.textContent = chips.children.length;
        badge.hidden = chips.children.length === 0;
        maxPrice.setCustomValidity(minPrice.value !== "" && maxPrice.value !== "" && Number(minPrice.value) > Number(maxPrice.value)
            ? "Giá đến phải lớn hơn hoặc bằng giá từ." : "");
    }

    function update() {
        renderSelections();
        clearTimeout(timer);
        request?.abort();
        const currentRevision = ++revision;
        const valid = minPrice.validity.valid && maxPrice.validity.valid;
        apply.disabled = !valid;
        if (!valid) { preview.textContent = "Vui lòng kiểm tra khoảng giá đã nhập."; return; }
        preview.textContent = "Đang đếm sản phẩm…";
        timer = setTimeout(async () => {
            const url = new URL(catalogForm.action);
            url.hash = "";
            url.search = new URLSearchParams(new FormData(catalogForm)).toString();
            request = new AbortController();
            try {
                const response = await fetch(url, { signal: request.signal });
                if (!response.ok) throw new Error("Preview unavailable");
                const html = new DOMParser().parseFromString(await response.text(), "text/html");
                const total = html.querySelector("#catalog-result-count")?.dataset.total;
                if (total === undefined) throw new Error("Count unavailable");
                if (currentRevision === revision) preview.textContent = `Tìm thấy ${total} sản phẩm`;
            } catch (error) {
                if (error.name !== "AbortError" && currentRevision === revision)
                    preview.textContent = "Nhấn Hiển thị sản phẩm để xem kết quả.";
            }
        }, 250);
    }

    filterDrawer.addEventListener("show.bs.offcanvas", () => {
        snapshot = new FormData(catalogForm);
        submitting = false;
        update();
    });
    filterDrawer.addEventListener("hidden.bs.offcanvas", () => {
        clearTimeout(timer);
        request?.abort();
        revision++;
        if (!submitting && snapshot) {
            filterInputs().forEach(input => {
                if (input.type === "checkbox" || input.type === "radio") input.checked = snapshot.getAll(input.name).includes(input.value);
                else input.value = snapshot.get(input.name) ?? "";
            });
            renderSelections();
        }
        opener.focus();
    });
    document.querySelector("#clear-filters").addEventListener("click", () => {
        filterInputs().forEach(input => {
            if (input.type === "checkbox") input.checked = false;
            else if (input.type === "radio") input.checked = input.value === "" || input.value === "false";
            else input.value = "";
        });
        update();
    });
    filterDrawer.addEventListener("input", update);
    catalogForm.addEventListener("submit", () => submitting = true);
    renderSelections();
}

const adminDeleteDialog = document.querySelector("#admin-delete-dialog");
if (adminDeleteDialog) {
    const modal = bootstrap.Modal.getOrCreateInstance(adminDeleteDialog);
    let pendingForm = null;
    let confirmedForm = null;
    let deleteOpener = null;
    const confirmButton = document.querySelector("#admin-delete-confirm");
    document.querySelectorAll(".admin-delete-form").forEach(form => {
        form.addEventListener("submit", event => {
            if (confirmedForm === form) {
                confirmedForm = null;
                return;
            }
            event.preventDefault();
            pendingForm = form;
            deleteOpener = form.querySelector('button[type="submit"]');
            const item = document.createElement("li");
            item.className = "list-group-item";
            const productName = document.createElement("strong");
            productName.textContent = form.dataset.productName;
            item.append(productName, ` · ID ${form.dataset.productId}`);
            document.querySelector("#admin-delete-products").replaceChildren(item);
            confirmButton.disabled = false;
            modal.show();
        });
    });
    adminDeleteDialog.addEventListener("shown.bs.modal", () => document.querySelector("#admin-delete-cancel").focus());
    adminDeleteDialog.addEventListener("hidden.bs.modal", () => {
        pendingForm = null;
        deleteOpener?.focus();
    });
    confirmButton.addEventListener("click", () => {
        if (!pendingForm) return;
        const form = pendingForm;
        confirmedForm = form;
        confirmButton.disabled = true;
        modal.hide();
        form.requestSubmit();
    });
}

const cartKey = "giaypho-demo-cart";
const cartItems = document.querySelector("#cart-items");
const cartCount = document.querySelector("#cart-count");
const cartTotal = document.querySelector("#cart-total");
const cartPageCount = document.querySelector("#cart-page-count");
const cartSectionHeading = document.querySelector(".cart-section-heading");
const cartCheckout = document.querySelector(".cart-checkout-button");
const cartMessage = document.querySelector("#cart-message");
const clearCart = document.querySelector("#clear-cart");
const addCartToastElement = document.querySelector("#add-cart-toast");
const addCartToastItem = document.querySelector("#add-cart-toast-item");
const money = new Intl.NumberFormat("vi-VN", { style: "currency", currency: "VND" });
const addCartToast = addCartToastElement && window.bootstrap
    ? bootstrap.Toast.getOrCreateInstance(addCartToastElement, { delay: 5000 })
    : null;

let cart = JSON.parse(sessionStorage.getItem(cartKey) ?? "{}");

function renderCart() {
    const items = Object.values(cart);
    const totalQuantity = items.reduce((sum, item) => sum + item.quantity, 0);
    if (cartCount) cartCount.textContent = totalQuantity;
    if (cartPageCount) cartPageCount.textContent = `${totalQuantity} sản phẩm`;
    if (cartSectionHeading) cartSectionHeading.hidden = items.length === 0;
    if (cartTotal) cartTotal.textContent = money.format(items.reduce((sum, item) => sum + item.price * item.quantity, 0));
    if (clearCart) {
        clearCart.hidden = items.length === 0;
        clearCart.disabled = items.length === 0;
    }
    if (cartCheckout) cartCheckout.disabled = items.length === 0;
    if (!cartItems) return;
    cartItems.classList.toggle("is-empty", items.length === 0);
    cartItems.replaceChildren();

    if (items.length === 0) {
        const empty = document.createElement("p");
        empty.className = "alert alert-light border-0 bg-transparent";
        empty.textContent = "Giỏ hàng đang trống.";
        cartItems.append(empty);
        return;
    }

    for (const item of items) {
        const row = document.createElement("div");
        row.className = "list-group-item cart-row";
        const image = document.createElement("img");
        image.className = "cart-item-image";
        image.src = item.image ? `/images/${item.image}` : "/images/hero.jpg";
        image.alt = item.name;
        const details = document.createElement("div");
        details.className = "cart-item-details";
        const name = document.createElement("strong");
        name.textContent = item.size ? `${item.name} · Size ${item.size}` : item.name;
        details.append(name);
        const price = document.createElement("span");
        price.className = "cart-item-price";
        price.textContent = money.format(item.price);
        const quantity = document.createElement("div");
        quantity.className = "input-group input-group-sm quantity-stepper";
        quantity.setAttribute("role", "group");
        quantity.setAttribute("aria-label", `Số lượng ${item.name}`);
        const decrease = document.createElement("button");
        decrease.type = "button";
        if (item.quantity === 1) {
            decrease.className = "btn btn-outline-secondary text-danger";
            decrease.setAttribute("aria-label", `Xóa ${item.name}`);
            decrease.innerHTML = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M8 8v10m4-10v10m4-10v10M5 6h14M10 3h4l1 3H9l1-3Zm-3 3 1 14h8l1-14" /></svg>';
        } else {
            decrease.className = "btn btn-outline-secondary";
            decrease.textContent = "−";
            decrease.setAttribute("aria-label", `Giảm số lượng ${item.name}`);
        }
        const quantityValue = document.createElement("span");
        quantityValue.className = "input-group-text";
        quantityValue.textContent = item.quantity;
        quantityValue.setAttribute("aria-live", "polite");
        const increase = document.createElement("button");
        increase.type = "button";
        increase.className = "btn btn-outline-secondary";
        increase.textContent = "+";
        increase.disabled = item.quantity >= 99;
        increase.setAttribute("aria-label", `Tăng số lượng ${item.name}`);
        decrease.addEventListener("click", () => {
            if (item.quantity === 1) {
                delete cart[item.id];
            } else {
                item.quantity -= 1;
            }
            saveCart();
        });
        increase.addEventListener("click", () => {
            if (item.quantity < 99) {
                item.quantity += 1;
                saveCart();
            }
        });
        quantity.append(decrease, quantityValue, increase);
        row.append(image, details, price, quantity);
        cartItems.append(row);
    }
}

function saveCart() {
    sessionStorage.setItem(cartKey, JSON.stringify(cart));
    renderCart();
}

document.querySelectorAll("[data-add]").forEach(button => {
    button.addEventListener("click", () => {
        const { add: productId, name, price, sizeTarget, image } = button.dataset;
        const size = sizeTarget
            ? document.querySelector(`input[name="${sizeTarget}"]:checked`)?.value
            : undefined;

        if (sizeTarget && !size) {
            const sizeHint = document.querySelector("#size-hint");
            if (sizeHint) {
                sizeHint.textContent = "Bạn chưa chọn size giày.";
                sizeHint.classList.add("is-error");
            }
            document.querySelector(`input[name="${sizeTarget}"]`)?.focus();
            return;
        }

        const id = size ? `${productId}-${size}` : productId;
        const item = cart[id] ?? { id, productId, name, size, price: Number(price), image, quantity: 0 };
        item.quantity = Math.min(99, item.quantity + 1);
        cart[id] = item;
        saveCart();
        cartMessage.textContent = `${item.name}${item.size ? ` · Size ${item.size}` : ""} · ${item.quantity} đôi trong giỏ.`;
        if (addCartToastItem) {
            addCartToastItem.textContent = `${item.name}${item.size ? ` · Size ${item.size}` : ""} đã được thêm vào giỏ.`;
        }
        addCartToast?.show();
    });
});

document.querySelectorAll('input[name="shoe-size"]').forEach(input => {
    input.addEventListener("change", () => {
        const sizeHint = document.querySelector("#size-hint");
        if (sizeHint) {
            sizeHint.textContent = "Vui lòng chọn size trước khi thêm vào giỏ.";
            sizeHint.classList.remove("is-error");
        }
    });
});

clearCart?.addEventListener("click", () => {
    cart = {};
    saveCart();
});

cartCheckout?.addEventListener("click", () => {
    if (cartCheckout.dataset.authenticated !== "true") {
        window.location.assign(cartCheckout.dataset.loginUrl);
        return;
    }
    const checkoutForm = document.querySelector("#checkout-form");
    const cartJson = document.querySelector("#cart-json");
    if (!checkoutForm || !cartJson) return;
    cartJson.value = JSON.stringify(Object.values(cart).map(item => ({
        productId: Number(item.productId),
        size: item.size ? Number(item.size) : null,
        quantity: Number(item.quantity)
    })));
    checkoutForm.requestSubmit();
});

if (window.location.pathname.startsWith("/Checkout/Success")) {
    cart = {};
    sessionStorage.removeItem(cartKey);
}
renderCart();
