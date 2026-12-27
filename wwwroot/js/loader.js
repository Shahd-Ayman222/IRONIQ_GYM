// The 3 second dumbbell loader: first open of the site, search on the landing page, and log out.
(function () {
    var TIME = 3000;
    var bell = '<svg class="gl-bell" viewBox="0 0 120 60" aria-hidden="true">' +
        '<rect class="gl-bar" x="30" y="26" width="60" height="8" rx="4"/>' +
        '<g class="gl-plates"><rect x="4" y="19" width="9" height="22" rx="4"/><rect x="15" y="8" width="11" height="44" rx="5"/><rect x="28" y="14" width="9" height="32" rx="4"/>' +
        '<rect x="83" y="14" width="9" height="32" rx="4"/><rect x="94" y="8" width="11" height="44" rx="5"/><rect x="107" y="19" width="9" height="22" rx="4"/></g></svg>';

    function show(text) {
        hide();
        // Match the chosen theme, even before ironiq.js has applied it.
        var theme = localStorage.getItem('ironiq-theme');
        if (theme) document.documentElement.dataset.theme = theme;
        var box = document.createElement('div');
        box.id = 'gymLoader'; box.setAttribute('role', 'status');
        box.innerHTML = '<div class="gl-stage"><div class="gl-jump"><div class="gl-spin">' + bell + '</div></div><div class="gl-shadow"></div></div><p></p><i></i>';
        // ironiq.js loads later, so the first screen reads the language directly.
        var label = text || 'Loading...';
        box.querySelector('p').textContent = typeof tr === 'function' ? tr(label)
            : localStorage.getItem('ironiq-lang') === 'ar' ? 'جاري التحميل...' : label;
        document.body.appendChild(box);
    }
    function hide() { var box = document.getElementById('gymLoader'); if (box) box.remove(); }

    // Show it for 3 seconds, then do the next step. It stays on screen until the next page arrives.
    window.showLoader = function (text, then) {
        show(text);
        setTimeout(then || hide, TIME);
    };

    if (!sessionStorage.getItem('ironiq-seen')) {
        sessionStorage.setItem('ironiq-seen', '1');
        window.showLoader();
    }

    // Search on the landing page.
    var busy = false;
    document.addEventListener('submit', function (e) {
        var form = e.target.closest('form.find, form[data-loader]:not([data-confirm])');
        if (!form) return;
        e.preventDefault();
        if (busy) return;
        busy = true;
        window.showLoader(form.dataset.loader || 'Searching...', function () { form.submit(); });
    });

    // Coming back with the browser's Back button must not leave the loader on screen.
    window.addEventListener('pageshow', function (e) { if (e.persisted) { busy = false; hide(); } });
})();
