
const root = document.documentElement;
const savedTheme = localStorage.getItem('ironiq-theme') || 'dark';
const savedLang = localStorage.getItem('ironiq-lang') || 'en';
const dict = {
    en: {
        dashboard: 'Dashboard', members: 'Members', trainers: 'Trainers', sessions: 'Sessions', plans: 'Plans', memberships: 'Memberships', bookings: 'Bookings', health: 'Health Records', settings: 'Settings', logout: 'Log out',
        overview: 'OVERVIEW', management: 'MANAGEMENT', welcome: 'Welcome back, Admin.', welcomeSub: 'Your gym performance at a glance. Keep your members moving and your operations running smoothly.',
        totalMembers: 'Total members', activeMemberships: 'Active memberships', trainersCount: 'Trainers', todaySessions: "Today's sessions", membershipGrowth: 'Membership growth', upcomingSessions: 'Upcoming sessions', recentMembers: 'Recent members', viewAll: 'VIEW ALL »',
        search: 'Search members, trainers, sessions...', addMember: 'Add member', addTrainer: 'Add trainer', createSession: 'Create session', addPlan: 'Add plan', assignPlan: 'Assign plan', newBooking: 'New booking', addRecord: 'Add record',
        memberSubtitle: 'Manage member profiles, contact details and gym participation.', trainerSubtitle: 'Manage your coaching team, specialties and availability.', sessionSubtitle: 'Plan classes, assign trainers and keep capacity under control.',
        planSubtitle: 'Create and maintain the plans available at IRONIQ.', membershipSubtitle: 'Assign plans to members and track active or expired subscriptions.', bookingSubtitle: 'Review session reservations, cancellations and attendance.', healthSubtitle: 'Keep member health information organized and up to date.',
        name: 'Full name', email: 'Email address', phone: 'Phone number', dob: 'Date of birth', gender: 'Gender', building: 'Building number', street: 'Street', city: 'City', photo: 'Profile photo', notes: 'Health notes',
        specialty: 'Specialty', category: 'Category', capacity: 'Capacity (1–25)', start: 'Start date & time', end: 'End date & time', description: 'Description', duration: 'Duration (days)', price: 'Price (EGP)', member: 'Member', plan: 'Plan', session: 'Session', date: 'Date', height: 'Height (cm)', weight: 'Weight (kg)', blood: 'Blood type', save: 'Save changes', create: 'Create', cancel: 'Cancel', allStatuses: 'All statuses', active: 'Active', inactive: 'Inactive', pending: 'Pending', expired: 'Expired', actions: 'Actions', status: 'Status', joinDate: 'Join date', trainer: 'Trainer', schedule: 'Schedule', bookingsLabel: 'Bookings', attendance: 'Attendance', startDate: 'Start date', endDate: 'End date',
        loginTitle: 'Sign in', loginSub: 'Access your IRONIQ management workspace.', continue: 'Continue', remember: 'Remember me', forgot: 'Forgot password?', tagline: 'TRAIN SMARTER. PERFORM BETTER.', stronger: 'Stronger starts here.', loginDescription: 'Your performance workspace for members, trainers, sessions and memberships.',
        allCategories: 'All categories', searchTitle: 'Search name, email or phone...', noData: 'No records found.',
        password: 'Password', title: 'Session title', specialty: 'Specialty', building: 'Building number', photo: 'Profile photo', height: 'Height (cm)', weight: 'Weight (kg)', blood: 'Blood type', startDate: 'Start date', endDate: 'End date', sessionTime: 'Session time', memberCol: 'Member', planCol: 'Plan', durationCol: 'Duration', priceCol: 'Price', descriptionCol: 'Description', phoneCol: 'Phone', emailCol: 'Email', trainerCol: 'Trainer', categoryCol: 'Category', capacityCol: 'Capacity', scheduleCol: 'Schedule', bookingCol: 'Bookings', attendanceCol: 'Attendance', joinDateCol: 'Join date', statusCol: 'Status', actionsCol: 'Actions', lastUpdate: 'Last update', genderCol: 'Gender', specialtiesCol: 'Specialties', addressCol: 'Address', loginPassword: 'Password'
    },
    ar: {
        dashboard: 'لوحة التحكم', members: 'الأعضاء', trainers: 'المدربون', sessions: 'الحصص', plans: 'الباقات', memberships: 'الاشتراكات', bookings: 'الحجوزات', health: 'السجلات الصحية', settings: 'الإعدادات', logout: 'تسجيل الخروج',
        overview: 'نظرة عامة', management: 'الإدارة', welcome: 'أهلاً بعودتك، المدير.', welcomeSub: 'تابع أداء الجيم من مكان واحد، ونظّم الأعضاء والحصص والاشتراكات بسهولة.',
        totalMembers: 'إجمالي الأعضاء', activeMemberships: 'الاشتراكات النشطة', trainersCount: 'المدربون', todaySessions: 'حصص اليوم', membershipGrowth: 'نمو الاشتراكات', upcomingSessions: 'الحصص القادمة', recentMembers: 'أحدث الأعضاء', viewAll: 'عرض الكل »',
        search: 'ابحث عن عضو أو مدرب أو حصة...', addMember: 'إضافة عضو', addTrainer: 'إضافة مدرب', createSession: 'إنشاء حصة', addPlan: 'إضافة باقة', assignPlan: 'تعيين باقة', newBooking: 'حجز جديد', addRecord: 'إضافة سجل',
        memberSubtitle: 'إدارة بيانات الأعضاء ومعلومات التواصل والاشتراكات.', trainerSubtitle: 'إدارة فريق التدريب والتخصصات ومواعيد العمل.', sessionSubtitle: 'تنظيم الحصص وتعيين المدربين والتحكم في السعة.',
        planSubtitle: 'إنشاء وإدارة باقات الاشتراك المتاحة في IRONIQ.', membershipSubtitle: 'تعيين الباقات للأعضاء ومتابعة الاشتراكات النشطة والمنتهية.', bookingSubtitle: 'متابعة حجوزات الحصص والإلغاء والحضور.', healthSubtitle: 'تنظيم السجلات الصحية للأعضاء وتحديثها.',
        name: 'الاسم بالكامل', email: 'البريد الإلكتروني', phone: 'رقم الهاتف', dob: 'تاريخ الميلاد', gender: 'النوع', building: 'رقم المبنى', street: 'الشارع', city: 'المدينة', photo: 'الصورة الشخصية', notes: 'ملاحظات صحية',
        specialty: 'التخصص', category: 'التصنيف', capacity: 'السعة (1–25)', start: 'تاريخ ووقت البداية', end: 'تاريخ ووقت النهاية', description: 'الوصف', duration: 'المدة (بالأيام)', price: 'السعر (جنيه)', member: 'العضو', plan: 'الباقة', session: 'الحصة', date: 'التاريخ', height: 'الطول (سم)', weight: 'الوزن (كجم)', blood: 'فصيلة الدم', save: 'حفظ التغييرات', create: 'إنشاء', cancel: 'إلغاء', allStatuses: 'كل الحالات', active: 'نشط', inactive: 'غير نشط', pending: 'قيد الانتظار', expired: 'منتهي', actions: 'الإجراءات', status: 'الحالة', joinDate: 'تاريخ الانضمام', trainer: 'المدرب', schedule: 'الموعد', bookingsLabel: 'الحجوزات', attendance: 'الحضور', startDate: 'تاريخ البداية', endDate: 'تاريخ النهاية',
        loginTitle: 'تسجيل الدخول', loginSub: 'ادخل إلى لوحة إدارة IRONIQ.', continue: 'متابعة', remember: 'تذكرني', forgot: 'نسيت كلمة المرور؟', tagline: 'تمرّن بذكاء. حقّق أداءً أفضل.', stronger: 'القوة تبدأ من هنا.', loginDescription: 'مساحة واحدة لإدارة الأعضاء والمدربين والحصص والاشتراكات.',
        allCategories: 'كل التصنيفات', searchTitle: 'ابحث بالاسم أو البريد أو الهاتف...', noData: 'لا توجد سجلات.',
        password: 'كلمة المرور', title: 'عنوان الحصة', specialty: 'التخصص', building: 'رقم المبنى', photo: 'الصورة الشخصية', height: 'الطول (سم)', weight: 'الوزن (كجم)', blood: 'فصيلة الدم', startDate: 'تاريخ البداية', endDate: 'تاريخ النهاية', sessionTime: 'موعد الحصة', memberCol: 'العضو', planCol: 'الباقة', durationCol: 'المدة', priceCol: 'السعر', descriptionCol: 'الوصف', phoneCol: 'الهاتف', emailCol: 'البريد الإلكتروني', trainerCol: 'المدرب', categoryCol: 'التصنيف', capacityCol: 'السعة', scheduleCol: 'الموعد', bookingCol: 'الحجوزات', attendanceCol: 'الحضور', joinDateCol: 'تاريخ الانضمام', statusCol: 'الحالة', actionsCol: 'الإجراءات', lastUpdate: 'آخر تحديث', genderCol: 'النوع', specialtiesCol: 'التخصصات', addressCol: 'العنوان', loginPassword: 'كلمة المرور'
    }
};
const AR = { "Demo login: admin@ironiq.com / Admin@123": "بيانات التجربة: admin@ironiq.com / Admin@123", "FITNESS & PERFORMANCE": "اللياقة والأداء", "Toggle theme": "تغيير المظهر", "Notifications": "الإشعارات", "You are all caught up": "لا توجد إشعارات جديدة", "Admin User": "مدير النظام", "Administrator": "مسؤول", "FORM / IRONIQ": "نموذج / IRONIQ", "Create booking": "إنشاء حجز", "Reserve a place for a member in an upcoming session.": "احجز مكاناً لعضو في حصة قادمة.", "Select member": "اختر العضو", "Select session": "اختر الحصة", "Strength fundamentals": "أساسيات القوة", "Yoga flexibility": "يوجا ومرونة", "HIIT circuit": "دائرة HIIT", "Create booking →": "إنشاء الحجز ←", "© 2026 IRONIQ · FITNESS & PERFORMANCE ·": "© 2026 IRONIQ · اللياقة والأداء ·", "Confirm action": "تأكيد الإجراء", "Are you sure?": "هل أنت متأكد؟", "Cancel": "إلغاء", "Action completed (demo)": "تم تنفيذ الإجراء (تجريبي)", "Confirm": "تأكيد", "MANAGEMENT / IRONIQ": "الإدارة / IRONIQ", "Active": "نشط", "Inactive": "غير نشط", "Expired": "منتهي", "Pending": "قيد الانتظار", "Sarah Ahmed": "سارة أحمد", "Ahmed Khaled": "أحمد خالد", "Nada Hassan": "ندى حسن", "Omar Mostafa": "عمر مصطفى", "Mohamed Kamal": "محمد كمال", "Yasmin Ali": "ياسمين علي", "Hassan Adel": "حسن عادل", "Today · 06:00 PM": "اليوم · 06:00 م", "Tomorrow · 07:00 PM": "غداً · 07:00 م", "Yesterday · 09:00 AM": "أمس · 09:00 ص", "Sat · 09:00 AM": "السبت · 09:00 ص", "Today · 06:00 PM · Yasmin Ali": "اليوم · 06:00 م · ياسمين علي", "Tomorrow · 07:00 PM · Mohamed Kamal": "غداً · 07:00 م · محمد كمال", "Sat · 09:00 AM · Hassan Adel": "السبت · 09:00 ص · حسن عادل", "Not attended": "لم يحضر", "Attendance updated (demo)": "تم تحديث الحضور (تجريبي)", "Mark attended": "تسجيل الحضور", "Booking cancelled (demo)": "تم إلغاء الحجز (تجريبي)", "Attended": "حضر", "Completed": "مكتملة", "Health record": "السجل الصحي", "Update the member's health information.": "تحديث البيانات الصحية للعضو.", "Select blood type": "اختر فصيلة الدم", "Relevant notes...": "ملاحظات مهمة...", "Save health record →": "حفظ السجل الصحي ←", "View / Edit": "عرض / تعديل", "OVERVIEW / IRONIQ": "نظرة عامة / IRONIQ", "Dashboard": "لوحة التحكم", "A clear view of your gym's performance and daily operations.": "صورة واضحة لأداء الجيم وعملياته اليومية.", "IRONIQ · PERFORMANCE CENTER": "IRONIQ · مركز الأداء", "Explore members »": "استعرض الأعضاء »", "↗ 12.8% this month": "↗ 12.8% هذا الشهر", "↗ 8.5% this month": "↗ 8.5% هذا الشهر", "↗ 2 new trainers": "↗ مدربان جديدان", "↗ 20% this week": "↗ 20% هذا الأسبوع", "LAST 6 MONTHS": "آخر 6 أشهر", "Jan": "يناير", "Feb": "فبراير", "Mar": "مارس", "Apr": "أبريل", "May": "مايو", "Jun": "يونيو", "Strength training": "تدريب القوة", "HIIT workout": "تمرين HIIT", "Joined 2 hours ago": "انضم منذ ساعتين", "Joined yesterday": "انضم أمس", "Joined 2 days ago": "انضم منذ يومين", "Train with purpose": "تمرّن بهدف", "Strength & Conditioning": "القوة واللياقة", "Build strength with a plan.": "ابنِ قوتك بخطة.", "Mobility & Balance": "المرونة والتوازن", "Move better. Feel better.": "تحرك أفضل، واشعر أفضل.", "Performance Space": "مساحة الأداء", "Every detail built for progress.": "كل تفصيلة مصممة لتقدمك.", "BUILT TO BE STRONGER.": "صُممت لتكون أقوى.", "IRONIQ ACCESS": "دخول IRONIQ", "Enter your password": "أدخل كلمة المرور", "Contact your administrator": "تواصل مع المسؤول", "MEMBER DETAILS / IRONIQ": "بيانات العضو / IRONIQ", "Member profile": "ملف العضو", "A complete view of member information and activity.": "عرض كامل لبيانات العضو ونشاطه.", "Active member": "عضو نشط", "Edit profile": "تعديل الملف", "EMAIL": "البريد الإلكتروني", "PHONE": "الهاتف", "JOIN DATE": "تاريخ الانضمام", "12 January 2026": "12 يناير 2026", "DATE OF BIRTH": "تاريخ الميلاد", "14 May 2001": "14 مايو 2001", "GENDER": "النوع", "Female": "أنثى", "Male": "ذكر", "ADDRESS": "العنوان", "Nasr City, Cairo": "مدينة نصر، القاهرة", "Current membership": "الاشتراك الحالي", "PERFORMANCE PLAN": "باقة الأداء", "Active · 90 days": "نشط · 90 يوماً", "Ends on 01 March 2026": "ينتهي في 1 مارس 2026", "HEIGHT": "الطول", "WEIGHT": "الوزن", "BLOOD": "فصيلة الدم", "OPEN HEALTH RECORD →": "فتح السجل الصحي ←", "Recent activity": "آخر النشاط", "Booked": "تم الحجز", "20 Dec · 06:00 PM": "20 ديسمبر · 06:00 م", "22 Dec · 07:00 PM": "22 ديسمبر · 07:00 م", "Add member": "إضافة عضو", "Register a member and capture the required health information.": "سجّل عضواً وأدخل بياناته الصحية المطلوبة.", "e.g. Sarah Ahmed": "مثال: سارة أحمد", "Select gender": "اختر النوع", "Building number": "رقم المبنى", "Street name": "اسم الشارع", "City": "المدينة", "Add relevant health notes...": "أضف ملاحظات صحية...", "Create member →": "إنشاء العضو ←", "View": "عرض", "Edit": "تعديل", "12 Jan 2026": "12 يناير 2026", "08 Jan 2026": "8 يناير 2026", "02 Jan 2026": "2 يناير 2026", "19 Dec 2025": "19 ديسمبر 2025", "20 Dec 2025": "20 ديسمبر 2025", "18 Dec 2025": "18 ديسمبر 2025", "15 Dec 2025": "15 ديسمبر 2025", "01 Dec 2025": "1 ديسمبر 2025", "01 Mar 2026": "1 مارس 2026", "10 Nov 2025": "10 نوفمبر 2025", "10 Dec 2025": "10 ديسمبر 2025", "15 Jun 2026": "15 يونيو 2026", "165 cm": "165 سم", "178 cm": "178 سم", "160 cm": "160 سم", "58 kg": "58 كجم", "82 kg": "82 كجم", "54 kg": "54 كجم", "Assign membership": "تعيين اشتراك", "Connect a member to an active membership plan.": "اربط العضو بباقة نشطة.", "Select plan": "اختر الباقة", "Essential": "الأساسية", "Performance": "الأداء", "Elite": "النخبة", "Assign membership →": "تعيين الاشتراك ←", "Membership cancelled (demo)": "تم إلغاء الاشتراك (تجريبي)", "Closed": "مغلق", "Create plan": "إنشاء باقة", "Define the plan duration, price and benefits.": "حدد مدة الباقة وسعرها ومزاياها.", "e.g. Performance": "مثال: الأداء", "Describe what is included...": "اكتب ما تشمله الباقة...", "Save plan →": "حفظ الباقة ←", "Gym floor access": "دخول صالة الجيم", "30 days": "30 يوماً", "90 days": "90 يوماً", "180 days": "180 يوماً", "EGP 650": "650 جنيه", "EGP 1,650": "1,650 جنيه", "EGP 2,900": "2,900 جنيه", "Gym + group sessions": "الجيم + حصص جماعية", "Full access + coaching": "دخول كامل + تدريب", "Plan deactivated (demo)": "تم إيقاف الباقة (تجريبي)", "Deactivate": "إيقاف", "Plan activated (demo)": "تم تفعيل الباقة (تجريبي)", "Activate": "تفعيل", "Create session": "إنشاء حصة", "Set the class details, trainer, category and capacity.": "حدد تفاصيل الحصة والمدرب والتصنيف والسعة.", "e.g. Strength fundamentals": "مثال: أساسيات القوة", "Select trainer": "اختر المدرب", "Select category": "اختر التصنيف", "Strength": "قوة", "Cardio": "كارديو", "Yoga": "يوجا", "Boxing": "ملاكمة", "What will this session cover?": "ماذا تتضمن الحصة؟", "Create session →": "إنشاء الحصة ←", "14 booked": "14 حجزاً", "8 booked": "8 حجوزات", "22 booked": "22 حجزاً", "PREFERENCES / IRONIQ": "التفضيلات / IRONIQ", "Settings": "الإعدادات", "Manage the appearance and identity of your workspace.": "تحكم في مظهر وهوية مساحة العمل.", "Appearance": "المظهر", "Choose the interface theme. Your preference is saved in this browser.": "اختر مظهر الواجهة، ويتم حفظ اختيارك في المتصفح.", "☼ Toggle dark / light mode": "☼ تبديل الوضع الداكن / الفاتح", "Brand identity": "هوية العلامة", "BRAND": "العلامة", "VISUAL SYSTEM": "النظام البصري", "Deep Ocean / Sky Blue": "المحيط العميق / الأزرق السماوي", "LANGUAGES": "اللغات", "Arabic / English": "العربية / الإنجليزية", "Add trainer": "إضافة مدرب", "Create a trainer profile and assign a specialty.": "أنشئ ملف مدرب وحدد تخصصه.", "e.g. Mohamed Kamal": "مثال: محمد كمال", "Select specialty": "اختر التخصص", "General Fitness": "لياقة عامة", "CrossFit": "كروس فيت", "Create trainer →": "إنشاء المدرب ←", "Yoga · Mobility": "يوجا · مرونة", "Boxing · CrossFit": "ملاكمة · كروس فيت", "On leave": "في إجازة" };
const isAr = () => root.lang === 'ar';
const tr = t => isAr() && AR[t] || t;
const originals = new WeakMap();
// Translate every text node and attribute that has no data-i18n key.
function translateRest() {
    const walker = document.createTreeWalker(document.body, NodeFilter.SHOW_TEXT); let n;
    while ((n = walker.nextNode())) {
        if (n.parentElement.closest('[data-i18n],[data-lang-toggle],script,style,.pager,.toast,.js-empty')) continue;
        if (!originals.has(n)) originals.set(n, n.nodeValue);
        const raw = originals.get(n), key = raw.trim().replace(/\s+/g, ' ');
        n.nodeValue = isAr() && AR[key] ? raw.replace(raw.trim(), AR[key]) : raw;
    }
    document.querySelectorAll('[placeholder]:not([data-i18n-placeholder]),[aria-label],[title]').forEach(el => {
        ['placeholder', 'aria-label', 'title'].forEach(a => { if (!el.hasAttribute(a)) return; const k = 'orig' + a.replace('-', ''); el.dataset[k] ??= el.getAttribute(a); el.setAttribute(a, tr(el.dataset[k])) });
    });
}
function applyLang(lang) {
    localStorage.setItem('ironiq-lang', lang); root.lang = lang; root.dir = lang === 'ar' ? 'rtl' : 'ltr';
    document.querySelectorAll('[data-i18n]').forEach(el => { const k = el.dataset.i18n; if (dict[lang][k]) el.textContent = dict[lang][k] });
    document.querySelectorAll('[data-i18n-placeholder]').forEach(el => { const k = el.dataset.i18nPlaceholder; if (dict[lang][k]) el.placeholder = dict[lang][k] });
    translateRest();
    document.querySelectorAll('[data-lang-toggle]').forEach(el => el.textContent = lang === 'ar' ? 'EN' : 'ع');
    renderPager();
}
function toggleLanguage() { applyLang(isAr() ? 'en' : 'ar') }
function applyTheme(t) {
    root.dataset.theme = t; localStorage.setItem('ironiq-theme', t);
    document.querySelectorAll('.theme-btn').forEach(b => b.textContent = t === 'dark' ? '☼' : '☾')
}
function toggleTheme() { const t = root.dataset.theme === 'light' ? 'dark' : 'light'; applyTheme(t); toast(isAr() ? (t === 'dark' ? 'تم تفعيل الوضع الداكن' : 'تم تفعيل الوضع الفاتح') : (t === 'dark' ? 'Dark mode enabled' : 'Light mode enabled')) }
function toast(m) { document.querySelector('.toast')?.remove(); const e = document.createElement('div'); e.className = 'toast'; e.setAttribute('role', 'status'); e.textContent = tr(m); document.body.append(e); setTimeout(() => e.remove(), 2400) }

