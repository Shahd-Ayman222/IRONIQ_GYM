// Sample offers (fictional). Edit names, prices, scores or photo links here.
var ITEMS={
 "strength": {
  "name": [
   "Strength training",
   "تمارين القوة"
  ],
  "title": [
   "Muscle building with barbells, dumbbells and machines",
   "بناء العضلات بالبار والدمبل والأجهزة"
  ],
  "desc": [
   "Barbell, dumbbell and machine work to build muscle.",
   "تمرين بالبار والدمبل والأجهزة لبناء العضلات."
  ],
  "coach": [
   "Omar Hassan",
   "عمر حسن"
  ],
  "price": 600,
  "trust": 94,
  "views": 1820,
  "photo": "https://images.unsplash.com/photo-1549060279-7e168fcee0c2?w=1200&q=75&auto=format&fit=crop"
 },
 "cardio": {
  "name": [
   "Cardio",
   "الكارديو"
  ],
  "title": [
   "Interval cardio training to raise your stamina",
   "كارديو متقطع لزيادة التحمل"
  ],
  "desc": [
   "Interval training to raise your stamina.",
   "تمارين متقطعة لزيادة التحمل."
  ],
  "coach": [
   "Karim Adel",
   "كريم عادل"
  ],
  "price": 450,
  "trust": 88,
  "views": 1240,
  "photo": "https://images.unsplash.com/photo-1637714409323-d5e6e9731252?w=1200&q=75&auto=format&fit=crop"
 },
 "yoga": {
  "name": [
   "Yoga",
   "اليوجا"
  ],
  "title": [
   "Yoga for flexibility, balance and recovery",
   "يوجا للمرونة والتوازن والاستشفاء"
  ],
  "desc": [
   "Flexibility, balance and recovery sessions.",
   "حصص مرونة وتوازن واستشفاء."
  ],
  "coach": [
   "Youssef Nabil",
   "يوسف نبيل"
  ],
  "price": 400,
  "trust": 91,
  "views": 1365,
  "photo": "https://images.unsplash.com/photo-1764111585854-e447928a6eeb?w=1200&q=75&auto=format&fit=crop"
 },
 "boxing": {
  "name": [
   "Boxing",
   "الملاكمة"
  ],
  "title": [
   "Boxing on the bag and pads with a coach",
   "ملاكمة على الكيس والبادز مع مدرب"
  ],
  "desc": [
   "Power, speed and focus on the bag and pads.",
   "قوة وسرعة وتركيز على الكيس والبادز."
  ],
  "coach": [
   "Mostafa Samir",
   "مصطفى سمير"
  ],
  "price": 550,
  "trust": 90,
  "views": 1510,
  "photo": "https://images.unsplash.com/photo-1671856129092-ef4f4c412186?w=1200&q=75&auto=format&fit=crop"
 },
 "cycling": {
  "name": [
   "Cycling",
   "العجل"
  ],
  "title": [
   "Coach-led indoor cycling classes",
   "حصص عجل داخل الصالة مع مدرب"
  ],
  "desc": [
   "Coach-led indoor cycling classes.",
   "حصص عجل داخل الصالة مع مدرب."
  ],
  "coach": [
   "Ahmed Tarek",
   "أحمد طارق"
  ],
  "price": 400,
  "trust": 86,
  "views": 980,
  "photo": "https://images.unsplash.com/photo-1637714890222-435eefed5f2d?w=1200&q=75&auto=format&fit=crop"
 },
 "swimming": {
  "name": [
   "Swimming",
   "السباحة"
  ],
  "title": [
   "Full-body swimming training in the pool",
   "سباحة لتمرين الجسم كله"
  ],
  "desc": [
   "Full-body training in the pool.",
   "تمرين للجسم كله في المياه."
  ],
  "coach": [
   "Hany Fathy",
   "هاني فتحي"
  ],
  "price": 700,
  "trust": 93,
  "views": 1430,
  "photo": "https://images.unsplash.com/photo-1519315901367-f34ff9154487?w=1200&q=75&auto=format&fit=crop"
 },
 "nutrition": {
  "name": [
   "Nutrition",
   "التغذية"
  ],
  "title": [
   "A meal guidance plan that fits your goal",
   "خطة أكل تناسب هدفك"
  ],
  "desc": [
   "Meal guidance that fits your goal.",
   "إرشادات أكل تناسب هدفك."
  ],
  "coach": [
   "Mahmoud Ali",
   "محمود علي"
  ],
  "price": 350,
  "trust": 89,
  "views": 1105,
  "photo": "https://images.unsplash.com/photo-1505253716362-afaea1d3d1af?w=1200&q=75&auto=format&fit=crop"
 },
 "sessions": {
  "name": [
   "Private sessions",
   "حصص خاصة"
  ],
  "title": [
   "Private sessions at a time that suits you",
   "حصص خاصة في المعاد المناسب ليك"
  ],
  "desc": [
   "Book a time that suits your day.",
   "احجز المعاد المناسب ليومك."
  ],
  "coach": [
   "Khaled Emad",
   "خالد عماد"
  ],
  "price": 800,
  "trust": 92,
  "views": 870,
  "photo": "https://images.unsplash.com/photo-1431499012454-31a9601150c9?w=1200&q=75&auto=format&fit=crop"
 },
 "group": {
  "name": [
   "Group classes",
   "حصص جماعية"
  ],
  "title": [
   "Group classes that keep you motivated",
   "حصص جماعية تخليك متحمس"
  ],
  "desc": [
   "Train together and stay motivated.",
   "اتمرنوا سوا وخليكم متحمسين."
  ],
  "coach": [
   "Sherif Gamal",
   "شريف جمال"
  ],
  "price": 500,
  "trust": 87,
  "views": 1690,
  "photo": "https://images.unsplash.com/photo-1731325632687-51e90609e700?w=1200&q=75&auto=format&fit=crop"
 },
 "personal": {
  "name": [
   "Personal training",
   "تدريب شخصي"
  ],
  "title": [
   "One-on-one training with a personal coach",
   "تدريب فردي مع مدرب شخصي"
  ],
  "desc": [
   "One-on-one sessions with a coach.",
   "حصص فردية مع مدرب."
  ],
  "coach": [
   "Tamer Fouad",
   "تامر فؤاد"
  ],
  "price": 900,
  "trust": 95,
  "views": 2040,
  "photo": "https://images.unsplash.com/photo-1758875570185-eaed16371474?w=1200&q=75&auto=format&fit=crop"
 },
 "online": {
  "name": [
   "Online coaching",
   "تدريب أونلاين"
  ],
  "title": [
   "Online coaching you can follow from anywhere",
   "تدريب أونلاين تتابعه من أي مكان"
  ],
  "desc": [
   "Follow your coach from anywhere.",
   "تابع مع الكابتن من أي مكان."
  ],
  "coach": [
   "Nader Sami",
   "نادر سامي"
  ],
  "price": 300,
  "trust": 85,
  "views": 1320,
  "photo": "https://images.unsplash.com/photo-1640622332810-039ad9c96409?w=1200&q=75&auto=format&fit=crop"
 },
 "beginner": {
  "name": [
   "Beginner plan",
   "خطة المبتدئين"
  ],
  "title": [
   "A simple first-month plan for beginners",
   "خطة سهلة لأول شهر للمبتدئين"
  ],
  "desc": [
   "A simple start for your first month.",
   "بداية سهلة لأول شهر ليك."
  ],
  "coach": [
   "Wael Magdy",
   "وائل مجدي"
  ],
  "price": 250,
  "trust": 90,
  "views": 1575,
  "photo": "https://images.unsplash.com/photo-1701826510650-c505cf56e2bf?w=1200&q=75&auto=format&fit=crop"
 }
};
function isArabic(){return document.documentElement.lang==='ar'}
function goHome(){if(history.length>1){history.back();return false}return true}

