// Behind the page: two ribbons of fine strings that drift very slowly. They do not follow the pointer or the scrolling; a note only makes them breathe a little.
(()=>{
const c=document.createElement("canvas"),g=c.getContext("2d"),slow=matchMedia("(prefers-reduced-motion:reduce)");c.id="threads";c.setAttribute("aria-hidden","true");document.body.prepend(c);
let W=0,H=0,D=1,t=0,last=0,lift=0,aim=0;
const RIB=[{n:24,y:.30,a:.17,k:1.25,s:.10,w:.13,p:0,col:["143,217,234","37,144,160"]},{n:20,y:.80,a:.13,k:1.6,s:-.075,w:.11,p:2.4,col:["37,144,160","30,140,92"]}];
function size(){D=Math.min(2,devicePixelRatio||1);W=innerWidth;H=innerHeight;c.width=W*D;c.height=H*D;paint()}
function paint(){
  g.setTransform(D,0,0,D,0,0);g.clearRect(0,0,W,H);g.lineWidth=1;const seg=Math.max(26,Math.min(64,Math.round(W/22))),small=W<700?.62:1;
  RIB.forEach((r,q)=>{const lit=g.createLinearGradient(0,0,W,0);lit.addColorStop(0,`rgba(${r.col[1]},0)`);lit.addColorStop(.2,`rgba(${r.col[1]},.9)`);lit.addColorStop(.62,`rgba(${r.col[0]},.9)`);lit.addColorStop(1,`rgba(${r.col[1]},.15)`);g.strokeStyle=lit;
    for(let i=0;i<r.n;i++){const u=i/(r.n-1)*2-1;g.globalAlpha=(.13+.17*(1-Math.abs(u)))*small;g.beginPath();
      for(let j=0;j<=seg;j++){const x=j/seg,X=x*W,th=x*Math.PI*2*r.k+t*r.s*6+r.p;
        let y=H*(r.y+r.a*Math.sin(th)+.05*Math.sin(th*.47+t*.21+q))+u*H*r.w*Math.cos(th*.83+t*r.s*3.1)*(.55+.45*Math.sin(x*3+q))*(1+lift*.05);
        j?g.lineTo(X,y):g.moveTo(X,y)}g.stroke()}});g.globalAlpha=1}
function loop(now){requestAnimationFrame(loop);if(document.hidden||now-last<40)return;const dt=Math.min(.08,(now-last)/1000);last=now;t+=dt*(slow.matches?.1:.22);lift+=(aim-lift)*.04;aim*=.97;paint()}
addEventListener("resize",size);addEventListener("nabra-note",e=>{aim=Math.min(1,aim+e.detail*.2)});
size();requestAnimationFrame(loop);
})();