/* ---------- search, status filter, pagination ---------- */
const PAGE_SIZE = 5;
// Every list on the site: tables, cards and rows. Each one has its own pages.
const lists = [...document.querySelectorAll('.table-wrap tbody, .ex-grid, .session-cards, .mini-list, [data-paged]')].map(el => ({
    el, page: 1, query: '', status: '', bar: null,
    // Keep the English text of each item so filtering works in both languages.
    items: [...el.children].map(c => ({ el: c, en: c.textContent.toLowerCase(), pills: [...c.querySelectorAll('.pill')].map(p => p.textContent.trim()) }))
})).filter(l => l.items.length);
// A search box or filter only affects the lists in its own section.
const listsNear = control => { const area = control.closest('.tab, main') || document.body; return lists.filter(l => area.contains(l.el)) };
function filterRows(input) { listsNear(input).forEach(l => { l.query = input.value.trim().toLowerCase(); l.page = 1 }); renderPager() }
function filterStatus(select) { listsNear(select).forEach(l => { l.status = select.value; l.page = 1 }); renderPager() }
function setupStatusFilter() {
    const select = document.querySelector('.toolbar select'); if (!select) return;
    const values = [...new Set(lists.flatMap(l => l.items.flatMap(r => r.pills)))].filter(v => !/\d/.test(v));
    if (!values.length) { select.remove(); return }
    [...select.options].slice(1).forEach(o => o.remove());
    values.forEach(v => select.add(new Option(v, v)));
}
function renderPager() {
    lists.forEach(l => {
        const match = l.items.filter(r => (!l.query || r.en.includes(l.query) || r.el.textContent.toLowerCase().includes(l.query)) && (!l.status || r.pills.includes(l.status)));
        const pages = Math.max(1, Math.ceil(match.length / PAGE_SIZE)); l.page = Math.min(l.page, pages);
        const shown = new Set(match.slice((l.page - 1) * PAGE_SIZE, l.page * PAGE_SIZE));
        l.items.forEach(r => r.el.toggleAttribute('data-off', !shown.has(r)));
        const anchor = l.el.closest('.table-wrap') || l.el;
        // A search that finds nothing says so instead of leaving an empty space.
        const nothing = !match.length;
        if (nothing && !l.empty) { l.empty = document.createElement('div'); l.empty.className = 'no-results js-empty'; l.empty.setAttribute('role', 'status'); anchor.before(l.empty) }
        if (l.empty) {
            l.empty.hidden = !nothing;
            l.empty.innerHTML = '<svg width="44" height="44" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" aria-hidden="true"><circle cx="11" cy="11" r="7"/><path d="m20 20-3.5-3.5M8.5 8.5l5 5M13.5 8.5l-5 5"/></svg>' + `<h3>${isAr() ? 'مفيش نتائج' : 'No results found'}</h3><p>${isAr() ? 'جرّب كلمة تانية أو غيّر الفلتر.' : 'Try another word or change the filter.'}</p>`;
        }
        anchor.toggleAttribute('data-off', nothing);
        if (!l.bar) { l.bar = document.createElement('nav'); l.bar.className = 'pager'; anchor.after(l.bar) }
        l.bar.hidden = pages === 1;
        l.bar.setAttribute('aria-label', isAr() ? 'الصفحات' : 'Pagination');
        // « and » are mirrored by the browser on right-to-left pages.
        const btn = (label, step, off, name) => `<button type="button" data-step="${step}" ${off ? 'disabled' : ''} aria-label="${name}" title="${name}">${label}</button>`;
        l.bar.innerHTML = btn('«', -1, l.page === 1, isAr() ? 'السابق' : 'Previous') + btn('»', 1, l.page === pages, isAr() ? 'التالي' : 'Next');
        l.bar.querySelectorAll('[data-step]').forEach(b => b.onclick = () => { l.page += +b.dataset.step; renderPager(); anchor.scrollIntoView({ block: 'nearest' }) });
    });
}