// Search: extra words people may type for each training
var WORDS={
 strength:'gym weights muscles bodybuilding fitness حديد جيم عضلات اثقال كمال اجسام',
 cardio:'running treadmill hiit stamina fat burn جري مشايه تخسيس حرق دهون لياقه',
 yoga:'stretching flexibility relax meditation استرخاء اطالات تامل',
 boxing:'box fight kickboxing بوكس قتال دفاع عن النفس',
 cycling:'bike spinning spin دراجه عجله سبينينج',
 swimming:'swim pool عوم حمام سباحه',
 nutrition:'diet food meals دايت اكل رجيم تغذيه غذائي',
 sessions:'private booking خاصه حجز برايفت',
 group:'class classes team جماعي مجموعه كلاس',
 personal:'pt coach trainer private برسونال شخصي كابتن خاص',
 online:'remote home اونلاين من البيت',
 beginner:'start starter new مبتدئ جديد بدايه'
};
// Same spelling for both sides: alef, taa marbuta, yaa, diacritics and "ال"
function norm(t){
  return String(t).toLowerCase().replace(/[\u064B-\u0652\u0640]/g,'').replace(/[أإآ]/g,'ا').replace(/ة/g,'ه').replace(/ى/g,'ي')
    .replace(/(^|\s)ال/g,'$1').replace(/\s+/g,' ').trim();
}
function matches(key,query){
  var d=ITEMS[key], text=norm([key].concat(d.name,d.title,d.desc,d.coach,WORDS[key]).join(' '));
  var skip=['training','train','class','تمرين','تمارين','عايز','عاوز','عايزه','عاوزه','اتمرن'];
  var words=norm(query).split(' ').filter(function(w){return w&&skip.indexOf(w)<0});
  // match from the start of a word, so "box" finds boxing but "art" does not find "start"
  return words.every(function(w){return (' '+text).indexOf(' '+w)>-1});
}

