// The oud in the logo: four strings that swing when touched, and seventeen oud pieces: old melodies the world knows and nobody owns (music/pieces.py). Once started, the music goes on from piece to piece until someone stops it.
(()=>{
const NS="http://www.w3.org/2000/svg",X0=806,X1=1572,N=13,SR=44100;
const Y=[[665.1,670.9,674.6,676.1,675.6,673.5,670.2,666.1,661.2,655.7,649.6,642.8,635.7],[701.8,703.4,703.3,701.7,698.8,694.7,689.4,683.2,676.3,668.7,660.8,652.7,644.6],[729.9,730.1,728.8,725.8,721.3,715.4,708.5,700.7,692,682.8,673.3,664,655.7],[759.5,758.6,756,751.9,746,738.6,729.8,719.8,708.9,697.4,686.1,675.4,666.5]];
const OPEN=[60,55,50,45];
// one plucked course: a quill strikes two gut strings a hair apart over a wooden bowl, close to the ear
const P={ring:1.3,damp:.25,quill:1,wood:.8,room:.05,soft:.95,pick:.14,det:3.5};
function pluck(midi,secs,seed,force=1){
  const n=Math.floor(SR*secs),out=new Float32Array(n);let r=seed||7;const rnd=()=>((r=(r*16807)%2147483647)/1073741823.5)-1;
  const f0=440*Math.pow(2,(midi-69)/12);
  for(const[cents,late,amp]of[[-P.det,0,1],[P.det,.004+((seed||7)%5)*.0012,.85]]){
    const per=SR/(f0*Math.pow(2,cents/1200))-P.damp,len=Math.floor(per),fr=per-len,L=len+1,b=new Float32Array(L),raw=new Float32Array(L),pick=Math.max(2,Math.round(len*(P.pick+((seed||7)%7-3)*.008)));
    let lp=0;for(let i=0;i<L;i++){lp+=P.soft*(.45+.55*force)*(rnd()-lp);raw[i]=lp}for(let i=0;i<L;i++)b[i]=raw[i]-.9*raw[(i+L-pick)%L];
    const loss=Math.pow(.001,1/(f0*Math.max(.7,P.ring-(midi-50)*.025)));let p=0,prev=0;
    for(let i=Math.floor(late*SR);i<n;i++){const u=b[p],v=u+(b[(p+1)%L]-u)*(1-fr);b[p]=loss*((1-P.damp)*v+P.damp*prev);prev=v;p=(p+1)%L;out[i]+=v*amp}
  }
  let top=0;for(const x of out)top=Math.max(top,Math.abs(x));
  let q=0;for(let i=0;i<SR*.03;i++){q+=.35*(rnd()-q);out[i]+=q*top*P.quill*force*3*Math.exp(-i/(SR*.0045))}
  const dry=out.slice();out.fill(0);for(let i=0;i<n;i++)out[i]=dry[i]*.75;
  for(const[f,w,g]of[[98,9,.8],[186,7,.9],[268,6,.6],[415,6,.55],[640,5,.4],[1050,4,.28],[1900,3,.2]]){const o=2*Math.PI*f/SR,al=Math.sin(o)/(2*w),a0=1+al,c=Math.cos(o);let x1=0,x2=0,y1=0,y2=0;for(let i=0;i<n;i++){const x=dry[i],y=(al*x-al*x2+2*c*y1-(1-al)*y2)/a0;x2=x1;x1=x;y2=y1;y1=y;out[i]+=y*g*P.wood}}
  const wet=out.slice();for(const[ms,g]of[[7,.5],[11,-.42],[17,.3],[23,-.2]]){const d=Math.round(ms*SR/1000);let l=0;for(let i=d;i<n;i++){l+=.35*(wet[i-d]-l);out[i]+=l*g*P.room*2}}
  top=0;for(const x of out)top=Math.max(top,Math.abs(x));const tail=Math.floor(SR*.1);for(let i=0;i<n;i++)out[i]*=.85/top*Math.min(1,i/20)*Math.min(1,(n-i)/tail);
  return out}
if(typeof document==="undefined"){module.exports={pluck,SR,P};return}

const svg=document.querySelector("#oud"),btn=document.querySelector("#play"),calm=matchMedia("(prefers-reduced-motion:reduce)");
if(!svg)return;
const S=Y.map((y,k)=>{const p=document.createElementNS(NS,"path"),h=document.createElementNS(NS,"path");p.setAttribute("class","string");h.setAttribute("class","hit");svg.append(p);h.setAttribute("d",curve(y));svg.append(h);p.setAttribute("d",curve(y));h.addEventListener("pointerenter",e=>{if(e.pointerType!=="touch")touch(k)});h.addEventListener("pointerdown",e=>{e.stopPropagation();wake();touch(k)});return{y,p,a:0,t:0}});
function curve(y){let d="";for(let i=0;i<N;i++){const x=X0+(X1-X0)*i/(N-1);if(!i){d=`M${x} ${y[0].toFixed(1)}`;continue}const q=j=>y[Math.max(0,Math.min(N-1,j))],w=(X1-X0)/(N-1)/3;d+=`C${(x-2*w).toFixed(1)} ${(y[i-1]+(q(i)-q(i-2))/6).toFixed(1)} ${(x-w).toFixed(1)} ${(y[i]-(q(i+1)-q(i-1))/6).toFixed(1)} ${x.toFixed(1)} ${y[i].toFixed(1)}`}return d}
// the mic, which is the dot of the noon: a light weight on a soft spring. Each clear note tips it one way, then the other, with a small hop; now and then it rolls onto its next side.
const dot=document.querySelector("#dot"),D={r:0,vr:0,y:0,vy:0,x:0,vx:0,side:1,turn:0,hit:0,rolled:0,run:0,last:0};
function nod(f){const now=performance.now();if(!dot||now-D.hit<170)return;D.hit=now;D.side=-D.side;D.vr+=D.side*95*f;D.vx+=D.side*.42*f;D.vy=Math.max(-1.7,D.vy-1.25*f);
  if(now-D.rolled>6500&&f>.8){D.rolled=now;D.turn+=180*D.side;D.vy=-2.1}
  if(!D.run){D.last=now;D.run=requestAnimationFrame(sway)}}
function sway(now){let left=Math.min(.1,(now-D.last)/1000);D.last=now;
  while(left>0){const t=Math.min(.008,left);left-=t;D.vr+=(-62*(D.r-D.turn)-4.6*D.vr)*t;D.r+=D.vr*t;D.vx+=(-62*D.x-4.6*D.vx)*t;D.x+=D.vx*t;D.vy+=(-105*D.y-6.5*D.vy)*t;D.y+=D.vy*t}
  if(Math.abs(D.r-D.turn)+Math.abs(D.vr)*.1<.12&&Math.abs(D.y)+Math.abs(D.vy)*.1+Math.abs(D.x)<.004){D.r=D.turn=D.turn%360;D.x=D.y=D.vr=D.vx=D.vy=0;D.run=0}else D.run=requestAnimationFrame(sway);
  dot.style.transform=D.run||D.turn?`translate(${(D.x*45).toFixed(2)}%,${(D.y*22).toFixed(2)}%) rotate(${D.r.toFixed(2)}deg)`:""}
let run=0;
function swing(k,a){if(a>=14.5)nod(Math.min(1,a/20));const s=S[k];s.a=a;s.t=performance.now();dispatchEvent(new CustomEvent("nabra-note",{detail:Math.min(1,a/20)}));if(!run)run=requestAnimationFrame(step)}
function step(now){let live=false;S.forEach((s,k)=>{if(!s.a)return;const t=(now-s.t)/1000,e=s.a*Math.exp(-t*2.6);if(e<.25){s.a=0;s.p.setAttribute("d",curve(s.y));return}live=true;const w=Math.cos(t*(58+k*-5)),w2=Math.cos(t*97);s.p.setAttribute("d",curve(s.y.map((y,i)=>{const u=i/(N-1);return y+e*(Math.sin(Math.PI*u)*w+.35*Math.sin(2*Math.PI*u)*w2)})))});run=live?requestAnimationFrame(step):0}
function note(k){if(svg.querySelectorAll(".note").length>9)return;const g=document.createElementNS(NS,"g"),u=.12+Math.random()*.76,i=Math.round(u*(N-1)),two=Math.random()<.4;g.setAttribute("transform",`translate(${X0+(X1-X0)*u} ${Y[k][i]})`);const m=document.createElementNS(NS,"path");m.setAttribute("class","note");m.style.setProperty("--dx",(Math.random()*90-45).toFixed(0)+"px");m.setAttribute("d",two?"M12 0c0 9-8 16-19 16s-17-6-17-13S-15-11-4-11q6 0 10 3V-76L58-88V-12c0 9-8 16-19 16S22-2 22-9 31-23 42-23q6 0 10 3V-66L12-57Z":"M12 0c0 9-8 16-19 16s-17-6-17-13S-15-11-4-11q6 0 10 3V-84h6c2 20 28 24 25 52-5-15-15-19-25-21Z");m.addEventListener("animationend",()=>g.remove());g.append(m);svg.append(g)}
let ctx,out,timer=0;const made={};
function wake(){if(!ctx){const A=window.AudioContext||window.webkitAudioContext;if(!A)return;ctx=new A();out=ctx.createGain();out.gain.value=.8;out.connect(ctx.destination)}if(ctx.state==="suspended")ctx.resume()}
function sound(m,vol){if(!ctx)return;if(!made[m]){const d=pluck(m,2.4,m*31+7),b=ctx.createBuffer(1,d.length,SR);b.copyToChannel(d,0);made[m]=b}const s=ctx.createBufferSource(),g=ctx.createGain();s.buffer=made[m];g.gain.value=vol;s.connect(g);g.connect(out);s.start()}
let last=0;function touch(k){const now=performance.now();if(now-last<45)return;last=now;swing(k,15);note(k);if(!playing&&ctx&&(ctx.state==="running"||navigator.userActivation&&navigator.userActivation.isActive))sound(OPEN[k],.75)}
let playing=false,held=false,song,list=null,at=0,i=0,wait=0,fails=0;const which=m=>m>=61?0:m>=56?1:m>=46?2:3,next=document.querySelector("#next"),name=document.querySelector("#piece"),COUNT=17;
try{at=(+localStorage.getItem("nabra-song")||0)%COUNT}catch{}
function label(){name.textContent=list?list[at][document.documentElement.lang==="ar"?"ar":"en"]:"";next.hidden=!playing||!list}
new MutationObserver(label).observe(document.documentElement,{attributes:true,attributeFilter:["lang"]});
function halt(){playing=held=false;clearInterval(wait);cancelAnimationFrame(timer);song.pause();btn.classList.remove("on");label()}
function tick(){cancelAnimationFrame(timer);if(!playing||held)return;const t=song.currentTime,T=list?list[at].notes:[];while(i<T.length&&T[i][0]<=t){const[b,m,v]=T[i++];if(t-b>.3)continue;swing(which(m),6+v*14);if(v>.38)note(which(m))}timer=requestAnimationFrame(tick)}
function start(){i=0;song.src=`music/${at+1}.mp3`;try{localStorage.setItem("nabra-song",at)}catch{}label();go()}
function go(){song.play().then(()=>{fails=0;tick()}).catch(e=>{if(e.name!=="AbortError"&&playing)halt()})}
function skip(){at=(at+1)%COUNT;start()}
function perform(){if(playing)return halt();
  if(!song){song=new Audio();song.volume=.75;song.addEventListener("ended",skip);song.addEventListener("error",()=>{if(!playing)return;++fails<COUNT?skip():halt()})}
  if(!list)fetch("music/notes.json").then(r=>r.json()).then(x=>{list=x;label()}).catch(()=>{});
  playing=true;btn.classList.add("on");start()}
// the music waits while a visitor records or listens to their own voice, then goes on
addEventListener("nabra-voice",()=>{if(!playing||held)return;held=true;song.pause();clearInterval(wait);wait=setInterval(()=>{if(window.nabraBusy())return;clearInterval(wait);held=false;if(playing)go()},400)});
next.addEventListener("click",()=>{if(playing&&!held)skip()});
btn.addEventListener("click",perform);
// pressing the logo anywhere else strums all four strings
svg.parentNode.addEventListener("pointerdown",()=>{wake();[3,2,1,0].forEach((k,i)=>setTimeout(()=>{last=0;touch(k)},i*75))});
// people who switched motion off only see the strings move when they play them; a quiet, silent strum on arrival and now and then, only while the logo is on screen
let seen=true;new IntersectionObserver(e=>seen=e[0].isIntersecting).observe(svg);
const strum=()=>{if(!calm.matches&&seen&&!playing&&!document.hidden)[3,2,1,0].forEach((k,i)=>setTimeout(()=>{if(playing)return;swing(k,10);if(!i)nod(.5);if(i%2)note(k)},i*110))};
setTimeout(strum,1300);setInterval(strum,9000);
})();