/* ---------- forms, dialogs ---------- */
function submitDemo(e) { e.preventDefault(); toast(isAr() ? 'تم الحفظ بنجاح (عرض تجريبي)' : 'Saved successfully (UI demo)') }
let onConfirm = null;
function openConfirm(message, action) { const m = document.querySelector('#confirmModal'); if (!m) return; onConfirm = action || null; m.querySelector('[data-confirm-text]').textContent = tr(message); m.classList.add('show') }
function closeConfirm() { document.querySelector('#confirmModal')?.classList.remove('show'); onConfirm = null }
document.addEventListener('click', e => { const b = e.target.closest('[data-demo]'); if (b) { e.preventDefault(); toast(b.dataset.demo) } });

/* ---------- demo authentication ---------- */
const DEMO = { email: 'admin@ironiq.com', password: 'Admin@123' };
function login(e) {
    e.preventDefault(); const f = e.target, email = f.querySelector('[type=email]').value.trim().toLowerCase(), pass = f.querySelector('[type=password]').value;
    if (email !== DEMO.email || pass !== DEMO.password) { f.querySelector('.login-error').textContent = isAr() ? 'البريد أو كلمة المرور غير صحيحة' : 'Wrong email or password'; return }
    (f.querySelector('[type=checkbox]').checked ? localStorage : sessionStorage).setItem('ironiq-auth', '1');
    sessionStorage.setItem('ironiq-justin', '1'); location.href = 'dashboard.html';
}
function logout() { sessionStorage.removeItem('ironiq-auth'); localStorage.removeItem('ironiq-auth'); location.replace('login.html') }
function askLogout() {
    openConfirm('', logout);
    document.querySelector('[data-confirm-text]').textContent = isAr() ? 'هل تريد تسجيل الخروج؟' : 'Do you want to log out?';
}
const confirmBtn = document.querySelector('#confirmModal .btn-danger');
if (confirmBtn) confirmBtn.onclick = () => { const a = onConfirm; closeConfirm(); a ? a() : toast('Action completed (demo)') };

