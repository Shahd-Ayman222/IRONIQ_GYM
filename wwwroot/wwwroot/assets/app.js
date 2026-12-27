
const root=document.documentElement;
const savedTheme=localStorage.getItem('ironiq-theme')||'dark';
const savedLang=localStorage.getItem('ironiq-lang')||'en';
const dict={
 en:{
  dashboard:'Dashboard',members:'Members',trainers:'Trainers',sessions:'Sessions',plans:'Plans',memberships:'Memberships',bookings:'Bookings',health:'Health Records',settings:'Settings',logout:'Log out',
  overview:'OVERVIEW',management:'MANAGEMENT',welcome:'Welcome back, Admin.',welcomeSub:'Your gym performance at a glance. Keep your members moving and your operations running smoothly.',
  totalMembers:'Total members',activeMemberships:'Active memberships',trainersCount:'Trainers',todaySessions:"Today's sessions",membershipGrowth:'Membership growth',upcomingSessions:'Upcoming sessions',recentMembers:'Recent members',viewAll:'VIEW ALL →',
  search:'Search members, trainers, sessions...',addMember:'Add member',addTrainer:'Add trainer',createSession:'Create session',addPlan:'Add plan',assignPlan:'Assign plan',newBooking:'New booking',addRecord:'Add record',
  memberSubtitle:'Manage member profiles, contact details and gym participation.',trainerSubtitle:'Manage your coaching team, specialties and availability.',sessionSubtitle:'Plan classes, assign trainers and keep capacity under control.',
  planSubtitle:'Create and maintain the plans available at IRONIQ.',membershipSubtitle:'Assign plans to members and track active or expired subscriptions.',bookingSubtitle:'Review session reservations, cancellations and attendance.',healthSubtitle:'Keep member health information organized and up to date.',
  name:'Full name',email:'Email address',phone:'Phone number',dob:'Date of birth',gender:'Gender',building:'Building number',street:'Street',city:'City',photo:'Profile photo',notes:'Health notes',
  specialty:'Specialty',category:'Category',capacity:'Capacity (1–25)',start:'Start date & time',end:'End date & time',description:'Description',duration:'Duration (days)',price:'Price (EGP)',member:'Member',plan:'Plan',session:'Session',date:'Date',height:'Height (cm)',weight:'Weight (kg)',blood:'Blood type',save:'Save changes',create:'Create',cancel:'Cancel',allStatuses:'All statuses',active:'Active',inactive:'Inactive',pending:'Pending',expired:'Expired',actions:'Actions',status:'Status',joinDate:'Join date',trainer:'Trainer',schedule:'Schedule',bookingsLabel:'Bookings',attendance:'Attendance',startDate:'Start date',endDate:'End date',
  loginTitle:'Sign in',loginSub:'Access your IRONIQ management workspace.',continue:'Continue',remember:'Remember me',forgot:'Forgot password?',tagline:'TRAIN SMARTER. PERFORM BETTER.',stronger:'Stronger starts here.',loginDescription:'Your performance workspace for members, trainers, sessions and memberships.',
  allCategories:'All categories',searchTitle:'Search name, email or phone...',noData:'No records found.',
  password:'Password',title:'Session title',specialty:'Specialty',building:'Building number',photo:'Profile photo',height:'Height (cm)',weight:'Weight (kg)',blood:'Blood type',startDate:'Start date',endDate:'End date',sessionTime:'Session time',memberCol:'Member',planCol:'Plan',durationCol:'Duration',priceCol:'Price',descriptionCol:'Description',phoneCol:'Phone',emailCol:'Email',trainerCol:'Trainer',categoryCol:'Category',capacityCol:'Capacity',scheduleCol:'Schedule',bookingCol:'Bookings',attendanceCol:'Attendance',joinDateCol:'Join date',statusCol:'Status',actionsCol:'Actions',lastUpdate:'Last update',genderCol:'Gender',specialtiesCol:'Specialties',addressCol:'Address',loginPassword:'Password'
 },
 ar:{
  dashboard:'لوحة التحكم',members:'الأعضاء',trainers:'المدربون',sessions:'الحصص',plans:'الباقات',memberships:'الاشتراكات',bookings:'الحجوزات',health:'السجلات الصحية',settings:'الإعدادات',logout:'تسجيل الخروج',
  overview:'نظرة عامة',management:'الإدارة',welcome:'أهلاً بعودتك، المدير.',welcomeSub:'تابع أداء الجيم من مكان واحد، ونظّم الأعضاء والحصص والاشتراكات بسهولة.',
  totalMembers:'إجمالي الأعضاء',activeMemberships:'الاشتراكات النشطة',trainersCount:'المدربون',todaySessions:'حصص اليوم',membershipGrowth:'نمو الاشتراكات',upcomingSessions:'الحصص القادمة',recentMembers:'أحدث الأعضاء',viewAll:'عرض الكل ←',
  search:'ابحث عن عضو أو مدرب أو حصة...',addMember:'إضافة عضو',addTrainer:'إضافة مدرب',createSession:'إنشاء حصة',addPlan:'إضافة باقة',assignPlan:'تعيين باقة',newBooking:'حجز جديد',addRecord:'إضافة سجل',
  memberSubtitle:'إدارة بيانات الأعضاء ومعلومات التواصل والاشتراكات.',trainerSubtitle:'إدارة فريق التدريب والتخصصات ومواعيد العمل.',sessionSubtitle:'تنظيم الحصص وتعيين المدربين والتحكم في السعة.',
  planSubtitle:'إنشاء وإدارة باقات الاشتراك المتاحة في IRONIQ.',membershipSubtitle:'تعيين الباقات للأعضاء ومتابعة الاشتراكات النشطة والمنتهية.',bookingSubtitle:'متابعة حجوزات الحصص والإلغاء والحضور.',healthSubtitle:'تنظيم السجلات الصحية للأعضاء وتحديثها.',
  name:'الاسم بالكامل',email:'البريد الإلكتروني',phone:'رقم الهاتف',dob:'تاريخ الميلاد',gender:'النوع',building:'رقم المبنى',street:'الشارع',city:'المدينة',photo:'الصورة الشخصية',notes:'ملاحظات صحية',
  specialty:'التخصص',category:'التصنيف',capacity:'السعة (1–25)',start:'تاريخ ووقت البداية',end:'تاريخ ووقت النهاية',description:'الوصف',duration:'المدة (بالأيام)',price:'السعر (جنيه)',member:'العضو',plan:'الباقة',session:'الحصة',date:'التاريخ',height:'الطول (سم)',weight:'الوزن (كجم)',blood:'فصيلة الدم',save:'حفظ التغييرات',create:'إنشاء',cancel:'إلغاء',allStatuses:'كل الحالات',active:'نشط',inactive:'غير نشط',pending:'قيد الانتظار',expired:'منتهي',actions:'الإجراءات',status:'الحالة',joinDate:'تاريخ الانضمام',trainer:'المدرب',schedule:'الموعد',bookingsLabel:'الحجوزات',attendance:'الحضور',startDate:'تاريخ البداية',endDate:'تاريخ النهاية',
  loginTitle:'تسجيل الدخول',loginSub:'ادخل إلى لوحة إدارة IRONIQ.',continue:'متابعة',remember:'تذكرني',forgot:'نسيت كلمة المرور؟',tagline:'تمرّن بذكاء. حقّق أداءً أفضل.',stronger:'القوة تبدأ من هنا.',loginDescription:'مساحة واحدة لإدارة الأعضاء والمدربين والحصص والاشتراكات.',
  allCategories:'كل التصنيفات',searchTitle:'ابحث بالاسم أو البريد أو الهاتف...',noData:'لا توجد سجلات.',
  password:'كلمة المرور',title:'عنوان الحصة',specialty:'التخصص',building:'رقم المبنى',photo:'الصورة الشخصية',height:'الطول (سم)',weight:'الوزن (كجم)',blood:'فصيلة الدم',startDate:'تاريخ البداية',endDate:'تاريخ النهاية',sessionTime:'موعد الحصة',memberCol:'العضو',planCol:'الباقة',durationCol:'المدة',priceCol:'السعر',descriptionCol:'الوصف',phoneCol:'الهاتف',emailCol:'البريد الإلكتروني',trainerCol:'المدرب',categoryCol:'التصنيف',capacityCol:'السعة',scheduleCol:'الموعد',bookingCol:'الحجوزات',attendanceCol:'الحضور',joinDateCol:'تاريخ الانضمام',statusCol:'الحالة',actionsCol:'الإجراءات',lastUpdate:'آخر تحديث',genderCol:'النوع',specialtiesCol:'التخصصات',addressCol:'العنوان',loginPassword:'كلمة المرور'
 }
};
const AR={"Demo login: admin@ironiq.com / Admin@123": "بيانات التجربة: admin@ironiq.com / Admin@123", "FITNESS & PERFORMANCE": "اللياقة والأداء", "Toggle theme": "تغيير المظهر", "Notifications": "الإشعارات", "You are all caught up": "لا توجد إشعارات جديدة", "Admin User": "مدير النظام", "Administrator": "مسؤول", "FORM / IRONIQ": "نموذج / IRONIQ", "Create booking": "إنشاء حجز", "Reserve a place for a member in an upcoming session.": "احجز مكاناً لعضو في حصة قادمة.", "Select member": "اختر العضو", "Select session": "اختر الحصة", "Strength fundamentals": "أساسيات القوة", "Yoga flexibility": "يوجا ومرونة", "HIIT circuit": "دائرة HIIT", "Create booking →": "إنشاء الحجز ←", "© 2026 IRONIQ · FITNESS & PERFORMANCE ·": "© 2026 IRONIQ · اللياقة والأداء ·", "Confirm action": "تأكيد الإجراء", "Are you sure?": "هل أنت متأكد؟", "Cancel": "إلغاء", "Action completed (demo)": "تم تنفيذ الإجراء (تجريبي)", "Confirm": "تأكيد", "MANAGEMENT / IRONIQ": "الإدارة / IRONIQ", "Active": "نشط", "Inactive": "غير نشط", "Expired": "منتهي", "Pending": "قيد الانتظار", "Sarah Ahmed": "سارة أحمد", "Ahmed Khaled": "أحمد خالد", "Nada Hassan": "ندى حسن", "Omar Mostafa": "عمر مصطفى", "Mohamed Kamal": "محمد كمال", "Yasmin Ali": "ياسمين علي", "Hassan Adel": "حسن عادل", "Today · 06:00 PM": "اليوم · 06:00 م", "Tomorrow · 07:00 PM": "غداً · 07:00 م", "Yesterday · 09:00 AM": "أمس · 09:00 ص", "Sat · 09:00 AM": "السبت · 09:00 ص", "Today · 06:00 PM · Yasmin Ali": "اليوم · 06:00 م · ياسمين علي", "Tomorrow · 07:00 PM · Mohamed Kamal": "غداً · 07:00 م · محمد كمال", "Sat · 09:00 AM · Hassan Adel": "السبت · 09:00 ص · حسن عادل", "Not attended": "لم يحضر", "Attendance updated (demo)": "تم تحديث الحضور (تجريبي)", "Mark attended": "تسجيل الحضور", "Booking cancelled (demo)": "تم إلغاء الحجز (تجريبي)", "Attended": "حضر", "Completed": "مكتملة", "Health record": "السجل الصحي", "Update the member's health information.": "تحديث البيانات الصحية للعضو.", "Select blood type": "اختر فصيلة الدم", "Relevant notes...": "ملاحظات مهمة...", "Save health record →": "حفظ السجل الصحي ←", "View / Edit": "عرض / تعديل", "OVERVIEW / IRONIQ": "نظرة عامة / IRONIQ", "Dashboard": "لوحة التحكم", "A clear view of your gym's performance and daily operations.": "صورة واضحة لأداء الجيم وعملياته اليومية.", "IRONIQ · PERFORMANCE CENTER": "IRONIQ · مركز الأداء", "Explore members →": "استعرض الأعضاء ←", "↗ 12.8% this month": "↗ 12.8% هذا الشهر", "↗ 8.5% this month": "↗ 8.5% هذا الشهر", "↗ 2 new trainers": "↗ مدربان جديدان", "↗ 20% this week": "↗ 20% هذا الأسبوع", "LAST 6 MONTHS": "آخر 6 أشهر", "Jan": "يناير", "Feb": "فبراير", "Mar": "مارس", "Apr": "أبريل", "May": "مايو", "Jun": "يونيو", "Strength training": "تدريب القوة", "HIIT workout": "تمرين HIIT", "Joined 2 hours ago": "انضم منذ ساعتين", "Joined yesterday": "انضم أمس", "Joined 2 days ago": "انضم منذ يومين", "Train with purpose": "تمرّن بهدف", "Strength & Conditioning": "القوة واللياقة", "Build strength with a plan.": "ابنِ قوتك بخطة.", "Mobility & Balance": "المرونة والتوازن", "Move better. Feel better.": "تحرك أفضل، واشعر أفضل.", "Performance Space": "مساحة الأداء", "Every detail built for progress.": "كل تفصيلة مصممة لتقدمك.", "BUILT TO BE STRONGER.": "صُممت لتكون أقوى.", "IRONIQ ACCESS": "دخول IRONIQ", "Enter your password": "أدخل كلمة المرور", "Contact your administrator": "تواصل مع المسؤول", "MEMBER DETAILS / IRONIQ": "بيانات العضو / IRONIQ", "Member profile": "ملف العضو", "A complete view of member information and activity.": "عرض كامل لبيانات العضو ونشاطه.", "Active member": "عضو نشط", "Edit profile": "تعديل الملف", "EMAIL": "البريد الإلكتروني", "PHONE": "الهاتف", "JOIN DATE": "تاريخ الانضمام", "12 January 2026": "12 يناير 2026", "DATE OF BIRTH": "تاريخ الميلاد", "14 May 2001": "14 مايو 2001", "GENDER": "النوع", "Female": "أنثى", "Male": "ذكر", "ADDRESS": "العنوان", "Nasr City, Cairo": "مدينة نصر، القاهرة", "Current membership": "الاشتراك الحالي", "PERFORMANCE PLAN": "باقة الأداء", "Active · 90 days": "نشط · 90 يوماً", "Ends on 01 March 2026": "ينتهي في 1 مارس 2026", "HEIGHT": "الطول", "WEIGHT": "الوزن", "BLOOD": "فصيلة الدم", "OPEN HEALTH RECORD →": "فتح السجل الصحي ←", "Recent activity": "آخر النشاط", "Booked": "تم الحجز", "20 Dec · 06:00 PM": "20 ديسمبر · 06:00 م", "22 Dec · 07:00 PM": "22 ديسمبر · 07:00 م", "Add member": "إضافة عضو", "Register a member and capture the required health information.": "سجّل عضواً وأدخل بياناته الصحية المطلوبة.", "e.g. Sarah Ahmed": "مثال: سارة أحمد", "Select gender": "اختر النوع", "Building number": "رقم المبنى", "Street name": "اسم الشارع", "City": "المدينة", "Add relevant health notes...": "أضف ملاحظات صحية...", "Create member →": "إنشاء العضو ←", "View": "عرض", "Edit": "تعديل", "12 Jan 2026": "12 يناير 2026", "08 Jan 2026": "8 يناير 2026", "02 Jan 2026": "2 يناير 2026", "19 Dec 2025": "19 ديسمبر 2025", "20 Dec 2025": "20 ديسمبر 2025", "18 Dec 2025": "18 ديسمبر 2025", "15 Dec 2025": "15 ديسمبر 2025", "01 Dec 2025": "1 ديسمبر 2025", "01 Mar 2026": "1 مارس 2026", "10 Nov 2025": "10 نوفمبر 2025", "10 Dec 2025": "10 ديسمبر 2025", "15 Jun 2026": "15 يونيو 2026", "165 cm": "165 سم", "178 cm": "178 سم", "160 cm": "160 سم", "58 kg": "58 كجم", "82 kg": "82 كجم", "54 kg": "54 كجم", "Assign membership": "تعيين اشتراك", "Connect a member to an active membership plan.": "اربط العضو بباقة نشطة.", "Select plan": "اختر الباقة", "Essential": "الأساسية", "Performance": "الأداء", "Elite": "النخبة", "Assign membership →": "تعيين الاشتراك ←", "Membership cancelled (demo)": "تم إلغاء الاشتراك (تجريبي)", "Closed": "مغلق", "Create plan": "إنشاء باقة", "Define the plan duration, price and benefits.": "حدد مدة الباقة وسعرها ومزاياها.", "e.g. Performance": "مثال: الأداء", "Describe what is included...": "اكتب ما تشمله الباقة...", "Save plan →": "حفظ الباقة ←", "Gym floor access": "دخول صالة الجيم", "30 days": "30 يوماً", "90 days": "90 يوماً", "180 days": "180 يوماً", "EGP 650": "650 جنيه", "EGP 1,650": "1,650 جنيه", "EGP 2,900": "2,900 جنيه", "Gym + group sessions": "الجيم + حصص جماعية", "Full access + coaching": "دخول كامل + تدريب", "Plan deactivated (demo)": "تم إيقاف الباقة (تجريبي)", "Deactivate": "إيقاف", "Plan activated (demo)": "تم تفعيل الباقة (تجريبي)", "Activate": "تفعيل", "Create session": "إنشاء حصة", "Set the class details, trainer, category and capacity.": "حدد تفاصيل الحصة والمدرب والتصنيف والسعة.", "e.g. Strength fundamentals": "مثال: أساسيات القوة", "Select trainer": "اختر المدرب", "Select category": "اختر التصنيف", "Strength": "قوة", "Cardio": "كارديو", "Yoga": "يوجا", "Boxing": "ملاكمة", "What will this session cover?": "ماذا تتضمن الحصة؟", "Create session →": "إنشاء الحصة ←", "14 booked": "14 حجزاً", "8 booked": "8 حجوزات", "22 booked": "22 حجزاً", "PREFERENCES / IRONIQ": "التفضيلات / IRONIQ", "Settings": "الإعدادات", "Manage the appearance and identity of your workspace.": "تحكم في مظهر وهوية مساحة العمل.", "Appearance": "المظهر", "Choose the interface theme. Your preference is saved in this browser.": "اختر مظهر الواجهة، ويتم حفظ اختيارك في المتصفح.", "☼ Toggle dark / light mode": "☼ تبديل الوضع الداكن / الفاتح", "Brand identity": "هوية العلامة", "BRAND": "العلامة", "VISUAL SYSTEM": "النظام البصري", "Deep Ocean / Sky Blue": "المحيط العميق / الأزرق السماوي", "LANGUAGES": "اللغات", "Arabic / English": "العربية / الإنجليزية", "Add trainer": "إضافة مدرب", "Create a trainer profile and assign a specialty.": "أنشئ ملف مدرب وحدد تخصصه.", "e.g. Mohamed Kamal": "مثال: محمد كمال", "Select specialty": "اختر التخصص", "General Fitness": "لياقة عامة", "CrossFit": "كروس فيت", "Create trainer →": "إنشاء المدرب ←", "Yoga · Mobility": "يوجا · مرونة", "Boxing · CrossFit": "ملاكمة · كروس فيت", "On leave": "في إجازة"};
const PAGE_SIZE_KEY='ironiq-page-size';
const isAr=()=>root.lang==='ar';
const tr=t=>isAr()&&AR[t]||t;
const originals=new WeakMap();
// Translate every text node and attribute that has no data-i18n key.
function translateRest(){
  const walker=document.createTreeWalker(document.body,NodeFilter.SHOW_TEXT);let n;
  while((n=walker.nextNode())){
    if(n.parentElement.closest('[data-i18n],[data-lang-toggle],script,style,.pager,.toast'))continue;
    if(!originals.has(n))originals.set(n,n.nodeValue);
    const raw=originals.get(n),key=raw.trim().replace(/\s+/g,' ');
    n.nodeValue=isAr()&&AR[key]?raw.replace(raw.trim(),AR[key]):raw;
  }
  document.querySelectorAll('[placeholder]:not([data-i18n-placeholder]),[aria-label]').forEach(el=>{
    ['placeholder','aria-label'].forEach(a=>{if(!el.hasAttribute(a))return;const k='orig'+a.replace('-','');el.dataset[k]??=el.getAttribute(a);el.setAttribute(a,tr(el.dataset[k]))});
  });
}
function applyLang(lang){
  localStorage.setItem('ironiq-lang',lang);root.lang=lang;root.dir=lang==='ar'?'rtl':'ltr';
  document.querySelectorAll('[data-i18n]').forEach(el=>{const k=el.dataset.i18n;if(dict[lang][k])el.textContent=dict[lang][k]});
  document.querySelectorAll('[data-i18n-placeholder]').forEach(el=>{const k=el.dataset.i18nPlaceholder;if(dict[lang][k])el.placeholder=dict[lang][k]});
  translateRest();
  document.querySelectorAll('[data-lang-toggle]').forEach(el=>el.textContent=lang==='ar'?'EN':'ع');
  renderPager();
}
function toggleLanguage(){applyLang(isAr()?'en':'ar')}
function applyTheme(t){root.dataset.theme=t;localStorage.setItem('ironiq-theme',t);
  document.querySelectorAll('.theme-btn').forEach(b=>b.textContent=t==='dark'?'☼':'☾')}
