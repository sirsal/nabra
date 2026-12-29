using System;using System.Collections.Generic;using System.Linq;using System.Threading;
namespace Nabra{
public class Preset{
 public string From,Name="Clean";public float LowCut=80,Noise=0.5f,Gate=-55,Comp=0.35f,DeEss=0.2f,Gain=0,Ai=.8f;public bool NoiseOn=true,AiOn,GateOn=true,CompOn=true,DeEssOn=true,EqOn=true,PitchOn,ReverbOn,EchoOn,WarmOn;
 public bool StudioOn,DryOn,AirOn,LevelOn,RobotOn,GhostOn,CrushOn,LagOn,WobbleOn,ClonesOn,BackOn,OtherOn,ChimeOn;public float Other=210,Studio=0.9f,Dry=0.6f,Air=0.5f,Level=0.8f,Robot=1f,Ghost=1f,Crush=0.6f,Lag=0.6f,Wobble=0.6f,Clones=0.8f,Back=0.4f;public bool Fun;
 public float Pitch=-3,Reverb=.3f,Echo=.3f,Warm=.4f;public List<string> Rows;
 public const int Bands=9;static readonly float[] five={110,300,1200,3600,9000};public float[] Freq=Spread(five);public float[] Eq=new float[Bands];
 // Older presets have five equalizer points. Four flat ones join them in the widest gaps, so the sound stays exactly the same.
 static float[] Spread(float[] f){var l=f.ToList();while(l.Count<Bands){int k=0;for(int i=1;i<l.Count-1;i++)if(l[i+1]/l[i]>l[k+1]/l[k])k=i;l.Insert(k+1,(float)Math.Sqrt(l[k]*l[k+1]));}return l.ToArray();}
 Preset Widen(){if(Eq!=null&&Eq.Length==5){if(Freq==null||Freq.Length!=5)Freq=five;var f=Freq.Select(x=>Settings.In(x,45,16000,1000)).OrderBy(x=>x).ToArray();var w=Spread(f);var e=new float[Bands];for(int i=0;i<5;i++)e[Array.IndexOf(w,f[i])]=Eq[i];Freq=w;Eq=e;}return this;}
 public void Fix(){var d=new Preset();Name=(Name??"").Trim();if(Name.Length>48)Name=Name.Substring(0,48);LowCut=Settings.In(LowCut,20,400,80);Noise=Settings.In(Noise,0,1,.5f);Gate=Settings.In(Gate,-80,-25,-55);Comp=Settings.In(Comp,0,1,.35f);DeEss=Settings.In(DeEss,0,1,.2f);Gain=Settings.In(Gain,-12,18,0);Ai=Settings.In(Ai,0,1,.8f);Pitch=Settings.In(Pitch,-12,12,0);Reverb=Settings.In(Reverb,0,1,.3f);Echo=Settings.In(Echo,0,1,.3f);Warm=Settings.In(Warm,0,1,.4f);Studio=Settings.In(Studio,0,1,0.9f);Dry=Settings.In(Dry,0,1,0.6f);Air=Settings.In(Air,0,1,0.5f);Level=Settings.In(Level,0,1,0.8f);Robot=Settings.In(Robot,0,1,1f);Ghost=Settings.In(Ghost,0,1,1f);Crush=Settings.In(Crush,0,1,0.6f);Lag=Settings.In(Lag,0,1,0.6f);Wobble=Settings.In(Wobble,0,1,0.6f);Clones=Settings.In(Clones,0,1,0.8f);Back=Settings.In(Back,0,1,0.4f);Other=Settings.In(Other,80,350,210);if(Rows!=null)Rows=Rows.Where(x=>x!=null&&x.Length<20).Distinct().Take(30).ToList();
  Widen();if(Freq==null||Freq.Length!=Bands)Freq=d.Freq;if(Eq==null||Eq.Length!=Bands)Eq=d.Eq;for(int i=0;i<Bands;i++){Freq[i]=Settings.In(Freq[i],45,16000,d.Freq[i]);Eq[i]=Settings.In(Eq[i],-12,12,0);}}
 public Preset Copy(){var p=(Preset)MemberwiseClone();p.Freq=(float[])Freq.Clone();p.Eq=(float[])Eq.Clone();if(Rows!=null)p.Rows=Rows.ToList();return p;}
 // The same voice trick on top of your own noise cleaning, so holding a key never lets the fan or keyboard back in.
 public Preset Over(Preset own){var p=Copy();if(!p.AiOn&&own.AiOn){p.AiOn=true;p.Ai=own.Ai;p.NoiseOn=own.NoiseOn;p.Noise=own.Noise;p.GateOn=own.GateOn;p.Gate=own.Gate;}return p;}
 Preset With(Action<Preset> a){a(this);return this;}
 Preset WithAi(float a){AiOn=true;Ai=a;return this;}
 static Preset M(string n,float lc,float ns,float gt,float cp,float ds,float g,params float[] eq){return new Preset{Name=n,LowCut=lc,Noise=ns,Gate=gt,Comp=cp,DeEss=ds,Gain=g,Eq=eq,Freq=five,NoiseOn=false,GateOn=false,CompOn=false,DeEssOn=false};}
 // A preset switches on at most five things: AI noise cancellation, the equalizer, auto volume and gain, plus the one that makes it special.
 // The rest is only set to a good amount, ready for whoever switches it on.
 Preset Pro(float studio,float dry,float air,float level,float warm=0){Studio=studio;if(dry>0)Dry=dry;if(air>0)Air=air;LevelOn=true;Level=level;if(warm>0)Warm=warm;return this;}
 // Where the five equalizer bands sit.
 Preset At(params float[] f){Freq=f;return this;}
 Preset Joke(Action<Preset> a){Fun=AiOn=true;a(this);return this;}
 // Voices that were too alike and left; a key bound to one now plays its closest relative.
 public static readonly Dictionary<string,string> Gone=new Dictionary<string,string>{{"Rich","Velvet"},{"Low podcast","Podcast"},{"Gaming","Streamer"},{"Commentator","Streamer"},{"Big hall","Singer"},{"Drive-thru","Airport"},{"Phone call","Airport"},{"Radio","Broadcast"},{"Smooth","Cozy"},{"Vintage","Cozy"},{"Noisy room","Desk mic"},{"Keyboard killer","Desk mic"},{"Late night","Storytelling"},{"ASMR","Storytelling"},{"Villain","Demon"},{"Giant","Demon"},{"Ghost","Demon"},{"Old man","Demon"},{"Chipmunk","Robot"},{"Alien","Robot"},{"Mosquito","Robot"},{"Broken mic","Bad internet"},{"Clones","Airport"},{"Underwater","Airport"},{"Drunk","Backwards"}};
 // These only got a new name or a better version, so whoever had one on is moved over. For the others the sound you had stays.
 public static readonly string[] Moved={"Rich","Low podcast","Gaming","Big hall"};
 // Still here for people who already use them, but no longer offered.
 public static bool Listed(Preset p){return p.Name!="Man"&&p.Name!="Woman"&&p.Name!="Child"&&p.Name!="Movie trailer"&&p.Name!="Headset rescue";}
 public static Preset[] BuiltIn(){return new[]{
  M("Studio",70,.5f,-60,.5f,.35f,-0.5f, 1,-1,0,1,1.5f).WithAi(.8f).Pro(1,.5f,.45f,.8f,.15f).With(p=>p.StudioOn=true),
  M("Velvet",55,.5f,-60,.6f,.4f,0, 6,5,-4,-7,6).At(110,280,1000,3300,10500).WithAi(.8f).Pro(.9f,.5f,.25f,.8f,.5f).With(p=>p.WarmOn=true),
  M("Podcast",75,.5f,-60,.8f,.4f,2, 8,-1,-5,2,-5).At(110,330,800,2700,8500).WithAi(.9f).Pro(.9f,.6f,.15f,.9f,.25f).With(p=>p.CompOn=true),
  M("Deep",45,.5f,-60,.65f,.35f,-1, 10,6,-4,-6,-7).At(120,220,900,2400,7000).WithAi(.7f).Pro(.9f,.5f,.15f,.8f,.3f),
  M("Low and crisp",40,.5f,-60,.5f,.4f,-1, 7,-2,-9,6,7).At(100,280,850,3600,8000).WithAi(.8f).Pro(.9f,.5f,.25f,.8f),
  M("Boom arm",50,.45f,-62,.6f,.4f,1, 10,5,-9,-1,-7).At(170,380,950,2600,8000).WithAi(.8f).Pro(.6f,.5f,.1f,.75f,.12f).With(p=>p.DryOn=true),
  M("Desk mic",110,.65f,-58,.55f,.35f,0, -4,2,3,1,-4).At(150,430,1100,2400,8000).WithAi(.9f).Pro(.8f,.85f,.2f,.8f).With(p=>{p.ReverbOn=true;p.Reverb=.09f;}),
  M("Streamer",95,.55f,-60,1,.45f,5, -1,-7,2,9,7).At(120,320,1300,3800,9500).WithAi(.9f).Pro(1,.6f,.4f,1,.12f).With(p=>p.CompOn=true),
  M("Clear",150,.5f,-60,.45f,.45f,1, -9,-7,2,6,4).At(140,300,1300,3000,8000).WithAi(.8f).Pro(1,.6f,.6f,.75f),
  M("Cozy",60,.55f,-62,.55f,.5f,-0.5f, 4,6,0,-7,-10).At(110,260,900,3000,6000).WithAi(.7f).Pro(.85f,.6f,.1f,.8f,.28f).With(p=>p.WarmOn=true),
  M("Natural",70,.35f,-62,.2f,.1f,3, 2,0,-1.5f,1,3).At(150,400,900,3000,10000).Pro(.5f,0,.2f,.5f).With(p=>p.NoiseOn=true),
  M("Broadcast",100,.5f,-60,1,.5f,3, 4,-3,-4,10,-9).At(190,450,850,2500,8500).WithAi(.9f).Pro(.9f,.6f,.2f,1,.6f).With(p=>p.CompOn=p.WarmOn=true),
  M("Storytelling",55,.5f,-64,.5f,.45f,1, 2,4,2,-8,5).At(130,480,1200,2900,9000).WithAi(.7f).Pro(.85f,.5f,.3f,.7f,.2f).With(p=>{p.ReverbOn=true;p.Reverb=.16f;}),
  // The three oldest pranks keep the sound people know: do not touch Demon, Bad internet or Backwards.
  M("Singer",95,.45f,-62,.5f,.4f,0, 0,-4,-1,3,6).At(120,300,1000,3200,8500).WithAi(.7f).Pro(.8f,.4f,.6f,.7f,.12f).With(p=>{p.Fun=p.ReverbOn=true;p.Reverb=.45f;}),
  M("Headset rescue",70,.6f,-60,.6f,.45f,1, 6,1,-5,-1,5).At(130,240,950,2600,7500).WithAi(.9f).Pro(1,.4f,.9f,.85f,.3f).With(p=>p.AirOn=true),
  M("Movie trailer",45,.5f,-60,.75f,.3f,1, 5,1,-1,1,.5f).WithAi(.8f).Pro(.9f,.5f,.35f,.9f,.45f).With(p=>{p.PitchOn=true;p.Pitch=-2.2f;}),
  M("Man",60,.5f,-60,.55f,.45f,0.5f, 2,0,0,1,0).WithAi(.8f).Pro(.8f,.5f,.2f,.85f,.12f).With(p=>{p.OtherOn=true;p.Other=105;}),
  M("Woman",120,.5f,-60,.55f,.45f,0.5f, -2,0,0,1,1).WithAi(.8f).Pro(.8f,.5f,.3f,.85f).With(p=>{p.OtherOn=true;p.Other=210;}),
  M("Child",170,.5f,-60,.55f,.45f,1, -4,-1,1,1,-1).WithAi(.8f).Pro(.8f,.5f,.2f,.85f).With(p=>{p.OtherOn=true;p.Other=300;}),
  M("Demon",45,.5f,-54,.7f,.1f,2, 6,0,-1,1,0).Joke(p=>{p.PitchOn=p.ReverbOn=p.LevelOn=true;p.EqOn=false;p.Pitch=-8;p.Reverb=.35f;}),
  M("Airport",260,.5f,-54,.6f,.3f,-2, -10,0,6,3,-10).At(200,450,1500,2600,6000).Joke(p=>{p.ChimeOn=p.ReverbOn=p.WarmOn=p.LevelOn=true;p.Reverb=.5f;p.Warm=.35f;}),
  M("Robot",110,.5f,-54,.5f,.2f,2, -2,0,2,4,2).Joke(p=>p.RobotOn=p.LevelOn=true),
  M("Bad internet",90,.5f,-56,.6f,.2f,1, 0,0,2,0,-6).Joke(p=>{p.LagOn=p.CrushOn=p.LevelOn=true;p.EqOn=false;p.Lag=.85f;p.Crush=.06f;}),
  M("Backwards",80,.5f,-56,.5f,.2f,1, 0,0,0,1,1).Joke(p=>{p.BackOn=p.LevelOn=true;p.Back=.4f;})}.Select(p=>p.Widen()).ToArray();}}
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
   double want=Amount<.01?1:Math.Max(floor,1-over*noise[k]/(pow[k]+1e-14));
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
public class VoiceChain{
 /* Kept while another preset is on, so coming back sounds right at once. */Studio learned;Leveler riding;
 Pitcher pit;Room room;Repeat rep;Studio stu;Air air;Leveler lev;Spectral robot,ghost;Crush crush;Lag lag;Wobble wob;Clones clones;Back back;Person who;readonly Note note=new Note();public double Heard{get{return note.F;}}public double Tone{get{var x=stu;return x==null?0:x.Moved;}}public double Ride{get{var x=lev;return x==null?0:x.Db;}}
 public readonly Denoise Dn=new Denoise();readonly Biquad hp=new Biquad(),ss=new Biquad();readonly Biquad[] eq=Enumerable.Range(0,Preset.Bands).Select(i=>new Biquad()).ToArray();
 volatile Preset next;Preset p=new Preset();double gateEnv,gateG,ssEnv,cEnv,lim=1;int hold;public volatile bool GateOpen;public float Reduction,SCut;AiNoise ai;public float Voice{get{var a=ai;return a==null?0:a.Voice;}}public bool Talking{get{var a=ai;return a!=null&&a.Open;}}
 readonly Bell bell=new Bell();
 public void Set(Preset x){next=x.Copy();} /* the mic was just turned on */public void Hello(){if(p.ChimeOn)bell.Ring(true);}
 static double A(double ms){return 1-Math.Exp(-1/(48.0*ms));}
 static readonly double aF=A(1),aR=A(120),gO=A(4),gC=A(90),sA=A(1),sR=A(40),cA=A(6),cR=A(140),lR=A(80);
 void Apply(){var n=next;if(n==null)return;next=null;if(n.ChimeOn!=p.ChimeOn)bell.Ring(n.ChimeOn);p=n.Copy();if(!p.NoiseOn)p.Noise=0;if(!p.GateOn)p.Gate=-80;if(!p.CompOn)p.Comp=0;if(!p.DeEssOn)p.DeEss=0;if(!p.EqOn)p.Eq=new float[Preset.Bands];pit=p.PitchOn?pit??new Pitcher():null;who=p.OtherOn?who??new Person():null;room=p.ReverbOn?room??new Room():null;rep=p.EchoOn?rep??new Repeat():null;stu=p.StudioOn?learned??(learned=new Studio()):null;if(stu!=null)stu.Amount=p.Studio;air=p.AirOn?air??new Air():null;lev=p.LevelOn?riding??(riding=new Leveler()):null;robot=p.RobotOn?robot??new Spectral(false):null;ghost=p.GhostOn?ghost??new Spectral(true):null;crush=p.CrushOn?crush??new Crush():null;lag=p.LagOn?lag??new Lag():null;wob=p.WobbleOn?wob??new Wobble():null;clones=p.ClonesOn?clones??new Clones():null;back=p.BackOn?back??new Back():null;Dn.Dry=p.DryOn?p.Dry:0;if(!p.AiOn){ai=null;Dn.Learn=-1;}else{if(ai==null)ai=new AiNoise();ai.Amount=p.Ai;}hp.HighPass(p.LowCut,.707);ss.HighPass(5200,.707);Biquad.SetEq(eq,p);Dn.Amount=p.Noise;}
 // Effects that come or go would click, so the old voice fades out over one block and the new one fades in over the next. Moving a slider doesn't fade.
 static int Parts(Preset q){int m=0,k=0;foreach(bool on in new[]{q.PitchOn,q.ReverbOn,q.EchoOn,q.StudioOn,q.AirOn,q.LevelOn,q.RobotOn,q.GhostOn,q.CrushOn,q.LagOn,q.WobbleOn,q.ClonesOn,q.BackOn,q.AiOn,q.WarmOn,q.OtherOn}){if(on)m|=1<<k;k++;}return m;}
 bool ran,rise;
 public void Process(float[] b,int n){var nx=next;bool fall=nx!=null&&ran&&!rise&&Parts(nx)!=Parts(p);if(!fall)Apply();ran=true;Work(b,n);if(fall||rise){for(int i=0;i<n;i++){double u=(i+1)/(double)n,g=.5-.5*Math.Cos(Math.PI*u);b[i]*=(float)(fall?1-g:g);}}rise=fall;}
 void Work(float[] b,int n){
  double thr=Math.Pow(10,p.Gate/20),cT=-14-18*p.Comp,ratio=1+3*p.Comp,mk=Math.Pow(10,(7*p.Comp+p.Gain)/20);double minG=1,minS=1;var net=ai;
  for(int i=0;i<n;i++){float x=hp.Do(b[i]);if(net!=null){x=net.Do(x);Dn.Learn=net.Open?0:1;}x=Dn.Do(x);if(net!=null)x*=(float)net.Gain();
   double a=Math.Abs(x);gateEnv+=(a-gateEnv)*(a>gateEnv?aF:aR);if(gateEnv>thr)hold=9600;else if(hold>0&&gateEnv<thr*.6)hold--;bool open=p.Gate<=-79||hold>0;gateG+=((open?1:.03)-gateG)*(open?gO:gC);x*=(float)gateG;bool talk=net!=null?net.Open&&gateEnv>.0015:gateEnv>Math.Max(thr*1.5,.002);if(air!=null)x=air.Do(x,p.Air);if(stu!=null)x=stu.Do(x,talk);
   for(int k=0;k<Preset.Bands;k++)x=eq[k].Do(x);
   if(p.DeEss>.01f){float h=ss.Do(x);double ha=Math.Abs(h);ssEnv+=(ha-ssEnv)*(ha>ssEnv?sA:sR);double t=.06*(1.2-p.DeEss),q=ssEnv>t?Math.Pow(t/ssEnv,p.DeEss):1;x-=(float)(h*(1-q));if(q<minS)minS=q;}
   if(lev!=null)x=lev.Do(x,p.Level,talk);
   double c=Math.Abs(x);cEnv+=(c-cEnv)*(c>cEnv?cA:cR);double g=1;if(p.Comp>.01f){double db=20*Math.Log10(cEnv+1e-9);if(db>cT)g=Math.Pow(10,-(db-cT)*(1-1/ratio)/20);}if(g<minG)minG=g;
   x*=(float)g;if(p.WarmOn){double dr=1+p.Warm*7;x=(float)(Math.Tanh(x*dr+.12*p.Warm)-Math.Tanh(.12*p.Warm))/(float)Math.Pow(dr,.72);}note.Do(x);if(who!=null)x=who.Do(x,p.Other,note.F);if(pit!=null)x=pit.Do(x,p.Pitch);if(robot!=null)x=robot.Do(x,p.Robot);if(ghost!=null)x=ghost.Do(x,p.Ghost);if(clones!=null)x=clones.Do(x,p.Clones);if(wob!=null)x=wob.Do(x,p.Wobble);if(back!=null)x=back.Do(x,p.Back);if(crush!=null)x=crush.Do(x,p.Crush);if(lag!=null)x=lag.Do(x,p.Lag);if(rep!=null)x=rep.Do(x,p.Echo);if(room!=null)x=room.Do(x,p.Reverb);
   double y=x*mk+bell.Next(),pk=Math.Abs(y)*lim;if(pk>.89)lim=.89/Math.Abs(y);else lim+=(1-lim)*lR;y*=lim;b[i]=(float)Math.Max(-.89,Math.Min(.89,y));}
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