setupStatusFilter();
applyTheme(savedTheme);
Object.assign(AR, { "Access denied": "غير مسموح بالدخول", "You do not have permission to open this page.": "ليس لديك صلاحية لفتح هذه الصفحة.", "Back to home": "العودة للرئيسية", "Set password": "تعيين كلمة المرور", "Save password": "حفظ كلمة المرور", "Confirm password": "تأكيد كلمة المرور", "I am a member": "أنا عضو", "I am a trainer": "أنا مدرب", "Phone number": "رقم الهاتف", "Specialty": "التخصص" });
applyLang(savedLang);

function labelCells() { document.querySelectorAll('.table-wrap table').forEach(t => { const h = [...t.querySelectorAll('thead th')].map(x => x.textContent.trim()); t.querySelectorAll('tbody tr').forEach(tr => [...tr.children].forEach((td, i) => td.dataset.label = h[i] || '')) }) }
labelCells();
new MutationObserver(labelCells).observe(document.body, { childList: true, subtree: true, characterData: true });

Object.assign(AR, { "Welcome to your": "أهلاً بك في", "fitness workspace.": "مساحة إدارة الجيم.", "Members and memberships": "الأعضاء والاشتراكات", "Sessions and bookings": "الحصص والحجوزات", "Continue with Google": "المتابعة بحساب Google", "Continue with Facebook": "المتابعة بحساب Facebook", "or": "أو" });
applyLang(localStorage.getItem('ironiq-lang') || 'en');