function toggleTheme(){const t=root.dataset.theme==='light'?'dark':'light';applyTheme(t);toast(isAr()?(t==='dark'?'تم تفعيل الوضع الداكن':'تم تفعيل الوضع الفاتح'):(t==='dark'?'Dark mode enabled':'Light mode enabled'))}
function toast(m){document.querySelector('.toast')?.remove();const e=document.createElement('div');e.className='toast';e.setAttribute('role','status');e.textContent=tr(m);document.body.append(e);setTimeout(()=>e.remove(),2400)}

/* ---------- search, status filter, pagination ---------- */
let page=1,query='',status='';
let pageSize=+localStorage.getItem(PAGE_SIZE_KEY)||3;
const rows=[...document.querySelectorAll('tbody tr')];
// Keep the English text of each row so filtering works in both languages.
const rowData=rows.map(r=>({el:r,en:r.textContent.toLowerCase(),pills:[...r.querySelectorAll('.pill')].map(p=>p.textContent.trim())}));
function filterRows(input){query=input.value.trim().toLowerCase();page=1;renderPager()}
function filterStatus(select){status=select.value;page=1;renderPager()}
function setupStatusFilter(){
  const select=document.querySelector('.toolbar select');if(!select)return;
  const values=[...new Set(rowData.flatMap(r=>r.pills))].filter(v=>!/\d/.test(v));
  if(!values.length){select.remove();return}
  [...select.options].slice(1).forEach(o=>o.remove());
  values.forEach(v=>select.add(new Option(v,v)));
}
function renderPager(){
  if(!rows.length)return;
  const match=rowData.filter(r=>(!query||r.en.includes(query)||r.el.textContent.toLowerCase().includes(query))&&(!status||r.pills.includes(status)));
  const pages=Math.max(1,Math.ceil(match.length/pageSize));page=Math.min(page,pages);
  rows.forEach(r=>r.hidden=true);
  match.slice((page-1)*pageSize,page*pageSize).forEach(r=>r.el.hidden=false);
  const wrap=document.querySelector('.table-wrap');
  let bar=wrap.parentElement.querySelector('.pager');
  if(!bar){bar=document.createElement('nav');bar.className='pager';wrap.after(bar)}
  bar.setAttribute('aria-label',isAr()?'الصفحات':'Pagination');
  const from=match.length?(page-1)*pageSize+1:0,to=Math.min(page*pageSize,match.length);
  const info=isAr()?`عرض ${from} - ${to} من ${match.length}`:`Showing ${from}-${to} of ${match.length}`;
  const btn=(label,target,off,on,name)=>`<button type="button" data-page="${target}" ${off?'disabled':''} class="${on?'on':''}" ${name?`aria-label="${name}"`:''}>${label}</button>`;
  bar.innerHTML=`<span>${info}</span><div><label>${isAr()?'لكل صفحة':'Per page'} <select class="select">${[3,5,10].map(n=>`<option ${n===pageSize?'selected':''}>${n}</option>`).join('')}</select></label>`
    +btn(isAr()?'›':'‹',page-1,page===1,false,isAr()?'السابق':'Previous')
    +Array.from({length:pages},(_,i)=>btn(i+1,i+1,false,i+1===page)).join('')
    +btn(isAr()?'‹':'›',page+1,page===pages,false,isAr()?'التالي':'Next')+'</div>';
  bar.querySelectorAll('[data-page]').forEach(b=>b.onclick=()=>{page=+b.dataset.page;renderPager()});
  bar.querySelector('select').onchange=e=>{pageSize=+e.target.value;localStorage.setItem(PAGE_SIZE_KEY,pageSize);page=1;renderPager()};
}

