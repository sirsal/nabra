using System;using System.Linq;
namespace Nabra{
class Fft{readonly int n;readonly double[] c,s;public Fft(int size){n=size;c=new double[n/2];s=new double[n/2];for(int i=0;i<n/2;i++){c[i]=Math.Cos(2*Math.PI*i/n);s[i]=Math.Sin(2*Math.PI*i/n);}}
 public void Go(double[] re,double[] im,bool inv){for(int i=1,j=0;i<n;i++){int b=n>>1;for(;(j&b)!=0;b>>=1)j^=b;j^=b;if(i<j){double t=re[i];re[i]=re[j];re[j]=t;t=im[i];im[i]=im[j];im[j]=t;}}
  for(int l=2;l<=n;l<<=1){int q=n/l,h=l/2;for(int i=0;i<n;i+=l)for(int k=0;k<h;k++){double wr=c[k*q],wi=inv?s[k*q]:-s[k*q];int a=i+k,b=a+h;double tr=re[b]*wr-im[b]*wi,ti=re[b]*wi+im[b]*wr;re[b]=re[a]-tr;im[b]=im[a]-ti;re[a]+=tr;im[a]+=ti;}}}}
// Listens to how your mic colours your voice and bends it towards the balance of a well recorded broadcast voice.
// Puts back a part of the voice the mic never picked up. A folded wave holds the notes that belong below and above it, so what comes back is your own voice, in tune.
// It measures what is there first and only adds what is missing: a good mic gets nothing.
public class Fill{readonly Biquad a=new Biquad(),b=new Biquad(),c=new Biquad(),d=new Biquad(),e=new Biquad(),f=new Biquad(),g=new Biquad(),k=new Biquad();readonly double want,most;double src,have,made,add;double es,eh,em;public double Db{get{return 10*Math.Log10((eh+add*add*em+1e-14)/(eh+1e-14));}}
 // from..to is where it listens, lo..hi is what it rebuilds, want is how loud that part should be against the part it listens to.
 public Fill(double from,double to,double lo,double hi,double wantDb,double mostDb){a.HighPass(from,.707);b.LowPass(to,.707);c.HighPass(lo,.707);d.HighPass(lo,.707);e.LowPass(hi,.707);f.HighPass(lo,.6);k.HighPass(lo,.9);g.LowPass(hi,.6);want=Math.Pow(10,wantDb/10);most=Math.Pow(10,mostDb/20);}
 public float Do(float x,float amt){float s=b.Do(a.Do(x)),y=e.Do(d.Do(c.Do(Math.Abs(s)))),h=g.Do(k.Do(f.Do(x)));src+=s*s;have+=h*h;made+=y*y;return y*(float)add*amt;}
 public void Step(bool talk){if(talk){const double q=.08;es+=(src-es)*q;eh+=(have-eh)*q;em+=(made-em)*q;double miss=Math.Max(0,es*want-eh),to=Math.Min(most,Math.Sqrt(miss/(em+1e-12)));add+=(to-add)*.1;}src=have=made=0;}}
public class Studio{
 public static readonly double[] F={90,160,280,450,750,1200,2000,3200,5000,7500,11000};public static readonly double[] Want={-5,0,-2.2,-3.2,-6,-8,-9.5,-10,-11,-12.5,-14.5};static readonly double[] Up={6,8,8,8,8,9,10,12,12,12,12},/* words live from 2 kHz up: hardly ever turned down */Down={12,12,12,12,12,8,4,4,5,6,6};const int B=11;
 readonly Biquad[] eq=new Biquad[B],bp=new Biquad[B],bq=new Biquad[B];readonly double[] acc=new double[B],lv=new double[B],ns=new double[B];public readonly double[] G=new double[B];int n,heard;public float Amount=1;public double Moved;readonly Fill /* rebuilt sound is never as clean as real sound, so it only comes in where a mic really has nothing */low=new Fill(240,1100,85,215,-8,9),mid=new Fill(1300,3000,3300,6200,-13,4),top=new Fill(2300,5600,6800,13000,-20,4);double pow,avg,trim=.7,to=.7;int loud;public double Trim{get{return 20*Math.Log10(trim);}}public string Added{get{return low.Db.ToString("0.0")+" "+mid.Db.ToString("0.0")+" "+top.Db.ToString("0.0");}}
 public Studio(){for(int i=0;i<B;i++){eq[i]=new Biquad();bp[i]=new Biquad();bp[i].Band(F[i],1.4);/* up high the voice below must not leak into the measurement */if(i>5){bq[i]=new Biquad();bq[i].HighPass(F[i]*.72,.9);}}}
 public float Do(float x,bool voice){trim+=(to-trim)*.0004;x*=(float)trim;for(int i=0;i<B;i++)x=eq[i].Do(x);float dry=x;pow+=x*x/(trim*trim);for(int i=0;i<B;i++){float y=bp[i].Do(x);if(i>5)y=bq[i].Do(y);acc[i]+=y*y;}if(!voice)quiet++;x+=low.Do(dry,Amount)+mid.Do(dry,Amount)+top.Do(dry,Amount);if(++n==2400){bool talk=quiet<600;Step(talk);low.Step(talk);mid.Step(talk);top.Step(talk);Knob(talk);n=quiet=0;}return x;}int quiet;bool steady;
 // The gain knob on the mic, set once by ear: every mic arrives at a similar strength, so every preset behaves the same. It goes most of the way, never all of it: a mic turned up without limit is loud, hissy and tiring. Too loud is noticed quickly, too quiet only slowly.
 void Knob(bool talk){double p=pow/2400;pow=0;if(!talk||p<2e-8)return;if(p<avg*.03)return;loud++;avg+=(p-avg)*Math.Max(p>avg?.02:.006,1.0/loud);if(loud>5)to=Math.Max(.3,Math.Min(8,Math.Pow(.1/Math.Sqrt(avg),.85)));}
 void Step(bool talk){double all=0;for(int i=0;i<B;i++){acc[i]/=2400;all+=acc[i];}
  // Learns only from real speech: loud enough, and with the voice detector agreeing.
  bool full=quiet==0&&steady;steady=quiet==0;if(full){for(int i=0;i<B;i++){double raw=acc[i]/(Math.Pow(10,G[i]/10)*trim*trim);ns[i]=ns[i]==0||raw<ns[i]?raw:Math.Min(raw,ns[i]*1.015);}}
  if(talk&&all>1e-6){heard++;double k=Math.Max(.03,1.0/heard),off=0,w=0;for(int i=0;i<B;i++){lv[i]+=(acc[i]-lv[i])*k;/* by energy, so a few sharp S sounds don't make the whole voice look bright */}for(int i=1;i<9;i++){off+=10*Math.Log10(lv[i]+1e-12)-Want[i];w++;}off/=w;
   if(heard>4){double sum=0;for(int i=0;i<B;i++){double miss=Want[i]+off-10*Math.Log10(lv[i]+1e-12);double g=G[i]+Math.Max(-1.2,Math.Min(1.2,miss*.12));g=Math.Max(-Down[i]*Amount,Math.Min(Up[i]*Amount,g));/* A voice comes and goes with every syllable, hiss never does. Where there is only hiss, push it down and let the rebuilt part take its place. */if(i>5){double alive=10*Math.Log10(lv[i]/(ns[i]*Math.Pow(10,G[i]/10)*trim*trim+1e-14)+1e-14),max=(alive-11)*1.6;if(g>max)g=G[i]+Math.Max(-1,Math.Max(-14*Amount,Math.Min(max,g))-G[i]);}G[i]=g;}for(int i=1;i<9;i++)sum+=G[i];for(int i=0;i<B;i++)G[i]-=sum/8*.2;double m=0;for(int i=0;i<B;i++){m=Math.Max(m,Math.Abs(G[i]));eq[i].Peak(F[i],G[i],1.25);}Moved=m;}}
  Array.Clear(acc,0,B);}
}
// Takes the sting out of a voice. It listens to four sharp places and only presses one down in the moment it sticks out, so the voice stays bright but never hurts.
public class Soft{static readonly double[] F={2700,3900,5600,8000},Most={.46,.42,.38,.33};readonly Biquad[] b=new Biquad[4];readonly double[] e=new double[4];double all;static readonly double up=1-Math.Exp(-1/(48.0*15)),down=1-Math.Exp(-1/(48.0*150)),on=1-Math.Exp(-1/(48.0*1.5)),off=1-Math.Exp(-1/(48.0*45));
 public Soft(){for(int i=0;i<4;i++){b[i]=new Biquad();b[i].Band(F[i],1.5);}}
 public float Do(float x){double a=Math.Abs(x);all+=(a-all)*(a>all?up:down);double y=x;for(int i=0;i<4;i++){double v=b[i].Do(x),m=Math.Abs(v);e[i]+=(m-e[i])*(m>e[i]?on:off);double t=all*Most[i]+1e-5;if(e[i]>t)y-=v*(1-Math.Max(.45,Math.Pow(t/e[i],.6)));}return (float)y;}}
// Rebuilds the sparkle that cheap mics lose, from the detail just below it.
public class Air{readonly Biquad a=new Biquad(),b=new Biquad(),c=new Biquad(),d=new Biquad();public Air(){a.HighPass(3200,.707);d.LowPass(8500,.707);b.HighPass(6800,.707);c.HighPass(6800,.707);r.HighPass(8500,.9);}public float Do(float x,float amt){float h=d.Do(a.Do(x));h=h>0?h:h*.15f;/* a mic that already has these highs doesn't need made-up ones */real+=(Math.Abs(r.Do(x))-real)*slow;near+=(Math.Abs(h)-near)*slow;double miss=Math.Max(0,1-real/(near*.9+1e-7));return x+c.Do(b.Do(h))*amt*(float)(1.9*miss);}double real,near;static readonly double slow=1-Math.Exp(-1/(48.0*250));readonly Biquad r=new Biquad();}
// Rides the volume the way a sound engineer does: slowly, and only while you talk.
public class Leveler{double p,g=1;public double Db{get{return 20*Math.Log10(g);}}static readonly double k=1-Math.Exp(-1/(48.0*350));
 public float Do(float x,float amt,bool voice){if(voice){p+=(x*x-p)*k;double r=Math.Sqrt(p);if(r>.0008){double w=Math.Pow(.11/r,amt);w=Math.Max(.25,Math.Min(16,w));g+=(w-g)*(w>g?.000035:.00022);}}return (float)(x*g);}}

// ---- Comedy ----
// Robot: every note of your voice becomes the same note. Ghost: no note at all, only breath.
public class Spectral{const int N=1024,H=512;static readonly Fft fft=new Fft(N);readonly float[] i0=new float[N],o0=new float[N],ob=new float[H];readonly double[] re=new double[N],im=new double[N];static readonly double[] w=Enumerable.Range(0,N).Select(i=>Math.Sin(Math.PI*(i+.5)/N)).ToArray();readonly bool ghost;readonly Random r=new Random(5);int p;
 public Spectral(bool g){ghost=g;}public float Do(float x,float amt){float y=ob[p],dry=i0[p];i0[H+p]=x;if(++p==H){p=0;Frame();}return dry*(1-amt)+y*amt;}
 void Frame(){for(int i=0;i<N;i++){re[i]=i0[i]*w[i];im[i]=0;}lock(fft)fft.Go(re,im,false);for(int k=0;k<=N/2;k++){double m=Math.Sqrt(re[k]*re[k]+im[k]*im[k]);if(ghost){double a=r.NextDouble()*6.2832;re[k]=m*Math.Cos(a)*1.4;im[k]=k==0||k==N/2?0:m*Math.Sin(a)*1.4;}else{re[k]=(k&1)==0?m:-m;im[k]=0;}if(k>0&&k<N/2){re[N-k]=re[k];im[N-k]=-im[k];}}
  lock(fft)fft.Go(re,im,true);for(int i=0;i<N;i++)o0[i]+=(float)(re[i]/N*w[i]);Array.Copy(o0,ob,H);Array.Copy(o0,H,o0,0,H);Array.Clear(o0,H,H);Array.Copy(i0,H,i0,0,H);}}
// Broken mic: too few steps, too few samples, and a loose cable.
public class Crush{float held;double ph;int crack;readonly Random r=new Random(3);public float Do(float x,float amt){ph+=1/(1+amt*13);if(ph>=1){ph-=1;double q=Math.Pow(2,8-5*amt);held=(float)(Math.Round(Math.Tanh(x*(2+amt*9))*q)/q)*.5f;}if(crack>0){crack--;return held*(float)(r.NextDouble()*1.6-.8);}if(r.NextDouble()<amt*.00004)crack=1500+r.Next(5000);return held;}}
// Bad internet: words freeze, repeat and vanish.
public class Lag{const int N=16384;readonly float[] d=new float[N];int w,mode,left,len,at,start,calm=9600;readonly Random r=new Random();float f=1;public float Do(float x,float amt){d[w]=x;w=(w+1)&(N-1);if(mode==0){if(--calm<=0){double z=r.NextDouble();mode=z<.6?1:2;len=2400+r.Next(4800);left=mode==1?len*(2+r.Next(4)):4800+r.Next(14400);start=(w-len+N)&(N-1);at=0;snap();calm=(int)((.35+r.NextDouble()*2.4*(1.15-amt))*48000);}return x;}
  left--;if(left<=0)mode=0;if(mode==2){f+=(0-f)*.01f;return x*f;}f=1;float e=Math.Min(1,Math.Min(at,len-at)/90f),y=c[at]*e;if(++at>=len)at=0;return y;}readonly float[] c=new float[7300];void snap(){for(int i=0;i<len;i++)c[i]=d[(start+i)&(N-1)];}}
// Drunk or underwater: the speed of your voice sways.
public class Wobble{const int N=8192;readonly float[] d=new float[N];int w;double p;float lp;public float Do(float x,float amt){d[w]=x;p+=2*Math.PI*(1.1+amt*2.2)/48000;double back=40+(Math.Sin(p)*.6+Math.Sin(p*.37)*.4+1)*amt*620,q=w-back;while(q<0)q+=N;int i=(int)q;float f=(float)(q-i),y=d[i]*(1-f)+d[(i+1)&(N-1)]*f;w=(w+1)&(N-1);return y;}}
// Clones: you, and three more of you.
public class Clones{readonly Pitcher a=new Pitcher(),b=new Pitcher(),c=new Pitcher();readonly float[] d=new float[4096];int w;public float Do(float x,float amt){d[w]=x;float y=a.Do(d[(w-900)&4095],-4.2)+b.Do(d[(w-1900)&4095],3.6)+c.Do(d[(w-3100)&4095],-.6);w=(w+1)&4095;return (x+y*amt)/(1+amt*.8f);}}
// Backwards: it listens until you pause, then plays exactly what you said once, last sound first. A word on its own comes out as that word reversed.
// Someone who never pauses is cut at the quietest moment, never in the middle of a loud sound. What you say meanwhile waits its turn.
public class Back{const int N=1<<20;readonly float[] d=new float[N];readonly System.Collections.Generic.Queue<long[]> todo=new System.Collections.Generic.Queue<long[]>();long w,from=-1,loud,at,start,stop;double e,top=.02;bool play,closing;public bool Done{get{return closing&&!play&&todo.Count==0&&from<0;}}
 /* the key was let go: what is already said still gets played */public void Finish(){closing=true;}
 void Cut(long end){if(end-from>1900)todo.Enqueue(new[]{from,end});}
 public float Do(float x,float amt){if(closing)x=0;d[w&(N-1)]=x;double a=Math.Abs(x);e+=(a-e)*(a>e?.02:.0016);top=Math.Max(e,top*.9999985);bool on=e>Math.Max(.0025,top*.05);
  if(on){if(from<0)from=Math.Max(0,Math.Max(w-1900,loud+1));loud=w;}
  if(from>=0){long most=(long)(48000*(1.2+amt*4.8));if(w-loud>8600){Cut(loud);from=-1;}
   else if(w-from>=most){long best=w;double low=1e9;for(long k=w-most*2/5;k<w-480;k+=240){double s=0;for(int i=0;i<480;i+=4){double v=d[(k+i)&(N-1)];s+=v*v;}if(s<low){low=s;best=k+240;}}Cut(best);from=best;}}
  w++;if(!play&&todo.Count>0){var t=todo.Dequeue();start=t[0];stop=at=t[1];play=true;}if(!play)return 0;
  float y=d[at&(N-1)]*Math.Min(1,Math.Min(stop-at,at-start)/240f);if(--at<start)play=false;return y;}}
// Airport: the two-note call, high then low, that every traveller knows. It goes through the same loudspeaker as the voice.
// Three notes going up open the announcement, the same three coming down close it.
public class Bell{static readonly double[] notes={523.25,659.25,783.99};public const int Gap=20000,Long=100000;readonly bool down;int t=int.MaxValue;double duck=1;bool off;public Bell(bool down=false){this.down=down;}public bool On{get{return t<Long;}}public void Ring(){t=0;duck=1;off=false;}public void Stop(){off=true;}
 public double Next(bool talk){if(t>=Long)return 0;double y=0;for(int k=0;k<3;k++){int n=t-k*Gap;if(n<0)break;double s=n/48000.0,w=2*Math.PI*notes[down?2-k:k]*s;y+=Math.Min(1,n/900.0)*(Math.Sin(w)*Math.Exp(-2.4*s)+.28*Math.Sin(2*w)*Math.Exp(-3.6*s)+.12*Math.Sin(3*w)*Math.Exp(-5*s));}
  duck+=((off?0:talk&&t>2*Gap+4000?.35:1)-duck)*(off?.0015:.0002);t++;return y*.24*duck*Math.Min(1,(Long-t)/9600.0);}}
// The announcement itself: a microphone on a desk, an amplifier that keeps every word equally loud, a horn loudspeaker in the ceiling, and the big hall under it.
// The hall steps back while you speak and rings out when you stop, so the words stay easy to follow.
public class Terminal{const int N=16384;static readonly int[] at={530,1130,4700,8300,12900};static readonly float[] how={.42f,.3f,.2f,.16f,.12f};readonly float[] d=new float[N];int w;double agc,env,top=.02;readonly Room big=new Room();
 readonly Biquad h1=new Biquad(),h2=new Biquad(),box=new Biquad(),horn=new Biquad(),bite=new Biquad(),l1=new Biquad(),l2=new Biquad(),dark=new Biquad(),thin=new Biquad();
 public Terminal(){h1.HighPass(380,.8);h2.HighPass(300,.7);box.Peak(620,-4,1);horn.Peak(1550,6,1.3);bite.Peak(2900,6,1.6);l1.LowPass(4300,.8);l2.LowPass(4800,.7);dark.LowPass(2300,.6);thin.HighPass(300,.7);}
 public float Do(float x){float y=h2.Do(h1.Do(x));double a=Math.Abs(y);agc+=(a-agc)*(a>agc?.006:.00012);if(agc>.006)y*=(float)Math.Pow(.12/Math.Max(agc,.012),.7);
  y=bite.Do(horn.Do(box.Do(y)));y=(float)(Math.Tanh(y*3+.15)-.1488850336)*.36f;y=l2.Do(l1.Do(y));
  a=Math.Abs(y);env+=(a-env)*(a>env?.01:.00016);if(env>top)top=env;else top+=(.004-top)*.000004;float quiet=(float)(1-Math.Min(1,env/(top*.4)));
  d[w]=y;float two=y;for(int i=0;i<2;i++)two+=d[(w-at[i])&(N-1)]*how[i];float far=0;for(int i=2;i<5;i++)far+=d[(w-at[i])&(N-1)]*how[i];w=(w+1)&(N-1);float s=thin.Do(dark.Do(y+far*2)),r=big.Do(s,1)-s*.7f;return two*.8f+far*(.35f+.5f*quiet)+r*(.1f+.2f*quiet);}}
// ---- Another person ----
// Finds the note you speak at. It always listens, so holding a key sounds right from the first word.
public class Note{readonly float[] d=new float[400],q=new float[400];readonly double[] r=new double[130],h=new double[150];int w,n,t,i,have;double a,b,s;public double F=130;
 public void Do(float x){a+=(x-a)*.12;b+=(a-b)*.12;s+=b;if(++n<6)return;d[w]=(float)(s/6);w=(w+1)%400;n=0;s=0;if(++t<160)return;t=0;double e=0;for(int k=0;k<400;k++){q[k]=d[(w+k)%400];e+=q[k]*q[k];}if(e/400<2e-6)return;
  double top=0;for(int l=16;l<126;l++){double c=0,m=1e-12;for(int k=0;k<270;k++){c+=q[k]*q[k+l];m+=q[k]*q[k]+q[k+l]*q[k+l];}r[l]=2*c/m;}for(int l=18;l<124;l++)if(r[l]>r[l-1]&&r[l]>=r[l+1]&&r[l]>top)top=r[l];if(top<.72)return;
  for(int l=18;l<124;l++)if(r[l]>r[l-1]&&r[l]>=r[l+1]&&r[l]>top*.9){double u=r[l-1],v=r[l+1];h[i]=8000/(l+.5*(u-v)/(u-2*r[l]+v-1e-12));i=(i+1)%150;if(have<150)have++;break;}
  if(have>7){var o=new double[have];Array.Copy(h,o,have);Array.Sort(o);F=o[have/2];}}}
// Changes the note by reading faster or slower, and jumps by whole waves of the voice so the joins can't be heard.
public class Splice{const int N=8192;readonly float[] d=new float[N];int w,f;double b=900,o;
 float At(double back){double p=w-back+N;int i=(int)Math.Floor(p);float t=(float)(p-i),x0=d[(i-1)&(N-1)],x1=d[i&(N-1)],x2=d[(i+1)&(N-1)],x3=d[(i+2)&(N-1)];return x1+.5f*t*(x2-x0+t*(2*x0-5*x1+4*x2-x3+t*(3*(x1-x2)+x3-x0)));}
 double Like(int a,int c){double z=0,m=1e-9,n=1e-9;for(int i=0;i<400;i+=5){double x=d[(w-a+i+N)&(N-1)],y=d[(w-c+i+N)&(N-1)];z+=x*y;m+=x*x;n+=y*y;}return z/Math.Sqrt(m*n);}
 public float Do(float x,double r){w=(w+1)&(N-1);d[w]=x;b+=1-r;if(f>0){o+=1-r;f--;}
  else if((r>1&&b<700)||(r<1&&b>2300)){int g=r>1?1:-1,c=(int)b,k=200;double v=-2;for(int l=200;l<1500;l+=4){double q=Like(c,c+g*l)-l*2e-5;if(q>v){v=q;k=l;}}int m=k;for(int l=m-3;l<m+4;l++){double q=Like(c,c+g*l)-l*2e-5;if(q>v){v=q;k=l;}}o=b;b+=g*k;f=200;}
  float y=At(b);if(f==0)return y;float u=(float)(.5-.5*Math.Cos(Math.PI*(1-f/200.0)));return y*u+At(o)*(1-u);}}
// The mouth and throat: keeps the words, moves the size of the head they come from.
public class Mouth{const int N=1024,H=512;static readonly Fft fft=new Fft(N);static readonly double[] w=Enumerable.Range(0,N).Select(i=>Math.Sin(Math.PI*(i+.5)/N)).ToArray();readonly float[] i0=new float[N],o0=new float[N],ob=new float[H];readonly double[] re=new double[N],im=new double[N],e=new double[N],z=new double[N],g=new double[H+1];int p;public double K=1,Cut=110;
 public float Do(float x){float y=ob[p];i0[H+p]=x;if(++p==H){p=0;Frame();}return y;}
 void Frame(){for(int i=0;i<N;i++){re[i]=i0[i]*w[i];im[i]=0;}fft.Go(re,im,false);Shape();for(int k=1;k<H;k++){re[N-k]=re[k];im[N-k]=-im[k];}fft.Go(re,im,true);for(int i=0;i<N;i++)o0[i]+=(float)(re[i]/N*w[i]);Array.Copy(o0,ob,H);Array.Copy(o0,H,o0,0,H);Array.Clear(o0,H,H);Array.Copy(i0,H,i0,0,H);}
 void Shape(){double a=0,b=1e-12;for(int i=0;i<=H;i++){double q=re[i]*re[i]+im[i]*im[i];a+=q;e[i]=.5*Math.Log(q+1e-9);if(i>0&&i<H)e[N-i]=e[i];}if(a<1e-3)return;Array.Clear(z,0,N);fft.Go(e,z,true);
  for(int i=0;i<N;i++){int q=Math.Min(i,N-i);e[i]*=q<Cut?(.5+.5*Math.Cos(Math.PI*q/Cut*.8))/N:0;z[i]=0;}fft.Go(e,z,false);
  for(int i=0;i<=H;i++){double q=Math.Min(511.9,i*K);int j=(int)q;g[i]=Math.Exp(Math.Max(-2.5,Math.Min(2.3,e[j]+(e[j+1]-e[j])*(q-j)-e[i])));b+=(re[i]*re[i]+im[i]*im[i])*g[i]*g[i];}double n=Math.Min(2,Math.Sqrt(a/b));for(int i=0;i<=H;i++){re[i]*=g[i]*n;im[i]*=g[i]*n;}}}
public class Person{readonly Splice s=new Splice();readonly Mouth m=new Mouth();readonly Biquad lp=new Biquad();bool ready;int n;double p,r=1;
 public float Do(float x,double to,double f){if(n--<=0){n=479;double t=12*Math.Log(to/f,2);t=to<150?Math.Max(-13,Math.Min(-1.5,t)):Math.Max(2,Math.Min(19,t));p=ready?p+(t-p)*.06:t;ready=true;r=Math.Pow(2,p/12);m.K=Math.Pow(2,(p-(to>250?Math.Max(4.6,p*.3):p*.27))/12);m.Cut=Math.Min(110,.42*48000/to);lp.LowPass(Math.Min(18000,21000/r),.707);}return m.Do(s.Do(lp.Do(x),r));}}
}