Object.assign(AR, { "Log in": "دخول", "Sign up": "حساب جديد", "Your progress stays on track": "تقدّمك دايماً متابَع", "Where strength meets discipline.": "القوة تبدأ بالالتزام.", "A gym platform that keeps members, trainers and sessions in one place.": "منصة جيم تجمع الأعضاء والمدربين والحصص في مكان واحد.", "Find classes": "ابحث عن حصة", "Create account": "إنشاء حساب", "Full name": "الاسم بالكامل", "I agree to the terms": "أوافق على الشروط", "Already have an account? Log in": "عندك حساب؟ سجّل الدخول", "New here? Create account": "جديد؟ أنشئ حساب" });
applyLang(localStorage.getItem('ironiq-lang') || 'en');

Object.assign(AR, { "Choose your training": "اختار تمرينك", "Strength training": "تمارين القوة", "Build muscle with a coach.": "ابنِ عضلاتك مع مدرب.", "Group classes": "حصص جماعية", "Train together, stay motivated.": "اتمرنوا سوا وافضلوا متحمسين.", "Yoga": "يوجا", "Improve balance and recovery.": "حسّن توازنك واستشفاءك.", "Boxing": "ملاكمة", "Power, speed and focus.": "قوة وسرعة وتركيز.", "Certified trainers": "مدربين معتمدين", "Flexible plans": "اشتراكات مرنة", "Easy booking": "حجز سهل", "Platform": "المنصة", "Training": "التمارين", "Contact": "تواصل معنا" });
applyLang(localStorage.getItem('ironiq-lang') || 'en');