/* ---------- forms, dialogs ---------- */
function submitDemo(e){e.preventDefault();toast(isAr()?'تم الحفظ بنجاح (عرض تجريبي)':'Saved successfully (UI demo)')}
let onConfirm=null;
function openConfirm(message,action){const m=document.querySelector('#confirmModal');if(!m)return;onConfirm=action||null;m.querySelector('[data-confirm-text]').textContent=tr(message);m.classList.add('show')}
function closeConfirm(){document.querySelector('#confirmModal')?.classList.remove('show');onConfirm=null}
document.addEventListener('click',e=>{const b=e.target.closest('[data-demo]');if(b){e.preventDefault();toast(b.dataset.demo)}});

/* ---------- demo authentication ---------- */
const DEMO={email:'admin@ironiq.com',password:'Admin@123'};
function login(e){
  e.preventDefault();const f=e.target,email=f.querySelector('[type=email]').value.trim().toLowerCase(),pass=f.querySelector('[type=password]').value;
  if(email!==DEMO.email||pass!==DEMO.password){f.querySelector('.login-error').textContent=isAr()?'البريد أو كلمة المرور غير صحيحة':'Wrong email or password';return}
  (f.querySelector('[type=checkbox]').checked?localStorage:sessionStorage).setItem('ironiq-auth','1');
  sessionStorage.setItem('ironiq-justin','1');location.href='dashboard.html';
}
function logout(){sessionStorage.removeItem('ironiq-auth');localStorage.removeItem('ironiq-auth');location.replace('login.html')}
function askLogout(){
  openConfirm('',logout);
  document.querySelector('[data-confirm-text]').textContent=isAr()?'هل تريد تسجيل الخروج؟':'Do you want to log out?';
}
const confirmBtn=document.querySelector('#confirmModal .btn-danger');
if(confirmBtn)confirmBtn.onclick=()=>{const a=onConfirm;closeConfirm();a?a():toast('Action completed (demo)')};

