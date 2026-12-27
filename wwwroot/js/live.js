// Updates the [data-live] parts of the page every 5 seconds, without a refresh.
(function () {
    if (!document.querySelector('[data-live]')) return;
    var seen = {}, busy = false;

    async function update() {
        if (busy || document.hidden) return;
        busy = true;
        try {
            var response = await fetch(location.pathname + location.search, { cache: 'no-store' });
            if (!response.ok) return;
            var page = new DOMParser().parseFromString(await response.text(), 'text/html');
            var changed = false;
            page.querySelectorAll('[data-live]').forEach(function (fresh) {
                var key = fresh.dataset.live;
                // Hidden inputs (security tokens) differ on every request.
                var html = fresh.innerHTML.replace(/<input[^>]*>/g, '');
                var el = document.querySelector('[data-live="' + key + '"]');
                if (!el || seen[key] === html) return;
                seen[key] = html;
                el.innerHTML = fresh.innerHTML;
                changed = true;
            });
            if (changed) applyLang(localStorage.getItem('ironiq-lang') || 'en');
        } catch (e) {
            // Offline for a moment: try again next time.
        } finally {
            busy = false;
        }
    }

    setInterval(update, 5000);
    document.addEventListener('visibilitychange', update);
})();
