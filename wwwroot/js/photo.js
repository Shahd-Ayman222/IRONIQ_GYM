// Changing the profile photo the way chat apps do it: menu, camera, then move and zoom inside a circle.
Object.assign(AR, {
    "Profile photo": "الصورة الشخصية", "View photo": "عرض الصورة", "Take photo": "التقاط صورة", "Upload photo": "رفع صورة", "Change profile photo": "غيّر صورة البروفايل",
    "Remove photo": "مسح الصورة", "Remove this photo?": "تمسح الصورة؟", "Photo removed.": "تم مسح الصورة.", "Cancel": "إلغاء", "Save": "حفظ",
    "Move and zoom": "حرّك وكبّر الصورة", "Zoom": "تكبير", "Capture": "التقط", "Switch camera": "بدّل الكاميرا",
    "The camera could not be opened here.": "مقدرناش نفتح الكاميرا هنا.", "Use the device camera": "استخدم كاميرا الجهاز",
    "This image could not be read.": "الصورة دي مش بتتقري."
});

(function () {
    var picker = document.querySelector('.photo-picker');
    if (!picker) return;
    var form = picker.querySelector('[data-upload]'),
        gallery = picker.querySelector('[data-gallery]'),
        camera = picker.querySelector('[data-camera]'),
        removeForm = picker.querySelector('[data-remove]');
    var sheet = null, cleanup = null;

    function el(tag, cls, text) {
        var e = document.createElement(tag);
        if (cls) e.className = cls;
        if (text) e.textContent = tr(text);
        return e;
    }
    function button(text, cls, action) {
        var b = el('button', cls, text);
        b.type = 'button'; b.onclick = action;
        return b;
    }
    function close() {
        if (cleanup) { cleanup(); cleanup = null; }
        if (sheet) { sheet.remove(); sheet = null; }
    }
    function open(title, cls) {
        close();
        sheet = el('div', 'ph-back');
        var panel = el('div', 'ph-panel ' + cls);
        panel.setAttribute('role', 'dialog'); panel.setAttribute('aria-modal', 'true'); panel.setAttribute('aria-label', tr(title));
        panel.appendChild(el('h3', '', title));
        sheet.appendChild(panel);
        sheet.addEventListener('pointerdown', function (e) { if (e.target === sheet) close(); });
        document.body.appendChild(sheet);
        return panel;
    }
    document.addEventListener('keydown', function (e) { if (e.key === 'Escape') close(); });

    var icons = {
        view: '<path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7-10-7-10-7z"/><circle cx="12" cy="12" r="3"/>',
        camera: '<path d="M4 8h3l2-3h6l2 3h3a1 1 0 0 1 1 1v9a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1V9a1 1 0 0 1 1-1z"/><circle cx="12" cy="13" r="3.5"/>',
        upload: '<path d="M3 6a1 1 0 0 1 1-1h5l2 3h9a1 1 0 0 1 1 1v9a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1z"/>',
        remove: '<path d="M4 7h16M9 7V4h6v3M6 7l1 13h10l1-13M10 11v5M14 11v5"/>'
    };
    function item(text, icon, action, cls) {
        var b = button(text, 'ph-item' + (cls ? ' ' + cls : ''), action);
        b.insertAdjacentHTML('afterbegin', '<svg viewBox="0 0 24 24" aria-hidden="true">' + icons[icon] + '</svg>');
        return b;
    }

    // A small menu that drops down from the photo.
    function menu() {
        var panel = open('Profile photo', 'ph-menu'), img = picker.querySelector('img.avatar');
        sheet.classList.add('ph-drop');
        if (img) panel.appendChild(item('View photo', 'view', function () { close(); showPhoto(img.src); }));
        panel.appendChild(item('Take photo', 'camera', takePhoto));
        panel.appendChild(item('Upload photo', 'upload', function () { close(); gallery.click(); }));
        if (img) {
            panel.appendChild(document.createElement('hr'));
            panel.appendChild(item('Remove photo', 'remove', function () {
                close();
                openConfirm('Remove this photo?', function () { removeForm.submit(); });
            }, 'danger'));
        }
        var r = picker.getBoundingClientRect(), w = panel.offsetWidth, h = panel.offsetHeight,
            left = document.documentElement.dir === 'rtl' ? r.right - w : r.left,
            top = r.bottom + 8;
        if (top + h > innerHeight - 8) top = Math.max(8, r.top - h - 8);
        panel.style.left = Math.max(8, Math.min(left, innerWidth - w - 8)) + 'px';
        panel.style.top = top + 'px';
        panel.querySelector('button').focus({ preventScroll: true });
    }
    // The menu belongs to the photo, so it closes when the page moves under it.
    function closeMenu() { if (sheet && sheet.classList.contains('ph-drop')) close(); }
    addEventListener('resize', closeMenu);
    addEventListener('scroll', closeMenu, { passive: true });

    function takePhoto() {
        // Phones and browsers without live camera access open their own camera app.
        if (!(navigator.mediaDevices && navigator.mediaDevices.getUserMedia)) { close(); camera.click(); return; }

        var panel = open('Take photo', 'ph-tool'), video = el('video', 'ph-video'), row = el('div', 'ph-row');
        var stream = null, facing = 'user', closed = false;
        video.autoplay = true; video.playsInline = true; video.muted = true;
        var shot = button('Capture', 'btn btn-primary', function () {
            if (!video.videoWidth) return;
            var c = document.createElement('canvas');
            c.width = video.videoWidth; c.height = video.videoHeight;
            c.getContext('2d').drawImage(video, 0, 0);
            c.toBlob(crop, 'image/jpeg', .95);
        });
        shot.disabled = true;
        row.append(button('Cancel', 'btn btn-secondary', close), shot,
            button('Switch camera', 'btn btn-secondary', function () { facing = facing === 'user' ? 'environment' : 'user'; start(); }));
        panel.append(video, row);

        function stop() { if (stream) stream.getTracks().forEach(function (t) { t.stop(); }); stream = null; }
        function start() {
            stop(); shot.disabled = true;
            navigator.mediaDevices.getUserMedia({ video: { facingMode: facing }, audio: false }).then(function (s) {
                if (closed) { s.getTracks().forEach(function (t) { t.stop(); }); return; }
                stop(); stream = s; video.srcObject = s;
                video.classList.toggle('mirror', facing === 'user');
                shot.disabled = false;
            }).catch(function () {
                if (closed) return;
                var p = open('Take photo', 'ph-tool');
                p.append(el('p', '', 'The camera could not be opened here.'),
                    button('Use the device camera', 'btn btn-primary', function () { close(); camera.click(); }),
                    button('Cancel', 'btn btn-secondary', close));
            });
        }
        cleanup = function () { closed = true; stop(); };
        start();
    }

    function crop(file) {
        var img = new Image(), url = URL.createObjectURL(file);
        img.onerror = function () { URL.revokeObjectURL(url); close(); toast('This image could not be read.'); };
        img.onload = function () { URL.revokeObjectURL(url); editor(img); };
        img.src = url;
    }

    function editor(img) {
        var panel = open('Move and zoom', 'ph-tool'), size = 640;
        var canvas = el('canvas', 'ph-crop'), zoom = el('input', 'ph-zoom'), row = el('div', 'ph-row');
        canvas.width = canvas.height = size;
        zoom.type = 'range'; zoom.min = 1; zoom.max = 4; zoom.step = .01; zoom.value = 1;
        zoom.setAttribute('aria-label', tr('Zoom'));
        var ctx = canvas.getContext('2d');
        var base = size / Math.min(img.naturalWidth, img.naturalHeight), k = 1, x = 0, y = 0;

        function draw() {
            var w = img.naturalWidth * base * k, h = img.naturalHeight * base * k;
            // The picture always covers the whole circle.
            var mx = (w - size) / 2, my = (h - size) / 2;
            x = Math.max(-mx, Math.min(mx, x)); y = Math.max(-my, Math.min(my, y));
            ctx.fillStyle = '#fff'; ctx.fillRect(0, 0, size, size);
            ctx.drawImage(img, (size - w) / 2 + x, (size - h) / 2 + y, w, h);
        }
        function setZoom(value) {
            var next = Math.max(1, Math.min(4, value));
            x *= next / k; y *= next / k; k = next; zoom.value = k; draw();
        }
        zoom.oninput = function () { setZoom(+zoom.value); };

        // Drag with one finger or the mouse; pinch with two fingers.
        var points = new Map();
        canvas.onpointerdown = function (e) { canvas.setPointerCapture(e.pointerId); points.set(e.pointerId, e); };
        canvas.onpointermove = function (e) {
            var last = points.get(e.pointerId);
            if (!last) return;
            var scale = size / canvas.getBoundingClientRect().width;
            if (points.size === 1) {
                x += (e.clientX - last.clientX) * scale; y += (e.clientY - last.clientY) * scale; draw();
            } else {
                var other = Array.from(points.values()).find(function (p) { return p.pointerId !== e.pointerId; });
                var before = Math.hypot(last.clientX - other.clientX, last.clientY - other.clientY),
                    now = Math.hypot(e.clientX - other.clientX, e.clientY - other.clientY);
                if (before) setZoom(k * now / before);
            }
            points.set(e.pointerId, e);
        };
        canvas.onpointerup = canvas.onpointercancel = function (e) { points.delete(e.pointerId); };
        canvas.onwheel = function (e) { e.preventDefault(); setZoom(k - e.deltaY * .002); };

        var save = button('Save', 'btn btn-primary', function () {
            save.disabled = true;
            canvas.toBlob(function (blob) {
                var box = new DataTransfer();
                box.items.add(new File([blob], 'photo.jpg', { type: 'image/jpeg' }));
                gallery.files = box.files;
                close(); picker.classList.add('busy'); form.submit();
            }, 'image/jpeg', .9);
        });
        row.append(button('Cancel', 'btn btn-secondary', close), save);
        var stage = el('div', 'ph-stage'); stage.appendChild(canvas);
        panel.append(stage, zoom, row);
        draw();
    }

    [gallery, camera].forEach(function (input) {
        input.addEventListener('change', function () {
            var file = input.files[0];
            input.value = '';
            if (file) crop(file);
        });
    });
    picker.querySelector('.photo-btn').addEventListener('click', menu);
    var avatar = picker.querySelector('.avatar');
    avatar.style.cursor = 'pointer';
    avatar.addEventListener('click', menu);
})();

applyLang(localStorage.getItem('ironiq-lang') || 'en');
