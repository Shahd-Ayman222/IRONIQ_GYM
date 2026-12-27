// The "agree to the terms" box: the default range rule cannot check a checkbox.
(function () {
    var range = $.validator.methods.range;
    $.validator.methods.range = function (value, element, param) {
        return element.type === 'checkbox' ? element.checked : range.call(this, value, element, param);
    };
})();
// The end of a session cannot be picked before its start.
document.querySelectorAll('[data-end]').forEach(function (start) {
    var end = document.getElementById(start.dataset.end);
    start.addEventListener('change', function () { if (start.value) end.min = start.value; });
});
// Show the chosen photo before saving.
document.querySelectorAll('input[type=file][data-preview]').forEach(function (input) {
    input.addEventListener('change', function () {
        var img = document.getElementById(input.dataset.preview), file = input.files[0];
        img.hidden = !file;
        if (file) img.src = URL.createObjectURL(file);
    });
});
Object.assign(AR, {
    "Photo (optional)": "الصورة (اختياري)", "Password (optional)": "كلمة المرور (اختياري)", "Subscribe": "اشترك", "Subscribe to this plan?": "تشترك في الباقة دي؟", "Payment is at the gym reception.": "الدفع في ريسبشن الجيم.", "My bookings": "حجوزاتي", "Book": "احجز", "Full": "مكتملة", "Choose a title below or type your own": "اختار عنوان من تحت أو اكتب عنوانك", "Choose a trainer to see suggested titles.": "اختار المدرب عشان تظهرلك عناوين مقترحة.", "Home": "الرئيسية", "Plans": "الباقات", "Account": "حسابي", "Ratings": "التقييمات", "In progress": "شغالة دلوقتي", "Choose a plan": "اختار باقة", "Book a session": "احجز حصة",
    "Start date": "تاريخ البداية", "★ Rate your last session": "★ قيّم آخر حصة", "Rating opens after a session you attended ends.": "التقييم بيفتح بعد ما حصة حضرتها تخلص.", "You can rate after the session ends at": "تقدر تقيّم بعد ما الحصة تخلص الساعة", "No comments yet.": "لسه مفيش تعليقات.", "Check in": "تسجيل الحضور", "Confirm attendance": "تأكيد الحضور", "Scan with your phone to record attendance.": "صوّر الكود بموبايلك عشان تسجل حضورك.",
    "Attendance recorded.": "تم تسجيل الحضور.", "This code has expired. Scan it again.": "الكود انتهى، صوّره تاني.", "You have no booking for this session.": "معندكش حجز في الحصة دي.", "My information": "بياناتي", "✎ Edit profile": "✎ تعديل البيانات", "Rate your sessions": "قيّم حصصك", "Rate": "قيّم", "Update": "تعديل",
    "Coach": "المدرب", "Booked trainees": "المتدربين الحاجزين", "What members said": "آراء الأعضاء", "Hall": "الصالة", "Select hall": "اختار الصالة", "This hall is taken at this time.": "الصالة محجوزة في الميعاد ده.", "Could not set the password.": "تعذر حفظ كلمة المرور.", "Use letters and spaces only.": "اكتب حروف ومسافات بس.",
    "Enter a valid name (3 to 50 letters).": "اكتب اسم صحيح (من 3 لـ 50 حرف).",
    "Enter the member details.": "اكتب بيانات العضو.", "Enter the trainer details.": "اكتب بيانات المدرب.",
    "The photo must be 2 MB or less.": "الصورة لازم تكون 2 ميجا أو أقل.", "Choose a JPG, PNG or WEBP image.": "اختار صورة JPG أو PNG أو WEBP."
});
applyLang(localStorage.getItem('ironiq-lang') || 'en');

Object.assign(AR, {
    "Deactivated": "موقوف", "Member activated.": "تم تفعيل العضو.", "Member deactivated.": "تم إيقاف العضو.", "Activate this member?": "تفعيل العضو؟",
    "Deactivate this member? The membership and coming bookings end, with no refund.": "إيقاف العضو؟ الاشتراك والحجوزات الجاية هتنتهي، من غير استرجاع فلوس.",
    "This member is deactivated.": "العضو موقوف.", "This account is locked or deactivated. Contact the gym, or try again later.": "الحساب مقفول أو موقوف. كلّم الجيم أو حاول بعدين."
});
applyLang(localStorage.getItem('ironiq-lang') || 'en');

Object.assign(AR, { "Back": "رجوع", "Trainees": "المتدربين", "Reviews": "التقييمات", "Settings": "الإعدادات", "Sessions": "الحصص", "QR check-in": "حضور بالـ QR", "attended": "حضور", "booked": "حجز", "Archive": "الأرشيف", "Back to members": "رجوع للأعضاء" });
applyLang(localStorage.getItem('ironiq-lang') || 'en');
