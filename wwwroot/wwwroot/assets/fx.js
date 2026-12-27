(function(){
  // 3s loader: first open of the session, and right after login
  var after=sessionStorage.getItem('ironiq-justin'), seen=sessionStorage.getItem('ironiq-seen');
  sessionStorage.removeItem('ironiq-justin'); sessionStorage.setItem('ironiq-seen','1');
  if(after||!seen){
    var l=document.createElement('div'); l.id='loader';
    l.innerHTML='<img src="/assets/logo.svg" alt=""><strong>IRONIQ</strong><i></i><span>'+(after?'Preparing your dashboard...':'Loading...')+'</span>';
    document.body.prepend(l); setTimeout(function(){l.remove()},3000);
  }
  // typing text on login / register
  var el=document.querySelector('.auth-side h1 em'); if(!el)return;
  el.classList.add('typed');
  var w=0,c=0,del=false;
  (function type(){
    var words=document.documentElement.lang==='ar'?['رحلة القوة.','عيلة اللياقة.','أفضل نسخة منك.']:['strength journey.','fitness family.','best shape.'];
    c+=del?-1:1; el.textContent=words[w].slice(0,c);
    var wait=del?40:90;
    if(!del&&c>=words[w].length){del=true;wait=1500}
    if(del&&c<=0){del=false;w=(w+1)%words.length}
    setTimeout(type,wait);
  })();
})();
(function(){
  var arrow='<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4M16 17l5-5-5-5M21 12H9"/></svg>';
  var person='<svg width="22" height="22" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" aria-hidden="true"><circle cx="12" cy="8" r="4"/><path d="M4 21c1-4.5 4-6 8-6s7 1.5 8 6"/></svg>';
  var old=document.querySelector('.logout-btn'), links=document.querySelectorAll('.land-top .pill-btn');
  var logged=sessionStorage.getItem('ironiq-auth')||localStorage.getItem('ironiq-auth');
  if(!old&&!(logged&&links.length))return;
  var host=old?old.parentNode:links[0].parentNode;
  var wrap=document.createElement('div'); wrap.className='me';
  wrap.innerHTML='<a class="me-btn" href="profile.html" aria-label="Profile" title="Profile">'+person+'</a><button type="button" class="me-out" aria-label="Log out" title="Log out">'+arrow+'</button>';
  host.appendChild(wrap);
  if(old){old.remove(); var a=host.querySelector('.admin'); if(a)a.remove();}
  links.forEach(function(l){if(logged)l.remove()});
  // public pages have no confirm box of their own
  if(!document.getElementById('confirmModal')){
    var m=document.createElement('div'); m.className='modal-backdrop'; m.id='confirmModal';
    m.innerHTML='<div class="modal"><h3></h3><p data-confirm-text></p><div class="modal-actions"><button type="button" class="btn btn-secondary"></button><button type="button" class="btn btn-danger"></button></div></div>';
    document.body.appendChild(m);
    var b=m.querySelectorAll('button'); b[0].onclick=closeConfirm; b[1].onclick=logout;
    wrap.querySelector('.me-out').addEventListener('click',function(){
      var ar=document.documentElement.lang==='ar';
      m.querySelector('h3').textContent=ar?'تأكيد الإجراء':'Confirm action';
      b[0].textContent=ar?'إلغاء':'Cancel'; b[1].textContent=ar?'تسجيل الخروج':'Log out';
    });
  }
  wrap.querySelector('.me-out').addEventListener('click',askLogout);
})();