// Search button: a very short icon loader, then either run the search or explain what is wrong
function isValidSearch(q){
  return norm(q).length>1&&Object.keys(ITEMS).some(function(k){return matches(k,q)});
}
function overlay(id){
  var box=document.getElementById(id);
  if(!box){box=document.createElement('div');box.id=id;document.body.appendChild(box)}
  return box;
}
var searchTimer;
function runSearch(q,onFound){
  var box=overlay('one');
  clearTimeout(searchTimer);
  box.innerHTML='<img class="lift" src="/assets/logo.svg" alt="">';
  box.classList.add('show');
  searchTimer=setTimeout(function(){
    box.classList.remove('show');
    if(isValidSearch(q))onFound(); else notFound(q.trim());
  },200);
}
function notFound(q){
  var ar=isArabic(), n=overlay('nf');
  n.setAttribute('role','alertdialog'); n.setAttribute('aria-modal','true');
  n.innerHTML='<div><b>🔍</b><h3></h3><p></p><button type="button" class="btn btn-primary"></button></div>';
  n.querySelector('h3').textContent=!q?(ar?'اكتب التمرين اللي بتدور عليه':'Type what you want to train'):(ar?'مفيش نتائج لـ "'+q+'"':'No results for "'+q+'"');
  n.querySelector('p').textContent=ar?'جرّب: قوة، كارديو، يوجا، ملاكمة، سباحة':'Try: strength, cardio, yoga, boxing or swimming';
  var ok=n.querySelector('button'); ok.textContent=ar?'تمام':'Got it';
  ok.onclick=closeNotFound;
  n.onclick=function(e){if(e.target===n)closeNotFound()};
  n.classList.add('show'); setTimeout(function(){ok.focus()},350);
}
function closeNotFound(){
  var n=document.getElementById('nf'); if(n)n.classList.remove('show');
  var input=document.querySelector('input[type=search]'); if(input)input.focus();
}
addEventListener('keydown',function(e){if(e.key==='Escape')closeNotFound()});
addEventListener('pageshow',function(){clearTimeout(searchTimer);var box=document.getElementById('one');if(box)box.classList.remove('show')});
