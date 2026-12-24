(function(){
var d=document,h=d.documentElement,q=function(s){return Array.prototype.slice.call(d.querySelectorAll(s))};
q('.l1 .t2').forEach(function(b){b.onclick=function(){
var now=h.dataset.theme||(matchMedia('(prefers-color-scheme: dark)').matches?'dark':'light'),next=now==='dark'?'light':'dark';
h.dataset.theme=next;try{localStorage.setItem('theme',next)}catch(e){}}});
var val={b:70,c:50,s:30},past=[],undo=d.querySelector('[data-undo]');
function show(){for(var k in val){
q('[data-k='+k+']').forEach(function(i){i.value=val[k];i.parentNode.style.setProperty('--p',val[k]/100)});
q('[data-out='+k+']').forEach(function(o){o.textContent=val[k]})}
h.style.setProperty('--b',val.b/100);undo.hidden=!past.length;
q('[data-pre]').forEach(function(b){var on=+b.dataset.pre===val.b;b.classList.toggle('on',on);b.setAttribute('aria-pressed',on)})}
function set(k,v){v=Math.max(0,Math.min(100,v));if(v===val[k])return;past.push([k,val[k]]);val[k]=v;show()}
q('[data-pre]').forEach(function(b){b.onclick=function(){set('b',+b.dataset.pre)}});
q('[data-step]').forEach(function(b){b.onclick=function(){set('b',val.b+ +b.dataset.step)}});
q('[data-k]').forEach(function(i){var k=i.dataset.k,from=null;
i.oninput=function(){if(from===null)from=val[k];h.classList.add('drag');val[k]=+i.value;show()};
i.onchange=function(){h.classList.remove('drag');if(from!==null&&from!==val[k])past.push([k,from]);from=null;show()}});
undo.onclick=function(){var p=past.pop();if(p){val[p[0]]=p[1];show();if(undo.hidden)d.querySelector('.app [data-pre]').focus({preventScroll:true})}};
// As in the app: a click doesn't change the value, only dragging does.
var bar=d.querySelector('.bar'),slide=bar.querySelector('input'),held=null;
slide.addEventListener('pointerdown',function(e){e.preventDefault();slide.focus({preventScroll:true});slide.setPointerCapture(e.pointerId);held={x:e.clientX,b:val.b}});
slide.addEventListener('pointermove',function(e){if(!held||(!h.classList.contains('drag')&&Math.abs(e.clientX-held.x)<3))return;h.classList.add('drag');val.b=Math.max(0,Math.min(100,Math.round(held.b+(e.clientX-held.x)/bar.clientWidth*100)));show()});
function letGo(){if(held&&held.b!==val.b)past.push(['b',held.b]);held=null;h.classList.remove('drag');show()}
slide.addEventListener('pointerup',letGo);slide.addEventListener('pointercancel',letGo);
var grip=d.querySelector('.grip'),from=null;
grip.onpointerdown=function(e){grip.setPointerCapture(e.pointerId);from=val.b;h.classList.add('drag')};
grip.onpointermove=function(e){if(from===null)return;val.b=Math.max(0,Math.min(100,Math.round(e.clientX/h.clientWidth*100)));show()};
grip.onpointerup=grip.onpointercancel=function(){if(from!==null&&from!==val.b)past.push(['b',from]);from=null;h.classList.remove('drag');show()};
q('[data-send]').forEach(function(b){b.onclick=function(){
var u=location.href.split('#')[0],t=q('[data-send] span');
function copied(){var old=t[0].dataset.t||(t[0].dataset.t=t[0].textContent);t.forEach(function(s){s.textContent=b.dataset.copied});setTimeout(function(){t.forEach(function(s){s.textContent=old})},2500)}
function copy(){if(navigator.clipboard)navigator.clipboard.writeText(u).then(copied,function(){prompt('',u)});else prompt('',u)}
if(navigator.share)navigator.share({title:d.title,url:u}).catch(function(e){if(e.name!=='AbortError')copy()});else copy()}});
})();