/* ---------- management pages ---------- */
// <form data-confirm="..."> asks before it is sent.
document.addEventListener('submit', e => {
    const form = e.target.closest('form[data-confirm]');
    if (!form) return;
    e.preventDefault();
    openConfirm(form.dataset.confirm, () => form.dataset.loader
        ? showLoader(form.dataset.loader, () => form.submit())
        : form.submit());
});
Object.assign(dict.en, { editMember: 'Edit member', editTrainer: 'Edit trainer', editPlan: 'Edit plan', editSession: 'Edit session', createPlan: 'Create plan', memberProfile: 'Member profile', assignMembership: 'Assign membership', createBooking: 'Create booking', healthRecord: 'Health record', profile: 'Profile', hireDateCol: 'Hire date', myProfile: 'My profile', myAccount: 'My account' });
Object.assign(dict.ar, { editMember: 'تعديل العضو', editTrainer: 'تعديل المدرب', editPlan: 'تعديل الباقة', editSession: 'تعديل الحصة', createPlan: 'إنشاء باقة', memberProfile: 'ملف العضو', assignMembership: 'تعيين اشتراك', createBooking: 'إنشاء حجز', healthRecord: 'السجل الصحي', profile: 'الملف الشخصي', hireDateCol: 'تاريخ التعيين', myProfile: 'ملفي الشخصي', myAccount: 'حسابي' });
Object.assign(AR, {
    "Delete": "حذف", "Settings": "الإعدادات", "Search...": "ابحث...", "No records found.": "لا توجد سجلات.", "No active membership.": "لا يوجد اشتراك نشط.", "Assign plan »": "تعيين باقة »", "Ends on": "ينتهي في",
    "days": "يوم", "EGP": "جنيه", "Plan name": "اسم الباقة", "Profile": "الملف الشخصي", "Save changes": "حفظ التغييرات", "Cancel": "إلغاء",
    "Your account and permissions.": "حسابك وصلاحياتك.", "ACCOUNT / IRONIQ": "الحساب / IRONIQ", "ROLE": "الدور", "ACCESS": "الصلاحيات", "Full access": "صلاحيات كاملة",
    "Delete this member?": "هل تريد حذف العضو؟", "Delete this trainer?": "هل تريد حذف المدرب؟", "Delete this session?": "هل تريد حذف الحصة؟", "Cancel this membership?": "هل تريد إلغاء الاشتراك؟", "Cancel this booking?": "هل تريد إلغاء الحجز؟",
    "Saved successfully.": "تم الحفظ بنجاح.", "Deleted successfully.": "تم الحذف بنجاح.", "Plan status updated.": "تم تحديث حالة الباقة.", "Membership assigned.": "تم تعيين الاشتراك.", "Membership cancelled.": "تم إلغاء الاشتراك.", "Booking created.": "تم إنشاء الحجز.", "Attendance updated.": "تم تحديث الحضور.", "Booking cancelled.": "تم إلغاء الحجز.", "Health record saved.": "تم حفظ السجل الصحي.",
    "This email is already used.": "البريد الإلكتروني مستخدم بالفعل.", "This phone number is already used.": "رقم الهاتف مستخدم بالفعل.", "Enter a valid Egyptian mobile number (11 digits).": "أدخل رقم موبايل مصري صحيح (11 رقم).", "Enter a valid email address.": "أدخل بريد إلكتروني صحيح.", "Enter a valid date of birth.": "أدخل تاريخ ميلاد صحيح.",
    "Select a member.": "اختر العضو.", "Select an active plan.": "اختر باقة نشطة.", "Start date cannot be in the past.": "تاريخ البداية لا يمكن أن يكون في الماضي.", "This member already has a membership in this period.": "العضو لديه اشتراك في هذه الفترة.", "This membership has already ended.": "الاشتراك منتهي بالفعل.",
    "This member has memberships or bookings and cannot be deleted.": "لا يمكن حذف عضو لديه اشتراكات أو حجوزات.", "This trainer has sessions and cannot be deleted.": "لا يمكن حذف مدرب لديه حصص.", "This session has bookings and cannot be deleted.": "لا يمكن حذف حصة بها حجوزات.",
    "Start time must be in the future.": "وقت البداية يجب أن يكون في المستقبل.", "End time must be after start time.": "وقت النهاية يجب أن يكون بعد البداية.", "Capacity must be between 1 and 25.": "السعة من 1 إلى 25.", "This trainer has another session at this time.": "المدرب لديه حصة أخرى في هذا الوقت.", "A finished session cannot be edited.": "لا يمكن تعديل حصة منتهية.", "Cancel the bookings before changing the session time.": "ألغِ الحجوزات قبل تغيير موعد الحصة.", "Capacity cannot be less than the current bookings.": "السعة لا يمكن أن تقل عن عدد الحجوزات.", "Select a trainer.": "اختر المدرب.", "Select a category.": "اختر التصنيف.",
    "Select an upcoming session.": "اختر حصة قادمة.", "The member has no active membership on the session date.": "العضو ليس لديه اشتراك نشط في موعد الحصة.", "The member has already booked this session.": "العضو حجز هذه الحصة بالفعل.", "The member has another session at this time.": "العضو لديه حصة أخرى في هذا الوقت.", "This session is full.": "الحصة مكتملة.", "Attendance can be marked after the session starts.": "يمكن تسجيل الحضور بعد بدء الحصة.", "A booking cannot be cancelled after the session starts.": "لا يمكن إلغاء الحجز بعد بدء الحصة."
});
Object.assign(AR, {
    "Manage member profiles, contact details and gym participation.": "إدارة بيانات الأعضاء ومعلومات التواصل والاشتراكات.",
    "Manage your coaching team, specialties and availability.": "إدارة فريق التدريب والتخصصات ومواعيد العمل.",
    "Plan classes, assign trainers and keep capacity under control.": "تنظيم الحصص وتعيين المدربين والتحكم في السعة.",
    "Create and maintain the plans available at IRONIQ.": "إنشاء وإدارة باقات الاشتراك المتاحة في IRONIQ.",
    "Assign plans to members and track active or expired subscriptions.": "تعيين الباقات للأعضاء ومتابعة الاشتراكات النشطة والمنتهية.",
    "Review session reservations, cancellations and attendance.": "متابعة حجوزات الحصص والإلغاء والحضور.",
    "Keep member health information organized and up to date.": "تنظيم السجلات الصحية للأعضاء وتحديثها.",
    "Update member health information.": "تحديث البيانات الصحية للعضو."
});
Object.assign(AR, {"My profile": "ملفي الشخصي", "My account": "حسابي", "I am a member": "أنا عضو", "I am a trainer": "أنا مدرب", "Specialty": "التخصص", "Select specialty": "اختر التخصص", "Password": "كلمة المرور", "Confirm password": "تأكيد كلمة المرور", "Email": "البريد الإلكتروني", "Phone number": "رقم الهاتف", "Email address": "البريد الإلكتروني", "Set password": "تعيين كلمة المرور", "Save password": "حفظ كلمة المرور", "Password link": "لينك الباسورد", "Password link: send it to the person. It works for 3 days.": "لينك الباسورد: ابعته لصاحبه. صالح لمدة 3 أيام.", "Your request was sent. You can log in after the gym activates your account.": "طلبك اتبعت. تقدر تدخل بعد ما الجيم يفعّل حسابك.", "Password saved. You can log in now.": "تم حفظ كلمة المرور. تقدر تدخل دلوقتي.", "This account is locked. A new trainer must be activated by the gym; otherwise try again later.": "الحساب مقفول. المدرب الجديد لازم الجيم يفعّله، أو حاول لاحقاً.", "Please complete your details so your coach can train you safely.": "كمّل بياناتك عشان المدرب يدربك بأمان.", "Please complete your personal details.": "من فضلك كمّل بياناتك الشخصية.", "Your details, membership and sessions.": "بياناتك واشتراكك وحصصك.", "Your details and upcoming sessions.": "بياناتك وحصصك القادمة.", "One last step to finish your sign-up.": "خطوة أخيرة لإكمال التسجيل.", "Edit your details and password.": "عدّل بياناتك وكلمة المرور.", "Membership": "الاشتراك", "Available plans": "الباقات المتاحة", "Subscribe at the gym reception.": "الاشتراك من ريسبشن الجيم.", "Upcoming sessions": "الحصص القادمة", "Personal details": "البيانات الشخصية", "Address (optional)": "العنوان (اختياري)", "Full name": "الاسم بالكامل", "Date of birth": "تاريخ الميلاد", "Gender": "النوع", "City": "المدينة", "Street": "الشارع", "Building number": "رقم المبنى", "Profile photo": "الصورة الشخصية", "Health record": "السجل الصحي", "Height (cm)": "الطول (سم)", "Weight (kg)": "الوزن (كجم)", "Blood type": "فصيلة الدم", "Health notes": "ملاحظات صحية", "First name": "الاسم الأول", "Last name": "اسم العائلة", "Change password": "تغيير كلمة المرور", "Current password": "كلمة المرور الحالية", "New password": "كلمة المرور الجديدة", "Password changed.": "تم تغيير كلمة المرور.", "Trainer": "مدرب", "Member": "عضو", "Activate": "تفعيل", "Deactivate": "إيقاف", "SUBSCRIBERS": "المشتركين", "In use": "مستخدمة", "Just the basics. The member fills in the rest from their own profile.": "البيانات الأساسية بس. العضو بيكمّل الباقي من ملفه.", "Just the basics. The trainer fills in the rest from their own profile.": "البيانات الأساسية بس. المدرب بيكمّل الباقي من ملفه.", "The member has not filled it in yet.": "العضو لسه ماكملش البيانات.", "Inactive trainers (new requests included):": "مدربين غير مفعّلين (منهم الطلبات الجديدة):", "Review": "مراجعة", "Trainer activated.": "تم تفعيل المدرب.", "Trainer deactivated.": "تم إيقاف المدرب.", "Move or delete this trainer's upcoming sessions first.": "انقل أو احذف حصص المدرب القادمة الأول.", "This trainer has sessions and cannot be deleted. Deactivate instead.": "المدرب لديه حصص ولا يمكن حذفه. يمكنك إيقافه.", "Select an active trainer.": "اختر مدرب مفعّل.", "This plan has active memberships and cannot be changed.": "الباقة عليها اشتراكات نشطة ولا يمكن تعديلها.", "This plan has active memberships and cannot be deactivated.": "الباقة عليها اشتراكات نشطة ولا يمكن إيقافها.", "Fill in the whole address or leave it empty.": "اكتب العنوان كامل أو سيبه فاضي.", "Enter the full name.": "اكتب الاسم بالكامل."});
applyLang(localStorage.getItem('ironiq-lang') || 'en');