setupStatusFilter();
applyTheme(savedTheme);applyLang(savedLang);

function labelCells(){document.querySelectorAll('.table-wrap table').forEach(t=>{const h=[...t.querySelectorAll('thead th')].map(x=>x.textContent.trim());t.querySelectorAll('tbody tr').forEach(tr=>[...tr.children].forEach((td,i)=>td.dataset.label=h[i]||''))})}
labelCells();
new MutationObserver(labelCells).observe(document.body,{childList:true,subtree:true,characterData:true});

Object.assign(AR,{"Welcome to your":"أهلاً بك في","fitness workspace.":"مساحة إدارة الجيم.","Members and memberships":"الأعضاء والاشتراكات","Sessions and bookings":"الحصص والحجوزات","Continue with Google":"المتابعة بحساب Google","Continue with Facebook":"المتابعة بحساب Facebook","or":"أو"});
applyLang(localStorage.getItem('ironiq-lang')||'en');

Object.assign(AR,{"Log in":"دخول","Sign up":"حساب جديد","Your progress stays on track":"تقدّمك دايماً متابَع","Where strength meets discipline.":"القوة تبدأ بالالتزام.","A gym platform that keeps members, trainers and sessions in one place.":"منصة جيم تجمع الأعضاء والمدربين والحصص في مكان واحد.","Find classes":"ابحث عن حصة","Create account":"إنشاء حساب","Full name":"الاسم بالكامل","I agree to the terms":"أوافق على الشروط","Already have an account? Log in":"عندك حساب؟ سجّل الدخول","New here? Create account":"جديد؟ أنشئ حساب"});
applyLang(localStorage.getItem('ironiq-lang')||'en');

Object.assign(AR,{"Choose your training":"اختار تمرينك","Strength training":"تمارين القوة","Build muscle with a coach.":"ابنِ عضلاتك مع مدرب.","Group classes":"حصص جماعية","Train together, stay motivated.":"اتمرنوا سوا وافضلوا متحمسين.","Yoga":"يوجا","Improve balance and recovery.":"حسّن توازنك واستشفاءك.","Boxing":"ملاكمة","Power, speed and focus.":"قوة وسرعة وتركيز.","Certified trainers":"مدربين معتمدين","Flexible plans":"اشتراكات مرنة","Easy booking":"حجز سهل","Platform":"المنصة","Training":"التمارين","Contact":"تواصل معنا"});
applyLang(localStorage.getItem('ironiq-lang')||'en');
