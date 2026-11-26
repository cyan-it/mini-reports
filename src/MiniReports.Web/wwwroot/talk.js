// Talk Mode: the keys 1, 2 and 3 click the matching tab link. Blazor handles the navigation, so no interop is needed.
document.addEventListener('keydown', e => {
    if (e.ctrlKey || e.altKey || e.metaKey || e.target.closest('input, textarea, select, [contenteditable]')) return;
    const tab = document.querySelector(`[data-talk-tab="${e.key}"]`);
    if (tab) {
        e.preventDefault();
        tab.click();
    }
});