/* ---------- messages after an action: float on top, then fade away ---------- */
(function () {
    const notes = [...document.querySelectorAll('.flash')]; if (!notes.length) return;
    const stack = document.createElement('div'); stack.className = 'flash-stack'; document.body.append(stack);
    notes.forEach(note => {
        const hide = () => { note.classList.add('gone'); setTimeout(() => note.remove(), 400) };
        const close = document.createElement('button');
        close.type = 'button'; close.className = 'flash-close'; close.textContent = '×'; close.setAttribute('aria-label', isAr() ? 'إغلاق' : 'Close'); close.onclick = hide;
        note.append(close); stack.append(note);
        // A password link must stay until it is copied.
        if (!note.hasAttribute('data-stay')) // Longer messages stay a bit longer.
        setTimeout(hide, Math.max(note.classList.contains('error') ? 6000 : 4000, note.textContent.length * 80));
    });
})();

/* ---------- click a photo to see it large ---------- */
(function () {
    const PHOTOS = 'img.avatar, img.ex-face, img.photo-preview';
    let box = null;
    const close = () => { box?.remove(); box = null };
    // Capture phase: a photo inside a link or card opens the photo, not the page.
    const open = src => {
        close();
        box = document.createElement('div'); box.className = 'lightbox'; box.setAttribute('role', 'dialog'); box.setAttribute('aria-modal', 'true');
        box.innerHTML = '<button type="button">×</button><img alt="">';
        box.querySelector('img').src = src;
        box.querySelector('button').setAttribute('aria-label', isAr() ? 'إغلاق' : 'Close');
        box.onclick = ev => { if (ev.target.tagName !== 'IMG') close() };
        document.body.append(box); box.querySelector('button').focus();
    };
    window.showPhoto = open;
    document.addEventListener('click', e => {
        // The profile photo with the camera button opens its own menu (photo.js).
        const img = e.target.closest(PHOTOS); if (!img || img.closest('.photo-picker')) return;
        e.preventDefault(); e.stopPropagation(); open(img.src);
    }, true);
    document.addEventListener('keydown', e => { if (e.key === 'Escape') close() });
})();

