using System;using System.Collections.Generic;using System.Linq;using System.Threading;
namespace Nabra{
public class Preset{
 public string From,Name="Clean";public float LowCut=80,Noise=0.5f,Gate=-55,Comp=0.35f,DeEss=0.2f,Gain=0,Ai=.5f;public bool NoiseOn=true,AiOn,GateOn=true,CompOn=true,DeEssOn=true,EqOn=true,PitchOn,ReverbOn,EchoOn,WarmOn;
 public bool StudioOn,DryOn,AirOn,LevelOn,RobotOn,GhostOn,CrushOn,LagOn,WobbleOn,ClonesOn,BackOn,OtherOn,ChimeOn,LowerOn;public float Lower=-1,Other=210,Studio=0.9f,Dry=0.6f,Air=0.5f,Level=0.8f,Robot=1f,Ghost=1f,Crush=0.6f,Lag=0.6f,Wobble=0.6f,Clones=0.8f,Back=0.4f;public bool Fun;
 public float Pitch=-3,Reverb=.3f,Echo=.3f,Warm=.4f;public List<string> Rows;public Side Vm;
 public const int Bands=9;static readonly float[] five={110,300,1200,3600,9000};public float[] Freq=Spread(five);public float[] Eq=new float[Bands];
 // Older presets have five equalizer points. Four flat ones join them in the widest gaps, so the sound stays exactly the same.
 static float[] Spread(float[] f){var l=f.ToList();while(l.Count<Bands){int k=0;for(int i=1;i<l.Count-1;i++)if(l[i+1]/l[i]>l[k+1]/l[k])k=i;l.Insert(k+1,(float)Math.Sqrt(l[k]*l[k+1]));}return l.ToArray();}
 Preset Widen(){if(Eq!=null&&Eq.Length==5){if(Freq==null||Freq.Length!=5)Freq=five;var f=Freq.Select(x=>Settings.In(x,45,16000,1000)).OrderBy(x=>x).ToArray();var w=Spread(f);var e=new float[Bands];for(int i=0;i<5;i++)e[Array.IndexOf(w,f[i])]=Eq[i];Freq=w;Eq=e;}return this;}
 public void Fix(){var d=new Preset();Name=(Name??"").Trim();if(Name.Length>48)Name=Name.Substring(0,48);LowCut=Settings.In(LowCut,20,400,80);Noise=Settings.In(Noise,0,1,.5f);Gate=Settings.In(Gate,-80,-25,-55);Comp=Settings.In(Comp,0,1,.35f);DeEss=Settings.In(DeEss,0,1,.2f);Gain=Settings.In(Gain,-12,18,0);Ai=Settings.In(Ai,0,1,.5f);Pitch=Settings.In(Pitch,-12,12,0);Reverb=Settings.In(Reverb,0,1,.3f);Echo=Settings.In(Echo,0,1,.3f);Warm=Settings.In(Warm,0,1,.4f);Studio=Settings.In(Studio,0,1,0.9f);Dry=Settings.In(Dry,0,1,0.6f);Air=Settings.In(Air,0,1,0.5f);Level=Settings.In(Level,0,1,0.8f);Robot=Settings.In(Robot,0,1,1f);Ghost=Settings.In(Ghost,0,1,1f);Crush=Settings.In(Crush,0,1,0.6f);Lag=Settings.In(Lag,0,1,0.6f);Wobble=Settings.In(Wobble,0,1,0.6f);Clones=Settings.In(Clones,0,1,0.8f);Back=Settings.In(Back,0,1,0.4f);Other=Settings.In(Other,80,350,210);Lower=Settings.In(Lower,-4,4,-1);if(Rows!=null)Rows=Rows.Where(x=>x!=null&&x.Length<20).Distinct().Take(30).ToList();
  if(Vm!=null)Vm.Fix();Widen();if(Freq==null||Freq.Length!=Bands)Freq=d.Freq;if(Eq==null||Eq.Length!=Bands)Eq=d.Eq;for(int i=0;i<Bands;i++){Freq[i]=Settings.In(Freq[i],45,16000,d.Freq[i]);Eq[i]=Settings.In(Eq[i],-12,12,0);}}
 public Preset Copy(){var p=(Preset)MemberwiseClone();p.Freq=(float[])Freq.Clone();p.Eq=(float[])Eq.Clone();if(Vm!=null)p.Vm=Vm.Copy();if(Rows!=null)p.Rows=Rows.ToList();return p;}
 // The same voice trick on top of your own noise cleaning, so holding a key never lets the fan or keyboard back in.
 public Preset Over(Preset own){var p=Copy();if(!p.AiOn&&own.AiOn){p.AiOn=true;p.Ai=own.Ai;p.NoiseOn=own.NoiseOn;p.Noise=own.Noise;p.GateOn=own.GateOn;p.Gate=own.Gate;}return p;}
 Preset With(Action<Preset> a){a(this);return this;}
 static Preset M(string n,float lc,float ns,float gt,float cp,float ds,float g,params float[] eq){return new Preset{Name=n,LowCut=lc,Noise=ns,Gate=gt,Comp=cp,DeEss=ds,Gain=g,Eq=eq,Freq=five,AiOn=true,NoiseOn=false,GateOn=true,CompOn=false,DeEssOn=false};}
 static Preset Tone(string n,float lc,params float[] eq){return M(n,lc,.5f,-60,.5f,.35f,0,eq);}
 // One of the presets that only change the equalizer.
 public static bool Tonal(string n){return n!=null&&BuiltIn().Any(p=>p.Name==n&&!p.Fun&&Listed(p));}
 // This curve on top of the settings somebody already has.
 public Preset On(Preset own){var p=own.Copy();p.Name=Name;p.From=null;p.Fun=false;p.Eq=(float[])Eq.Clone();p.Freq=(float[])Freq.Clone();p.LowCut=LowCut;return p;}
 // Every preset starts from the same three things: AI noise cancellation at half, the noise gate and the equalizer. Auto volume, the compressor and noise reduction stay off until somebody wants them.
 // The rest is only set to a good amount, ready for whoever switches it on. Studio tone at half evens out a cheap mic first, so the preset's own tone always lands on a clear voice.
 Preset Pro(float studio,float dry,float air,float level,float warm=0){StudioOn=true;Studio=studio;if(dry>0)Dry=dry;if(air>0)Air=air;Level=level;if(warm>0)Warm=warm;return this;}
 // Where the five equalizer bands sit.
 Preset At(params float[] f){Freq=f;return this;}
 Preset Joke(Action<Preset> a){Fun=true;a(this);return this;}
 // What the mic setup found out about your mic, on top of a built-in preset. Pranks only take the volume.
 public Preset Fit(MicFit f){if(f==null)return this;var p=Copy();/* Studio tone already sets every mic to the same strength */if(!StudioOn)p.Gain=Settings.In(p.Gain+f.Gain,-12,18,0);if(Fun)return p;if(f.Studio>0){p.Studio=p.StudioOn?Math.Max(p.Studio,f.Studio):f.Studio;p.StudioOn=true;}if(f.Warm>0){p.Warm=p.WarmOn?Math.Max(p.Warm,f.Warm):f.Warm;p.WarmOn=true;}if(f.Air>0){p.Air=p.AirOn?Math.Max(p.Air,f.Air):f.Air;p.AirOn=true;}if(f.Dry>0){p.DryOn=true;p.Dry=f.Dry;}if(f.DeEss>0){p.DeEss=p.DeEssOn?Math.Max(p.DeEss,f.DeEss):f.DeEss;p.DeEssOn=true;}return p;}
 // Takes the mic setup off again: only values that are exactly what it had set go back to the preset's own.
 public void Unfit(MicFit f,Preset q){if(q==null)return;var t=q.Fit(f);Func<float,float,float,bool> its=(v,a,b)=>Math.Abs(v-a)<.002||Math.Abs(v-b)<.002;if(!q.StudioOn&&f.Gain!=0&&its(Gain,t.Gain,t.Gain))Gain=q.Gain;if(q.Fun)return;
  if(f.Studio>0&&StudioOn&&its(Studio,t.Studio,f.Studio)){Studio=q.Studio;StudioOn=q.StudioOn;}if(f.Warm>0&&WarmOn&&its(Warm,t.Warm,f.Warm)){Warm=q.Warm;WarmOn=q.WarmOn;}if(f.Air>0&&AirOn&&its(Air,t.Air,f.Air)){Air=q.Air;AirOn=q.AirOn;}if(f.Dry>0&&DryOn&&its(Dry,t.Dry,f.Dry)){Dry=q.Dry;DryOn=q.DryOn;}if(f.DeEss>0&&DeEssOn&&its(DeEss,t.DeEss,f.DeEss)){DeEss=q.DeEss;DeEssOn=q.DeEssOn;}}
 // Voices that were too alike or too weak and left; a key bound to one now plays its closest relative.
 public static readonly Dictionary<string,string> Gone=new Dictionary<string,string>{{"Emo","E-boy"},{"Studio","Natural"},{"Deep","Midnight"},{"Low and crisp","Midnight"},{"Boom arm","Pearl"},{"Desk mic","First light"},{"Rich","Velvet"},{"Low podcast","Podcast"},{"Gaming","Streamer"},{"Commentator","Streamer"},{"Big hall","Singer"},{"Drive-thru","Airport"},{"Phone call","Airport"},{"Radio","Broadcast"},{"Smooth","Cozy"},{"Vintage","Cozy"},{"Noisy room","First light"},{"Keyboard killer","First light"},{"Late night","Storytelling"},{"ASMR","Storytelling"},{"Villain","Demon"},{"Giant","Demon"},{"Ghost","Demon"},{"Old man","Demon"},{"Chipmunk","Robot"},{"Alien","Robot"},{"Mosquito","Robot"},{"Broken mic","Bad internet"},{"Clones","Airport"},{"Underwater","Airport"},{"Drunk","Backwards"}};
 // These only got a new name or a better version, so whoever had one on is moved over. For the others the sound you had stays.
 public static readonly string[] Moved={"Emo","Studio","Deep","Low and crisp","Boom arm","Desk mic","Rich","Low podcast","Gaming","Big hall"};
 // Still here for people who already use them, but no longer offered.
 public static bool Listed(Preset p){return p.Name!="Man"&&p.Name!="Woman"&&p.Name!="Child"&&p.Name!="Movie trailer"&&p.Name!="Headset rescue";}
 public static Preset[] BuiltIn(){return new[]{
  // The main presets are an equalizer curve and nothing else, on your voice as your mic hears it. Noise, gate, volume and every other effect stay how you set them when you switch.
  // Small, wide moves: the boxy middle a little down, the words and the air a little up, and each one leans its own way from there.
  Tone("Natural",60,1,-2,0,2,2).At(100,280,700,3500,10000),
  Tone("Midnight",45,6,-4,-1.5f,3,2).At(150,380,900,3200,9000),
  Tone("First light",80,-2,-3,0,3,6).At(130,320,900,5000,11000),
  Tone("Silk",55,2,-2.5f,1,0,5).At(110,350,1200,3300,10500),
  Tone("Pearl",60,1,-4,-1.5f,2,5).At(120,400,1000,2600,9000),
  Tone("Cardamom",55,2,3,-4,2.5f,2).At(110,190,520,2700,8500),
  Tone("Oasis",65,0,-5,-1,4,3).At(110,360,900,4300,9500),
  Tone("Velvet",50,5,1,-4,2,4).At(140,260,700,3000,10500),
  Tone("Podcast",60,4,-2.5f,-3.5f,4,2.5f).At(140,330,600,2900,9500),
  Tone("Streamer",70,1,-4,-2,6,3).At(120,300,800,3900,10000),
  Tone("Creator",60,3,-3,-3.5f,4.5f,5).At(130,300,650,5000,11000),
  Tone("Clear",80,-3,-4,-1,4.5f,4).At(130,300,750,3000,9000),
  // The user's own Voicemeeter curve (SideTests.Crispy), fitted to these bands and lifted 9 dB as a whole so it is as loud as its neighbours.
  Tone("Crispy",83.3f,4.6f,3.8f,-2.8f,-3.6f,-3.5f,-2.4f,-1.1f,2.3f,8.2f).At(130,236,480,804,1326,2224,4500,7500,9864),
  Tone("Cozy",55,4,2,-2.5f,1.5f,1).At(130,210,600,2500,8000),
  Tone("Broadcast",60,5,-5,-2,5,3).At(150,380,850,2400,9000),
  Tone("Storytelling",55,4,0,-3.5f,2.5f,4).At(150,250,720,2400,11000),
  // Demon and Bad internet keep the sound people know: do not touch them.
  M("Singer",95,.45f,-60,.5f,.4f,-4f, 0,-4,-1,3,6).At(120,300,1000,3200,8500).Pro(.5f,.4f,.6f,.7f,.12f).With(p=>{p.Fun=p.ReverbOn=true;p.Reverb=.45f;}),
  M("Headset rescue",70,.6f,-60,.6f,.45f,-4f, 4,1,-4,1,4).At(130,240,950,2600,7500).Pro(1,.4f,.9f,.85f,.3f).With(p=>p.AirOn=true),
  M("Movie trailer",45,.5f,-60,.75f,.3f,-4f, 5,1,-1,1,.5f).Pro(.6f,.5f,.35f,.9f,.45f).With(p=>{p.PitchOn=true;p.Pitch=-2.2f;}),
  M("Man",60,.5f,-60,.55f,.45f,-4f, 2,0,0,1,0).Pro(.6f,.5f,.2f,.85f,.12f).With(p=>{p.OtherOn=true;p.Other=105;}),
  M("Woman",120,.5f,-60,.55f,.45f,-4f, -2,0,0,1,1).Pro(.6f,.5f,.3f,.85f).With(p=>{p.OtherOn=true;p.Other=210;}),
  M("Child",170,.5f,-60,.55f,.45f,-4f, -4,-1,1,1,-1).Pro(.6f,.5f,.2f,.85f).With(p=>{p.OtherOn=true;p.Other=300;}),
  M("Demon",45,.5f,-60,.7f,.1f,5, 6,0,-1,1,0).Joke(p=>{p.PitchOn=p.ReverbOn=true;p.EqOn=false;p.Pitch=-8;p.Reverb=.35f;}),
  // Airport: ding, dong, then you, through the loudspeakers of a big hall.
  M("Airport",150,.5f,-60,.5f,.4f,0f, -3,-3,0,2,0).At(170,400,1500,2900,8000).Pro(.8f,.5f,.35f,.8f,.18f).Joke(p=>p.ChimeOn=true),
  // E-boy: a mouth right on the mic. Huge low end, the middle scooped out, a crisp top, one step lower, no echo at all.
  M("E-boy",35,.5f,-50,.6f,.3f,2f).Joke(p=>{p.StudioOn=p.WarmOn=p.LowerOn=true;p.Studio=.9f;p.Warm=.5f;p.Freq=new float[]{90,240,430,750,1300,2200,3500,6000,10000};p.Eq=new float[]{8,-11,-10,-9,-11,-9,3,-6,0};}),
  M("Robot",110,.5f,-60,.5f,.2f,3, -2,0,2,4,2).Joke(p=>p.RobotOn=true),
  M("Bad internet",90,.5f,-60,.6f,.2f,3, 0,0,2,0,-6).Joke(p=>{p.LagOn=p.CrushOn=true;p.EqOn=false;p.Lag=.85f;p.Crush=.06f;}),
  M("Backwards",80,.5f,-60,.5f,.2f,3, 0,0,0,1,1).Joke(p=>{p.BackOn=true;p.Back=.7f;})}.Select(p=>p.Widen()).ToArray();}}
// What the mic setup worked out for one mic. Nothing here is a recording, only a few numbers.
public class MicFit{public string Mic,Place;public float Gain,Studio,Warm,Air,Dry,DeEss;
 public void Fix(){Gain=Settings.In(Gain,-12,18,0);Studio=Settings.In(Studio,0,1,0);Warm=Settings.In(Warm,0,1,0);Air=Settings.In(Air,0,1,0);Dry=Settings.In(Dry,0,1,0);DeEss=Settings.In(DeEss,0,1,0);}}
public class Biquad{
 public double b0=1,b1,b2,a1,a2;double z1,z2;
 public float Do(float x){double y=b0*x+z1;z1=b1*x-a1*y+z2;z2=b2*x-a2*y;if(Math.Abs(z1)<1e-20)z1=0;return (float)y;}
 void N(double B0,double B1,double B2,double A0,double A1,double A2){b0=B0/A0;b1=B1/A0;b2=B2/A0;a1=A1/A0;a2=A2/A0;}
 public void HighPass(double f,double q){double w=2*Math.PI*f/48000,c=Math.Cos(w),al=Math.Sin(w)/(2*q);N((1+c)/2,-(1+c),(1+c)/2,1+al,-2*c,1-al);}
 public void LowPass(double f,double q){double w=2*Math.PI*f/48000,c=Math.Cos(w),al=Math.Sin(w)/(2*q);N((1-c)/2,1-c,(1-c)/2,1+al,-2*c,1-al);}
 public void Band(double f,double q){double w=2*Math.PI*f/48000,c=Math.Cos(w),al=Math.Sin(w)/(2*q);N(al,0,-al,1+al,-2*c,1-al);}
 public void Peak(double f,double db,double q){double A=Math.Pow(10,db/40),w=2*Math.PI*f/48000,c=Math.Cos(w),al=Math.Sin(w)/(2*q);N(1+al*A,-2*c,1-al*A,1+al/A,-2*c,1-al/A);}
 public void Shelf(double f,double db,bool high){double A=Math.Pow(10,db/40),w=2*Math.PI*f/48000,c=Math.Cos(w),s=high?-1:1,al=Math.Sin(w)/2*Math.Sqrt(2),t=2*Math.Sqrt(A)*al;
  N(A*((A+1)-s*(A-1)*c+t),s*2*A*((A-1)-s*(A+1)*c),A*((A+1)-s*(A-1)*c-t),(A+1)+s*(A-1)*c+t,-s*2*((A-1)+s*(A+1)*c),(A+1)+s*(A-1)*c-t);}
 // Voicemeeter's Q is not the textbook one. Measured from its own drawn curve: bells are half as sharp and widen with their height, and a pass filter ignores Q.
 public static double Sharp(Cell c,bool plain){return plain?c.Q:c.T==0?c.Q/2/Math.Pow(10,Math.Abs(c.G)/40):c.T<3?c.Q/2:.7071;}
 public void Of(Cell c0,bool plain=false){var c=c0.Copy();c.Q=(float)Math.Max(.02,Sharp(c0,plain));double f=Math.Min(c.F,23000),w=2*Math.PI*f/48000,k=Math.Cos(w),al=Math.Sin(w)/(2*c.Q);switch(c.T){case 1:N(1,-2*k,1,1+al,-2*k,1-al);break;case 2:Band(f,c.Q);break;case 3:LowPass(f,c.Q);break;case 4:HighPass(f,c.Q);break;
   case 5:case 6:{double A=Math.Pow(10,c.G/40),s=c.T==6?-1:1,t=2*Math.Sqrt(A)*Math.Sin(w)/(2*Math.Min(c.Q,1.5));N(A*((A+1)-s*(A-1)*k+t),s*2*A*((A-1)-s*(A+1)*k),A*((A+1)-s*(A-1)*k-t),(A+1)+s*(A-1)*k+t,-s*2*((A-1)+s*(A+1)*k),(A+1)+s*(A-1)*k-t);break;}default:Peak(f,c.G,c.Q);break;}}
 public double Db(double f){double w=2*Math.PI*f/48000,c1=Math.Cos(w),s1=Math.Sin(w),c2=Math.Cos(2*w),s2=Math.Sin(2*w);double nr=b0+b1*c1+b2*c2,ni=b1*s1+b2*s2,dr=1+a1*c1+a2*c2,di=a1*s1+a2*s2;return 10*Math.Log10((nr*nr+ni*ni)/(dr*dr+di*di)+1e-12);}
 public static void SetEq(Biquad[] q,Preset p){for(int i=0;i<Preset.Bands;i++){if(i==0)q[i].Shelf(p.Freq[i],p.Eq[i],false);else if(i==Preset.Bands-1)q[i].Shelf(p.Freq[i],p.Eq[i],true);else q[i].Peak(p.Freq[i],p.Eq[i],1.0);}}
}
// Removes steady background noise (fans, hum, hiss) by tracking its spectrum.
public class Denoise{
 const int N=512,H=256;readonly float[] inb=new float[N],ola=new float[N],outb=new float[H];readonly double[] re=new double[N],im=new double[N],win=new double[N],cs=new double[N/2],sn=new double[N/2];
 readonly double[] pow=new double[H+1],noise=new double[H+1],g=new double[H+1];int pos;long frames;public float Amount,Cut,Dry;readonly double[,] past=new double[8,H+1];readonly double[] tail=new double[H+1];int pp;public int Learn=-1;public readonly float[] Spectrum=new float[H+1];
 public Denoise(){for(int i=0;i<N;i++)win[i]=Math.Sin(Math.PI*(i+.5)/N);for(int i=0;i<N/2;i++){cs[i]=Math.Cos(2*Math.PI*i/N);sn[i]=Math.Sin(2*Math.PI*i/N);}for(int i=0;i<=H;i++)g[i]=1;}
 void Fft(bool inv){for(int i=1,j=0;i<N;i++){int b=N>>1;for(;(j&b)!=0;b>>=1)j^=b;j^=b;if(i<j){double t=re[i];re[i]=re[j];re[j]=t;t=im[i];im[i]=im[j];im[j]=t;}}
  for(int l=2;l<=N;l<<=1){int s=N/l,h=l/2;for(int i=0;i<N;i+=l)for(int k=0;k<h;k++){double wr=cs[k*s],wi=inv?sn[k*s]:-sn[k*s];int a=i+k,b=a+h;double tr=re[b]*wr-im[b]*wi,ti=re[b]*wi+im[b]*wr;re[b]=re[a]-tr;im[b]=im[a]-ti;re[a]+=tr;im[a]+=ti;}}}
 public float Do(float x){float y=outb[pos];inb[H+pos]=x;if(++pos==H){pos=0;Frame();}return y;}
 void Frame(){for(int i=0;i<N;i++){re[i]=inb[i]*win[i];im[i]=0;}Fft(false);double floor=Math.Pow(10,-(6+24*Amount)/20),over=1+(Learn<0?2.5:1.3)*Amount,all=0,kept=0;frames++;
  for(int k=0;k<=H;k++){double p=re[k]*re[k]+im[k]*im[k];pow[k]=.8*pow[k]+.2*p;
   if(Learn==1)noise[k]+=(Math.Min(pow[k],noise[k]*6+1e-9)-noise[k])*.05;else if(Learn==0){}else if(frames<12)noise[k]=Math.Max(noise[k],pow[k]);else if(pow[k]<noise[k])noise[k]=.85*noise[k]+.15*pow[k];else noise[k]*=1.0035;
   double want=1;if(Amount>=.01){/* neighbours move together: single tones that open and close on their own are what makes cleaned sound watery */int l=Math.Max(0,k-1),u=Math.Min(H,k+1);double pw=pow[k]*2+pow[l]+pow[u],nw=noise[k]*2+noise[l]+noise[u];want=Math.Max(floor,1-over*nw/(pw+1e-14));}
   // What is left of the sound from 40 ms ago is the room answering, not you.
   if(Dry>.01){tail[k]=.86*tail[k]+.14*past[pp,k];past[pp,k]=p;double room=1-Dry*1.5*tail[k]/(pow[k]+1e-14);want=Math.Min(want,Math.Max(1-.8*Dry,room));}g[k]+=(want-g[k])*(want>g[k]?.6:.25);all+=p;kept+=p*g[k]*g[k];Spectrum[k]=(float)(.75*Spectrum[k]+.25*Math.Sqrt(p)*2/H*g[k]);}
  pp=(pp+1)&7;
  Cut=(float)(.8*Cut+.2*Math.Min(40,10*Math.Log10((all+1e-12)/(kept+1e-12))));
  for(int k=0;k<=H;k++){re[k]*=g[k];im[k]*=g[k];if(k>0&&k<H){re[N-k]=re[k];im[N-k]=-im[k];}}Fft(true);
  for(int i=0;i<N;i++)ola[i]+=(float)(re[i]/N*win[i]);Array.Copy(ola,outb,H);Array.Copy(ola,H,ola,0,H);Array.Clear(ola,H,H);Array.Copy(inb,H,inb,0,H);}
}
// Moves the voice up or down by reading a short loop of it at another speed, with two overlapping read heads.
public class Pitcher{const int N=4096;const double L=1920;readonly float[] d=new float[N];int w;double ph;
 float At(double back){double q=w-back;while(q<0)q+=N;int i=(int)q;float f=(float)(q-i);return d[i&(N-1)]*(1-f)+d[(i+1)&(N-1)]*f;}
 public float Do(float x,double semis){w=(w+1)&(N-1);d[w]=x;ph+=(1-Math.Pow(2,semis/12))/L;ph-=Math.Floor(ph);double b=ph+.5;if(b>=1)b-=1;double s=Math.Sin(Math.PI*ph);s*=s;return (float)(At(2+ph*L)*s+At(2+b*L)*(1-s));}}
public class Room{static readonly int[] C={1214,1293,1390,1476,1548,1623,1695,1760},A={605,480,371,245};readonly float[][] c=C.Select(n=>new float[n]).ToArray(),a=A.Select(n=>new float[n]).ToArray();readonly int[] ci=new int[8],ai=new int[4];readonly float[] lp=new float[8];
 public float Do(float x,float amt){float o=0,fb=.72f+.2f*amt;for(int i=0;i<8;i++){float y=c[i][ci[i]];lp[i]+=(y-lp[i])*.65f;c[i][ci[i]]=x*.03f+lp[i]*fb+1e-18f;if(++ci[i]==C[i])ci[i]=0;o+=y;}for(int i=0;i<4;i++){float y=a[i][ai[i]];a[i][ai[i]]=o+y*.5f;if(++ai[i]==A[i])ai[i]=0;o=y-o;}return x*(1-.3f*amt)+o*amt*3;}}
public class Repeat{const int N=13440;readonly float[] d=new float[N];int i;float lp;public float Do(float x,float amt){float y=d[i];lp+=(y-lp)*.4f;d[i]=x+lp*(.25f+.4f*amt);if(++i==N)i=0;return x+y*amt*.7f;}}
// Holds the sound back a moment, so whatever opens the way for a word has already opened when its first letter gets there.
class Ahead{readonly float[] d;int k;public int Length{get{return d.Length;}}public Ahead(int n){d=new float[n];}public float Do(float x){float y=d[k];d[k]=x;if(++k==d.Length)k=0;return y;}}
public class VoiceChain{
 // 64 ms with AI noise cancellation, which has 48 ms of its own; 24 ms for the noise gate alone; nothing without them.
 Ahead front;static int Early(Preset q){return q.AiOn?3072:q.GateOn?1152:0;}
 /* Kept while another preset is on, so coming back sounds right at once. */Studio learned;Leveler riding;Soft soft;SideChain side;public SideChain Strip{get{return side;}}
 Pitcher pit;Room room;Repeat rep;Studio stu;Air air;Leveler lev;Spectral robot,ghost;Crush crush;Lag lag;Wobble wob;Clones clones;Back back;Person who;readonly Note note=new Note();public double Heard{get{return note.F;}}public double Tone{get{var x=stu;return x==null?0:x.Moved;}}public double Ride{get{var x=lev;return x==null?0:x.Db;}}
 public readonly Denoise Dn=new Denoise();readonly Biquad hp=new Biquad(),ss=new Biquad();readonly Biquad[] eq=Enumerable.Range(0,Preset.Bands).Select(i=>new Biquad()).ToArray();
 volatile Preset next;Preset p=new Preset();double gateEnv,gateG,ssEnv,cEnv,lim=1;int hold;public volatile bool GateOpen;public float Reduction,SCut;AiNoise ai;public float Voice{get{var a=ai;return a==null?0:a.Voice;}}public bool Talking{get{var a=ai;return a!=null&&a.Open;}}
 readonly Bell bell=new Bell(),end=new Bell(true);Terminal hall,bye;Back tail;int byeLeft;double byeGain,tailGain;Splice lower;
 public void Set(Preset x){next=x.Copy();} /* the mic was just turned on */public void Hello(){if(p.ChimeOn)bell.Ring();}
 static double A(double ms){return 1-Math.Exp(-1/(48.0*ms));}
 static readonly double aF=A(1),aR=A(120),gO=A(4),gC=A(90),sA=A(1),sR=A(40),cA=A(6),cR=A(140),lR=A(80);
 void Apply(){var n=next;if(n==null)return;next=null;if(back!=null&&!n.BackOn){tail=back;tail.Finish();tailGain=Math.Pow(10,p.Gain/20);back=null;}if(n.ChimeOn!=p.ChimeOn){if(n.ChimeOn){end.Stop();bell.Ring();}else{/* the key was let go: the hall closes the announcement while your own voice is already back */bell.Stop();end.Ring();bye=hall;byeLeft=Bell.Long+72000;byeGain=Math.Pow(10,p.Gain/20);}}if(n.ChimeOn){hall=hall??bye??new Terminal();bye=null;}else hall=null;lower=n.LowerOn?lower??new Splice():null;p=n.Copy();if(!p.NoiseOn)p.Noise=0;if(!p.GateOn)p.Gate=-80;if(!p.CompOn)p.Comp=0;if(!p.DeEssOn)p.DeEss=0;if(!p.EqOn)p.Eq=new float[Preset.Bands];pit=p.PitchOn?pit??new Pitcher():null;who=p.OtherOn?who??new Person():null;room=p.ReverbOn?room??new Room():null;rep=p.EchoOn?rep??new Repeat():null;stu=p.StudioOn?learned??(learned=new Studio()):null;if(stu!=null)stu.Amount=p.Studio;soft=p.StudioOn&&!p.Fun?soft??new Soft():null;air=p.AirOn?air??new Air():null;lev=p.LevelOn?riding??(riding=new Leveler()):null;robot=p.RobotOn?robot??new Spectral(false):null;ghost=p.GhostOn?ghost??new Spectral(true):null;crush=p.CrushOn?crush??new Crush():null;lag=p.LagOn?lag??new Lag():null;wob=p.WobbleOn?wob??new Wobble():null;clones=p.ClonesOn?clones??new Clones():null;back=p.BackOn?back??new Back():null;Dn.Dry=p.DryOn?p.Dry:0;if(!p.AiOn){ai=null;Dn.Learn=-1;}else{if(ai==null)ai=new AiNoise();ai.Amount=p.Ai;}int early=Early(p);if(early==0)front=null;else if(front==null||front.Length!=early)front=new Ahead(early);hp.HighPass(p.LowCut,.707);ss.HighPass(5200,.707);Biquad.SetEq(eq,p);if(p.Vm!=null&&p.Vm.Count()>0){var sd=side??new SideChain();sd.Set(p.Vm);side=sd;}else side=null;/* the voice detector only silences the pauses. What hisses under the words is learned in those pauses and taken out gently here */Dn.Amount=p.AiOn?Math.Max(p.Noise,.3f+.6f*p.Ai):p.Noise;}
 // Effects that come or go would click, so the old voice fades out over one block and the new one fades in over the next. Moving a slider doesn't fade.
 static int Parts(Preset q){int m=0,k=0;foreach(bool on in new[]{q.PitchOn,q.ReverbOn,q.EchoOn,q.StudioOn,q.AirOn,q.LevelOn,q.RobotOn,q.GhostOn,q.CrushOn,q.LagOn,q.WobbleOn,q.ClonesOn,q.BackOn,q.AiOn,q.WarmOn,q.OtherOn,q.ChimeOn,q.LowerOn,q.Vm!=null&&q.Vm.GateOn,q.Vm!=null&&q.Vm.CompOn,q.Vm!=null&&q.Vm.EqOn,q.Vm!=null&&q.Vm.ToneOn,q.Vm!=null&&q.Vm.ColorOn,q.Vm!=null&&q.Vm.PitchOn,q.Vm!=null&&q.Vm.LevelOn,Early(q)==1152}){if(on)m|=1<<k;k++;}return m;}
 bool ran,rise;
 public void Process(float[] b,int n){var nx=next;bool fall=nx!=null&&ran&&!rise&&Parts(nx)!=Parts(p);if(!fall)Apply();ran=true;Work(b,n);if(fall||rise){for(int i=0;i<n;i++){double u=(i+1)/(double)n,g=.5-.5*Math.Cos(Math.PI*u);b[i]*=(float)(fall?1-g:g);}}rise=fall;}
 void Work(float[] b,int n){
  double thr=Math.Pow(10,p.Gate/20),cT=-14-18*p.Comp,ratio=1+3*p.Comp,mk=Math.Pow(10,(7*p.Comp+p.Gain+(stu!=null?3:0))/20);double minG=1,minS=1;var net=ai;
  for(int i=0;i<n;i++){float x=hp.Do(b[i]);if(net!=null){x=net.Do(x);Dn.Learn=net.Open?0:1;}x=Dn.Do(x);float pass=net!=null?(float)net.Gain():1;
   /* the gate listens before the wait, the sound comes after it */double a=Math.Abs(x)*pass;if(front!=null)x=front.Do(x);x*=pass;gateEnv+=(a-gateEnv)*(a>gateEnv?aF:aR);if(gateEnv>thr)hold=9600+(front!=null?front.Length:0);else if(hold>0&&gateEnv<thr*.6)hold--;bool open=p.Gate<=-79||hold>0;gateG+=((open?1:.03)-gateG)*(open?gO:gC);x*=(float)gateG;bool talk=net!=null?net.Open&&gateEnv>.0015:gateEnv>Math.Max(thr*1.5,.002);if(side!=null)x=side.Do(x);if(air!=null)x=air.Do(x,p.Air);if(stu!=null)x=stu.Do(x,talk);
   for(int k=0;k<Preset.Bands;k++)x=eq[k].Do(x);if(soft!=null)x=soft.Do(x);
   if(p.DeEss>.01f){float h=ss.Do(x);double ha=Math.Abs(h);ssEnv+=(ha-ssEnv)*(ha>ssEnv?sA:sR);double t=.06*(1.2-p.DeEss),q=ssEnv>t?Math.Pow(t/ssEnv,p.DeEss):1;x-=(float)(h*(1-q));if(q<minS)minS=q;}
   if(lev!=null)x=lev.Do(x,p.Level,talk);
   double c=Math.Abs(x);cEnv+=(c-cEnv)*(c>cEnv?cA:cR);double g=1;if(p.Comp>.01f){double db=20*Math.Log10(cEnv+1e-9);if(db>cT)g=Math.Pow(10,-(db-cT)*(1-1/ratio)/20);}if(g<minG)minG=g;
   x*=(float)g;if(p.WarmOn){double dr=1+p.Warm*7;x=(float)(Math.Tanh(x*dr+.12*p.Warm)-Math.Tanh(.12*p.Warm))/(float)Math.Pow(dr,.72);}note.Do(x);if(who!=null)x=who.Do(x,p.Other,note.F);if(lower!=null)x=lower.Do(x,Math.Pow(2,p.Lower/12));if(pit!=null)x=pit.Do(x,p.Pitch);if(robot!=null)x=robot.Do(x,p.Robot);if(ghost!=null)x=ghost.Do(x,p.Ghost);if(clones!=null)x=clones.Do(x,p.Clones);if(wob!=null)x=wob.Do(x,p.Wobble);if(back!=null)x=back.Do(x,p.Back);if(crush!=null)x=crush.Do(x,p.Crush);if(lag!=null)x=lag.Do(x,p.Lag);if(rep!=null)x=rep.Do(x,p.Echo);if(room!=null)x=room.Do(x,p.Reverb);if(hall!=null)x=hall.Do(x+(float)(bell.Next(talk)+end.Next(false)));
   double y=x*mk;if(tail!=null){y+=tail.Do(0,0)*tailGain;if(tail.Done)tail=null;}if(bye!=null){y+=bye.Do((float)(bell.Next(false)+end.Next(false)))*byeGain*Math.Min(1,byeLeft/24000.0);if(--byeLeft<=0)bye=null;}double pk=Math.Abs(y)*lim;if(pk>.89)lim=.89/Math.Abs(y);else lim+=(1-lim)*lR;y*=lim;b[i]=(float)Math.Max(-.89,Math.Min(.89,y));}
  GateOpen=hold>0||p.Gate<=-79;Reduction=(float)(-20*Math.Log10(minG));SCut=(float)(-20*Math.Log10(minS));}
}
// Hands audio between two devices whose clocks are never exactly equal.
public class Ring{
 // 16-point windowed sinc, 512 positions between samples. Straight-line blending dulled the treble by about 3 dB.
 const int Taps=16,Ph=512;static readonly float[] K=Kernel();
 static float[] Kernel(){var k=new float[(Ph+1)*Taps];for(int p=0;p<=Ph;p++){double f=p/(double)Ph,sum=0;for(int i=0;i<Taps;i++){double x=i-7-f,y=Math.Abs(x)<1e-9?1:Math.Sin(Math.PI*x)/(Math.PI*x),u=x/8.0,w=Math.Abs(u)>=1?0:.42+.5*Math.Cos(Math.PI*u)+.08*Math.Cos(2*Math.PI*u);k[p*Taps+i]=(float)(y*w);sum+=y*w;}for(int i=0;i<Taps;i++)k[p*Taps+i]/=(float)sum;}return k;}
 const int S=16384;readonly int ch;int Target;readonly int max;public int Held{get{return Target;}}readonly float[] d;long w;double r;bool primed;public int Drops;public double Step=1;/* The source said goodbye, so running dry is not a fault. */public volatile bool Ending;
 // If it ever runs dry it keeps a little more in reserve, up to "most" samples.
 public Ring(int channels=1,int target=1100,int most=0){ch=channels;Target=target;max=Math.Max(target,most);d=new float[S*ch];}
 public void Write(float[] b,int n){long p=w;for(int i=0;i<n;i++)for(int c=0;c<ch;c++)d[((p+i)&(S-1))*ch+c]=b[i*ch+c];Volatile.Write(ref w,p+n);}
 public void Read(float[] o,int n){long W=Volatile.Read(ref w);double fill=W-r;
  if(!primed){if(fill<Target){Array.Clear(o,0,n*ch);return;}r=W-Target;fill=Target;primed=true;}
  if(fill>6000){r=W-Target;fill=Target;Drops++;}
  double step=1+Math.Max(-.004,Math.Min(.004,(fill-Target)/Target*.004));Step=step;
  if(fill<n*step+10){Array.Clear(o,0,n*ch);primed=false;if(!Ending){Drops++;Target=Math.Min(max,Target+240);}return;}
  for(int i=0;i<n;i++){long k=(long)r;double z=(r-k)*Ph;int q=(int)z*Taps;float f=(float)(z-(int)z);for(int c=0;c<ch;c++){float s=0;for(int j=0;j<Taps;j++)s+=d[((k-7+j)&(S-1))*ch+c]*(K[q+j]+(K[q+Taps+j]-K[q+j])*f);o[i*ch+c]=s;}r+=step;}}
}}
