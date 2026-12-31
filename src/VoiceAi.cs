using System;using System.IO;using System.Reflection;
namespace Nabra{
// Small neural network that tells a human voice from any other sound. Runs on this PC only.
// Model: Silero VAD v6, MIT licence (see THIRD-PARTY.txt).
public class VoiceNet{
 readonly float[][] W=new float[4][],B=new float[4][];static readonly int[] I={129,128,64,64},O={128,64,64,128},St={1,2,2,1};readonly float[] lw,lr,lb,dw,db;
 readonly float[] ctx=new float[64],x=new float[640],h=new float[128],c=new float[128],gate=new float[512];readonly double[] win=new double[256],re=new double[256],im=new double[256],cs=new double[128],sn=new double[128];readonly float[][] buf={new float[4*129],new float[4*128],new float[2*64],new float[64],new float[128]};
 static float[] R(BinaryReader r,int n){float s=r.ReadSingle();var a=new float[n];for(int i=0;i<n;i++)a[i]=r.ReadInt16()*s;return a;}
 public VoiceNet(){using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("voice.bin"))using(var r=new BinaryReader(s)){for(int i=0;i<4;i++){W[i]=R(r,O[i]*3*I[i]);B[i]=R(r,O[i]);}lw=R(r,512*128);lr=R(r,512*128);lb=R(r,1024);dw=R(r,128);db=R(r,1);}
  for(int i=0;i<256;i++)win[i]=.5-.5*Math.Cos(2*Math.PI*i/256);for(int i=0;i<128;i++){cs[i]=Math.Cos(2*Math.PI*i/256);sn[i]=Math.Sin(2*Math.PI*i/256);}}
 void Fft(){const int N=256;for(int i=1,j=0;i<N;i++){int b=N>>1;for(;(j&b)!=0;b>>=1)j^=b;j^=b;if(i<j){double t=re[i];re[i]=re[j];re[j]=t;}}
  for(int l=2;l<=N;l<<=1){int s=N/l,hf=l/2;for(int i=0;i<N;i+=l)for(int k=0;k<hf;k++){double wr=cs[k*s],wi=-sn[k*s];int a=i+k,b=a+hf;double tr=re[b]*wr-im[b]*wi,ti=re[b]*wi+im[b]*wr;re[b]=re[a]-tr;im[b]=im[a]-ti;re[a]+=tr;im[a]+=ti;}}}
 static double Sig(double v){return 1/(1+Math.Exp(-v));}
 // Takes 512 samples at 16 kHz (32 ms), returns how sure it is that someone is talking, 0 to 1.
 public float Run(float[] s){Array.Copy(ctx,x,64);Array.Copy(s,0,x,64,512);for(int i=0;i<64;i++){x[576+i]=x[574-i];ctx[i]=s[448+i];}
  var a=buf[0];for(int t=0;t<4;t++){for(int i=0;i<256;i++){re[i]=x[t*128+i]*win[i];im[i]=0;}Fft();for(int k=0;k<129;k++)a[t*129+k]=(float)Math.Sqrt(re[k]*re[k]+im[k]*im[k]);}
  int T=4;for(int l=0;l<4;l++){int ni=I[l],no=O[l],n2=(T-1)/St[l]+1;var src=buf[l];var dst=buf[l+1];var w=W[l];for(int t=0;t<n2;t++)for(int o=0;o<no;o++){float v=B[l][o];for(int k=0;k<3;k++){int q=t*St[l]+k-1;if(q<0||q>=T)continue;int wi=(o*3+k)*ni,si=q*ni;for(int i=0;i<ni;i++)v+=w[wi+i]*src[si+i];}dst[t*no+o]=v>0?v:0;}T=n2;}
  var e=buf[4];for(int g=0;g<512;g++){float v=lb[g]+lb[512+g];int wi=g*128;for(int i=0;i<128;i++)v+=lw[wi+i]*e[i]+lr[wi+i]*h[i];gate[g]=v;}
  double y=db[0];for(int i=0;i<128;i++){c[i]=(float)(Sig(gate[256+i])*c[i]+Sig(gate[i])*Math.Tanh(gate[384+i]));h[i]=(float)(Sig(gate[128+i])*Math.Tanh(c[i]));if(h[i]>0)y+=dw[i]*h[i];}return (float)Sig(y);}
}
// Holds the sound back 48 ms so the network can decide first, then lets only the voice through.
public class AiNoise{
 const int Late=2304;readonly VoiceNet net=new VoiceNet();readonly float[] delay=new float[Late],fir=new float[48],hist=new float[48],chunk=new float[512];int dp,hp,ph,n,hold;double g=1;public float Amount,Voice;public bool Open=true;
 public AiNoise(){double s=0;for(int i=0;i<48;i++){double x=i-23.5,w=.42-.5*Math.Cos(2*Math.PI*(i+.5)/48)+.08*Math.Cos(4*Math.PI*(i+.5)/48);fir[i]=(float)(Math.Sin(Math.PI*x*.31)/(Math.PI*x)*w);s+=fir[i];}for(int i=0;i<48;i++)fir[i]/=(float)s;}
 static readonly double up=1-Math.Exp(-1/(48.0*4)),down=1-Math.Exp(-1/(48.0*60));
 public float Do(float x){hist[hp]=x;hp=hp==47?0:hp+1;if(++ph==3){ph=0;float v=0;for(int i=0,j=hp;i<48;i++){v+=fir[i]*hist[j];if(++j==48)j=0;}chunk[n]=v;if(++n==512){n=0;Decide();}}float y=delay[dp];delay[dp]=x;dp=dp==Late-1?0:dp+1;return y;}
 void Decide(){Voice=net.Run(chunk);if(Voice>.35f+.2f*Amount)hold=11;else if(hold>0&&Voice<.25f)hold--;Open=hold>0;}
 public double Gain(){double want=Open?1:Math.Pow(10,-(12+38*Amount)/20);g+=(want-g)*(want>g?up:down);return g;}
}
}
