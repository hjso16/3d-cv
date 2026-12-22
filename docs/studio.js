'use strict';
const $ = selector => document.querySelector(selector);
const canvas = $('#unity'), hint = $('#hint'), pins = $('#pins'), nav = $('nav');
const paths = {
  home:'M3 10 12 3l9 7v10H3z M9 20v-7h6v7',
  person:'M16 7a4 4 0 1 1-8 0 4 4 0 1 1 8 0M4 21a8 7 0 0 1 16 0',
  folder:'M2 7V5q0-1 2-1h5l3 3h8q2 0 2 2v9q0 2-2 2H4q-2 0-2-2zM2 10h20',
  school:'M1 9l11-5 11 5-11 5zM5 11v6q7 5 14 0v-6M22 10v7',
  code:'M7 6 1 12l6 6M17 6l6 6-6 6M14 4l-4 16',
  mail:'M3 5h18v14H3zM3 6l9 7 9-7',
  arrow:'M3 12h17m-7-7 7 7-7 7', back:'M21 12H4m7 7-7-7 7-7',
  out:'M6 18 18 6M7 6h11v11', plus:'M5 12h14M12 5v14',
  expand:'M9 4H4v5m11-5h5v5M4 15v5h5m6 0h5v-5',
  git:'M9 21v-4C4 16 3 14 3 10c0-1 .5-3 1.7-4C4 5 4 4 4.6 2.5L9 4a15 15 0 0 1 6 0l4.4-1.5C20 4 20 5 19.3 6 20.5 7 21 9 21 10c0 4-1 6-6 7v4M9 19C4 21 5 17 2 17',
  rotate:'M5 7a9 9 0 1 1-1 8M4 3v6h6',
  drag:'M8 12V5a1.6 1.6 0 0 1 3.2 0v6-8a1.6 1.6 0 0 1 3.2 0v8-6a1.6 1.6 0 0 1 3.2 0v7-4a1.6 1.6 0 0 1 3.2 0v7q0 7-7 7h-1q-4 0-6-3l-4-6q0-3 3-1l2 2z'
};
const svg = (key,n=20) => '<svg aria-hidden="true" width="'+n+'" height="'+n+'" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round"><path d="'+paths[key]+'"/></svg>';
document.querySelectorAll('[data-icon]').forEach(el=>el.innerHTML=svg(el.dataset.icon,el.dataset.icon==='out'?15:21));
const names=['Oda','Hakkımda','Projeler','Eğitim','Beceriler','İletişim'];
const markers=[], offsets=[[-.035,-.067],[-.028,-.055],[.015,-.025],[.02,-.057],[.024,-.078]];
let player, resume, active=-1, ready=false, externalData=false;
names.forEach((name,i)=>{
  const button=document.createElement('button');
  button.dataset.go=i-1;
  button.innerHTML=svg(['home','person','folder','school','code','mail'][i])+name;
  nav.append(button);
  if(!i){button.setAttribute('aria-current','page');return;}
  const pin=document.createElement('button');
  pin.className='pin'; pin.dataset.go=i-1;
  pin.innerHTML=svg('plus',18)+'<span>'+name+'</span>';
  pin.setAttribute('aria-label',name);
  pins.append(pin);markers.push(pin);
});
function place(i,x,y){
  markers[i].style.left=x+'px';
  markers[i].style.top=y+'px';
}
function initialPins(){
  if(ready)return;
  const w=pins.clientWidth,h=pins.clientHeight,k=Math.min(w/1280,h/1080);
  [[188,310],[440,308],[965,509],[694,327],[1016,314]].forEach(([x,y],i)=>place(i,w/2+(x-640)*k,h/2+(y-540)*k));
}
new ResizeObserver(initialPins).observe(pins);
initialPins();
window.studioPin=(i,x,y)=>{
  const w=pins.clientWidth,h=pins.clientHeight,k=Math.min(w/1.18,h);
  const left=w*x+offsets[i][0]*k,top=h*y+offsets[i][1]*k;
  markers[i].hidden=left<14||left>w-14||top<14||top>h-14;
  place(i,left,top);
};
function send(method,value){if(ready&&player)player.SendMessage('Studio',method,value);}
function render(){
  if(active<0||!resume)return;
  const section=resume.sections[active];
  $('#detail h2').textContent=section.title;
  const entries=$('#entries');entries.replaceChildren();
  section.items.forEach(item=>{
    const article=document.createElement('article'),title=document.createElement('h3'),desc=document.createElement('p');
    title.textContent=item.title;desc.textContent=item.text;
    article.append(title);
    const contact=active===4&&item.link;
    if(!contact)article.append(desc);
    if(item.link&&/^(https:\/\/|mailto:)/.test(item.link)){
      const a=document.createElement('a');
      a.href=item.link;a.rel='noopener';a.target='_blank';
      a.textContent=item.linkLabel||(contact?item.text:'Kaynak kodu');
      a.insertAdjacentHTML('beforeend',svg('out',16));
      if(item.linkPrefix){
        const row=document.createElement('div'),prefix=document.createElement('strong');
        row.className='project-link';
        prefix.textContent=item.linkPrefix;
        row.append(prefix,a);article.append(row);
      }else article.append(a);
    }
    entries.append(article);
  });
}
function go(index){
  active=index;
  const home=index===-1;
  document.body.classList.toggle('focused',!home);
  $('#detail').hidden=home;$('#intro').hidden=!home;pins.hidden=!home;
  nav.querySelectorAll('button').forEach((btn,i)=>{
    if(i===index+1)btn.setAttribute('aria-current','page');else btn.removeAttribute('aria-current');
  });
  if(!home){$('#detail h2').textContent=names[index+1];render();$('#detail h2').focus({preventScroll:true});}
  $('#copy').scrollTop=0;
  window.scrollTo(0,0);
  send('FocusSection',index);
}
document.addEventListener('click',event=>{
  const link=event.target.closest('[data-go]');
  if(link)go(Number(link.dataset.go));
});
document.addEventListener('keydown',event=>{
  if(event.altKey||event.ctrlKey||event.metaKey)return;
  if(event.key==='Escape'||event.key==='Home')go(-1);
  if(/^[1-5]$/.test(event.key))go(Number(event.key)-1);
  if(event.key==='ArrowLeft'||event.key==='ArrowRight')send('RotateBy',event.key==='ArrowLeft'?-9:9);
  if(event.key==='+'||event.key==='-')send('ZoomBy',event.key==='+'?.1:-.1);
});
if(!document.fullscreenEnabled)$('#fullscreen').hidden=true;
$('#fullscreen').onclick=()=>document.fullscreenElement?document.exitFullscreen():document.documentElement.requestFullscreen();
let drag;
canvas.onpointerdown=e=>{canvas.setPointerCapture(e.pointerId);drag=[e.clientX,e.clientY];};
canvas.onlostpointercapture=()=>drag=null;
canvas.onpointermove=e=>{
  if(!drag)return;
  send('RotateBy',(e.clientX-drag[0])*.2);send('TiltBy',(e.clientY-drag[1])*.16);
  drag=[e.clientX,e.clientY];
};
canvas.addEventListener('wheel',e=>{
  if(!ready||e.ctrlKey)return;
  e.preventDefault();send('ZoomBy',-Math.sign(e.deltaY)*.09);
},{passive:false});
function connect(){
  if(!ready||!player)return;
  document.body.classList.add('loaded');
  hint.innerHTML=svg('drag',17)+'Sürükle ve döndür <button title="Görünümü sıfırla" aria-label="Görünümü sıfırla">'+svg('rotate',16)+'</button>';
  hint.querySelector('button').onclick=()=>send('FocusSection',active);
  send('Motion',matchMedia('(prefers-reduced-motion: reduce)').matches?1:0);
  send('FocusSection',active);
}
fetch('cv.json?v=ff667e4',{cache:'no-cache'}).then(r=>r.json()).then(data=>{resume=data;externalData=true;render();}).catch(()=>{});
window.studioReady=json=>{
  if(!externalData)resume=JSON.parse(json);
  ready=true;render();connect();
};
function fallback(error){
  console.warn(error);
  hint.textContent='3D açılamadı. CV’yi menüden inceleyebilirsin.';
}
if(typeof createUnityInstance==='function' && canvas.getContext('webgl2',{antialias:true})){
  createUnityInstance(canvas,window.unityConfig,p=>{
    if(!ready)hint.textContent='Oda yükleniyor · %'+Math.round(100*p);
  }).then(instance=>{player=instance;connect();}).catch(fallback);
}else fallback('WebGL 2');
