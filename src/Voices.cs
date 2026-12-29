using System;using System.Linq;
namespace Nabra{
class Fft{readonly int n;readonly double[] c,s;public Fft(int size){n=size;c=new double[n/2];s=new double[n/2];for(int i=0;i<n/2;i++){c[i]=Math.Cos(2*Math.PI*i/n);s[i]=Math.Sin(2*Math.PI*i/n);}}
 public void Go(double[] re,double[] im,bool inv){for(int i=1,j=0;i<n;i++){int b=n>>1;for(;(j&b)!=0;b>>=1)j^=b;j^=b;if(i<j){double t=re[i];re[i]=re[j];re[j]=t;t=im[i];im[i]=im[j];im[j]=t;}}
  for(int l=2;l<=n;l<<=1){int q=n/l,h=l/2;for(int i=0;i<n;i+=l)for(int k=0;k<h;k++){double wr=c[k*q],wi=inv?s[k*q]:-s[k*q];int a=i+k,b=a+h;double tr=re[b]*wr-im[b]*wi,ti=re[b]*wi+im[b]*wr;re[b]=re[a]-tr;im[b]=im[a]-ti;re[a]+=tr;im[a]+=ti;}}}}
// Listens to how your mic colours your voice and bends it towards the balance of a well recorded broadcast voice.
public class Studio{
 public static readonly double[] F={90,160,280,450,750,1200,2000,3200,5000,7500,11000};static readonly double[] Want={-5,0,-2.2,-3.2,-6,-8,-9.5,-10,-11,-12.5,-14.5},Up={6,8,8,8,8,9,10,12,12,12,12};const int B=11;
 readonly Biquad[] eq=new Biquad[B],bp=new Biquad[B];readonly double[] acc=new double[B],lv=new double[B],ns=new double[B];public readonly double[] G=new double[B];int n,heard;public float Amount=1;public double Moved;
 public Studio(){for(int i=0;i<B;i++){eq[i]=new Biquad();bp[i]=new Biquad();bp[i].Band(F[i],1.4);}}
 public float Do(float x,bool voice){for(int i=0;i<B;i++)x=eq[i].Do(x);for(int i=0;i<B;i++){double y=bp[i].Do(x);acc[i]+=y*y;}if(!voice)quiet++;if(++n==2400){Step(quiet<600);n=quiet=0;}return x;}int quiet;
 void Step(bool talk){double all=0;for(int i=0;i<B;i++){acc[i]/=2400;all+=acc[i];}
  // Learns only from real speech: loud enough, and with the voice detector agreeing.
  if(talk&&all>1e-6){heard++;double k=Math.Max(.03,1.0/heard),off=0,w=0;for(int i=0;i<B;i++){lv[i]+=(acc[i]/all-lv[i])*k;}for(int i=1;i<9;i++){off+=10*Math.Log10(lv[i]+1e-9)-Want[i];w++;}off/=w;
   if(heard>4){double sum=0;for(int i=0;i<B;i++){double miss=Want[i]+off-10*Math.Log10(lv[i]+1e-9);double g=G[i]+Math.Max(-1.2,Math.Min(1.2,miss*.12));g=Math.Max(-12*Amount,Math.Min(Up[i]*Amount,g));/* nothing but hiss up there: do not pull it up */if(g>3&&lv[i]<ns[i]*3)g=G[i]*.9;G[i]=g;}for(int i=1;i<9;i++)sum+=G[i];for(int i=0;i<B;i++)G[i]-=sum/8*.2;double m=0;for(int i=0;i<B;i++){m=Math.Max(m,Math.Abs(G[i]));eq[i].Peak(F[i],G[i],1.25);}Moved=m;}}
  else if(all<1e-6&&all>1e-12)for(int i=0;i<B;i++)ns[i]+=(acc[i]/1e-3-ns[i])*.05;
  Array.Clear(acc,0,B);}
}
// Rebuilds the sparkle that cheap mics lose, from the detail just below it.
public class Air{readonly Biquad a=new Biquad(),b=new Biquad(),c=new Biquad();public Air(){a.HighPass(3200,.707);b.HighPass(6800,.707);c.HighPass(6800,.707);}public float Do(float x,float amt){float h=a.Do(x);h=h>0?h:h*.15f;return x+c.Do(b.Do(h))*amt*2.6f;}}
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
// Backwards: every bit of what you say comes out reversed.
public class Back{const int N=40000;float[] a=new float[N],b=new float[N];int i,len=16000;public float Do(float x,float amt){a[i]=x;float e=Math.Min(1,Math.Min(i,len-1-i)/240f),y=b[len-1-i]*e;if(++i>=len){i=0;var t=a;a=b;b=t;int n=(int)(8000+amt*24000);if(n!=len){Array.Clear(b,0,N);len=n;}}return y;}}
// Airport: four notes going up before the announcement, and the same four coming down after it.
public class Bell{static readonly double[] notes={392,523.25,659.25,783.99};const int Gap=11500,Long=96000;int t=int.MaxValue;bool up;public void Ring(bool begin){up=begin;t=0;}
 public double Next(){if(t>=Long)return 0;double y=0;for(int k=0;k<4;k++){int n=t-k*Gap;if(n<0)break;double s=n/48000.0,w=2*Math.PI*notes[up?k:3-k]*s;y+=Math.Min(1,n/140.0)*(Math.Sin(w)*Math.Exp(-3.2*s)+.28*Math.Sin(2*w)*Math.Exp(-5*s)+.1*Math.Sin(4.02*w)*Math.Exp(-11*s));}t++;return y*.15*Math.Min(1,(Long-t)/4800.0);}}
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
