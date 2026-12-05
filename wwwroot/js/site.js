const cartKey = "giaypho-demo-cart";
const dialog = document.querySelector("#cart");
const cartItems = document.querySelector("#cart-items");
const cartCount = document.querySelector("#cart-count");
const cartTotal = document.querySelector("#cart-total");
const cartMessage = document.querySelector("#cart-message");
const clearCart = document.querySelector("#clear-cart");
const money = new Intl.NumberFormat("vi-VN", { style: "currency", currency: "VND" });

let cart = JSON.parse(sessionStorage.getItem(cartKey) ?? "{}");

function renderCart() {
    const items = Object.values(cart);
    cartCount.textContent = items.reduce((sum, item) => sum + item.quantity, 0);
    cartTotal.textContent = money.format(items.reduce((sum, item) => sum + item.price * item.quantity, 0));
    clearCart.disabled = items.length === 0;
    cartItems.replaceChildren();

    if (items.length === 0) {
        const empty = document.createElement("p");
        empty.textContent = "Giỏ hàng đang trống.";
        cartItems.append(empty);
        return;
    }

    for (const item of items) {
        const row = document.createElement("div");
        row.className = "cart-row";
        const name = document.createElement("strong");
        name.textContent = item.size ? `${item.name} · Size ${item.size}` : item.name;
        const quantity = document.createElement("input");
        quantity.type = "number";
        quantity.min = "1";
        quantity.max = "99";
        quantity.value = item.quantity;
        quantity.setAttribute("aria-label", `Số lượng ${item.name}`);
        quantity.addEventListener("change", () => {
            item.quantity = Math.min(99, Math.max(1, Math.trunc(quantity.valueAsNumber || 1)));
            saveCart();
            cartItems.querySelector(`[data-quantity="${item.id}"]`)?.focus();
        });
        quantity.dataset.quantity = item.id;
        const remove = document.createElement("button");
        remove.type = "button";
        remove.textContent = "Xóa";
        remove.setAttribute("aria-label", `Xóa ${item.name}`);
        remove.addEventListener("click", () => {
            delete cart[item.id];
            saveCart();
            dialog.querySelector("button").focus();
        });
        row.append(name, quantity, remove);
        cartItems.append(row);
    }
}

function saveCart() {
    sessionStorage.setItem(cartKey, JSON.stringify(cart));
    renderCart();
}

document.querySelectorAll("[data-add]").forEach(button => {
    button.addEventListener("click", () => {
        const { add: productId, name, price, sizeTarget } = button.dataset;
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
        const item = cart[id] ?? { id, productId, name, size, price: Number(price), quantity: 0 };
        item.quantity = Math.min(99, item.quantity + 1);
        cart[id] = item;
        saveCart();
        cartMessage.textContent = `${item.name}${item.size ? ` · Size ${item.size}` : ""} · ${item.quantity} đôi trong giỏ.`;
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

document.querySelector("#open-cart").addEventListener("click", () => dialog.showModal());
clearCart.addEventListener("click", () => {
    cart = {};
    saveCart();
    dialog.querySelector("button").focus();
});
renderCart();