Object.assign(AR, { "Log out": "تسجيل الخروج", "Do you want to log out?": "هل تريد تسجيل الخروج؟", "Search by coach or training...": "ابحث باسم المدرب أو التمرين...", "Search trainees...": "ابحث عن متدرب...", "Search trainees": "ابحث عن متدرب", "Search": "بحث" });
applyLang(localStorage.getItem('ironiq-lang') || 'en');

Object.assign(AR, { "Change photo": "تغيير الصورة", "Photo updated.": "تم تحديث الصورة.", "Could not save the photo.": "تعذر حفظ الصورة.", "Enter a valid email in small letters only (no capital letters).": "اكتب إيميل صحيح بحروف صغيرة بس (من غير كابيتال)." });
applyLang(localStorage.getItem('ironiq-lang') || 'en');

Object.assign(AR, { "Join as": "هتنضم كـ", "Member": "عضو", "Trainer": "مدرب", "Book sessions and train": "احجز حصص واتمرن", "Coach members": "درّب الأعضاء", "Logging out...": "جاري تسجيل الخروج...", "Searching...": "جاري البحث...", "Loading...": "جاري التحميل..." });
applyLang(localStorage.getItem('ironiq-lang') || 'en');

/* ---------- show / hide on every password field ---------- */
document.querySelectorAll('input[type=password]').forEach(input => {
    if (input.closest('.pw')) return;
    const box = document.createElement('div'), eye = document.createElement('button');
    box.className = 'pw';
    eye.type = 'button'; eye.textContent = '👁'; eye.setAttribute('aria-label', 'Show password');
    eye.onclick = () => input.type = input.type === 'password' ? 'text' : 'password';
    input.before(box);
    box.append(input, eye);
});
