// One section at a time on the member / trainer page. Without this script all of them show.
(function () {
    var tabs = [].slice.call(document.querySelectorAll('.tab'));
    var page = document.querySelector('.profile-page');
    if (!tabs.length) return;
    function show(name) {
        if (!tabs.some(function (t) { return t.dataset.tab === name; })) name = 'home';
        tabs.forEach(function (t) { t.hidden = t.dataset.tab !== name; });
        document.querySelectorAll('.me-nav a').forEach(function (a) {
            a.classList.toggle('active', a.hash === '#' + name);
        });
        // Remembered so a saved form comes back to the same section.
        sessionStorage.setItem('ironiq-tab', name);
        window.scrollTo(0, 0);
    }
    window.addEventListener('hashchange', function () { show(location.hash.slice(1)); });
    show(page.dataset.open || location.hash.slice(1) || sessionStorage.getItem('ironiq-tab'));
})();
