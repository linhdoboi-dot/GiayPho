(() => {
    // Progressive enhancement of Bootstrap form-control + btn-close.
    document.querySelectorAll('input.form-control[type="search"]').forEach(input => {
        if (input.closest('.search-field')) return;
        const wrapper = document.createElement('div');
        wrapper.className = 'search-field';
        input.before(wrapper);
        wrapper.append(input);

        const clear = document.createElement('button');
        clear.type = 'button';
        clear.className = 'btn-close search-clear';
        const label = input.labels?.[0]?.textContent.trim() || input.placeholder || 'tìm kiếm';
        clear.setAttribute('aria-label', 'Xóa nội dung ' + label);
        clear.setAttribute('aria-controls', input.id);
        const update = () => { clear.hidden = input.value.length === 0; };
        input.addEventListener('input', () => update());
        wrapper.addEventListener('focusin', () => update());
        wrapper.addEventListener('focusout', () => update());
        input.form?.addEventListener('reset', () => requestAnimationFrame(update));
        window.addEventListener('pageshow', update);
        clear.addEventListener('click', () => {
            input.value = '';
            input.focus();
            input.dispatchEvent(new Event('input', { bubbles: true }));
            input.dispatchEvent(new CustomEvent('search:clear', { bubbles: true }));
        });
        wrapper.append(clear);
        update();
    });
})();
