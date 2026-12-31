using System;using System.Collections.Generic;using System.Globalization;using System.IO;using System.IO.Compression;using System.Linq;using System.Text;using System.Text.RegularExpressions;using System.Web.Script.Serialization;
namespace Nabra{
// One point of the full equalizer. The kinds are numbered the way Voicemeeter numbers them in its own files.
public class Cell{public int T;public float F=1000,G,Q=1;public bool On=true;
 public static readonly string[] Kinds={"Bell","Notch","Band pass","Low pass","High pass","Low shelf","High shelf"};public bool Pulls{get{return T==0||T>4;}}
 public Cell Copy(){return (Cell)MemberwiseClone();}
 public void Fix(){if(T<0||T>6)T=0;F=Settings.In(F,20,20000,1000);G=Settings.In(G,-24,24,0);Q=Settings.In(Q,.1f,100,1);}}
// Everything a Voicemeeter mic strip can do, with the same numbers it shows.
public class Side{
 public bool GateOn,CompOn,EqOn,ToneOn,ColorOn,PitchOn,LevelOn;/* the points came from another program, with the textbook meaning of Q */public bool Plain;
 public float GateThr=-45,GateDamp=-60,GateSide=100,GateAtk=10,GateHold=200,GateRel=1250;
 public float CompIn,CompRatio=3,CompThr=-30,CompAtk=10,CompRel=50,CompKnee=.5f,CompOut;public bool CompAuto=true;
 public List<Cell> Cells=Six();public float Trim,Bass,Med,Treble,ColorX,ColorY,Wet=100,Pitch,Lo,Mid,Hi,Fader,Limit=12;
 public const int Most=32;
 public static List<Cell> Six(){return new[]{50f,200,800,2000,8000,12000}.Select(f=>new Cell{F=f,Q=3}).ToList();}
 public Side Copy(){var s=(Side)MemberwiseClone();s.Cells=Cells.Select(c=>c.Copy()).ToList();return s;}
 public int Count(){return new[]{GateOn,CompOn,EqOn,ToneOn,ColorOn,PitchOn,LevelOn}.Count(x=>x);}
 public void Fix(){Cells=(Cells??Six()).Where(c=>c!=null).Take(Most).ToList();foreach(var c in Cells)c.Fix();Func<float,float,float,float,float> n=Settings.In;
  GateThr=n(GateThr,-60,-10,-45);GateDamp=n(GateDamp,-60,-10,-60);GateSide=n(GateSide,100,4000,100);GateAtk=n(GateAtk,0,1000,10);GateHold=n(GateHold,0,5000,200);GateRel=n(GateRel,0,5000,1250);
  CompIn=n(CompIn,-24,24,0);CompRatio=n(CompRatio,1,8,3);CompThr=n(CompThr,-40,-3,-30);CompAtk=n(CompAtk,0,200,10);CompRel=n(CompRel,0,5000,50);CompKnee=n(CompKnee,0,1,.5f);CompOut=n(CompOut,-24,24,0);
  Trim=n(Trim,-24,24,0);Bass=n(Bass,-12,12,0);Med=n(Med,-12,12,0);Treble=n(Treble,-12,12,0);ColorX=n(ColorX,-.5f,.5f,0);ColorY=n(ColorY,-.5f,.5f,0);Wet=n(Wet,-100,100,100);Pitch=n(Pitch,-12,12,0);Lo=n(Lo,-12,12,0);Mid=n(Mid,-12,12,0);Hi=n(Hi,-12,12,0);Fader=n(Fader,-60,12,0);Limit=n(Limit,-40,12,12);}
}
// Moves the shape of the voice (the mouth, not the note) up or down, with its own amount for low, middle and high.
public class Shape{const int N=1024,H=256;readonly float[] inb=new float[N],ola=new float[N],o=new float[H];readonly double[] re=new double[N],im=new double[N],w=new double[N],cs=new double[N/2],sn=new double[N/2],env=new double[N/2+1],run=new double[N/2+2];int pos;public float Lo,Mid,Hi;
 public Shape(){for(int i=0;i<N;i++)w[i]=Math.Sin(Math.PI*(i+.5)/N);for(int i=0;i<N/2;i++){cs[i]=Math.Cos(2*Math.PI*i/N);sn[i]=Math.Sin(2*Math.PI*i/N);}}
 void Fft(bool inv){for(int i=1,j=0;i<N;i++){int b=N>>1;for(;(j&b)!=0;b>>=1)j^=b;j^=b;if(i<j){double t=re[i];re[i]=re[j];re[j]=t;t=im[i];im[i]=im[j];im[j]=t;}}
  for(int l=2;l<=N;l<<=1){int s=N/l,h=l/2;for(int i=0;i<N;i+=l)for(int k=0;k<h;k++){double wr=cs[k*s],wi=inv?sn[k*s]:-sn[k*s];int a=i+k,b=a+h;double tr=re[b]*wr-im[b]*wi,ti=re[b]*wi+im[b]*wr;re[b]=re[a]-tr;im[b]=im[a]-ti;re[a]+=tr;im[a]+=ti;}}}
 public float Do(float x){float y=o[pos];inb[N-H+pos]=x;if(++pos==H){pos=0;Frame();}return y;}
 void Frame(){for(int i=0;i<N;i++){re[i]=inb[i]*w[i];im[i]=0;}Fft(false);int M=N/2;run[0]=0;for(int k=0;k<=M;k++)run[k+1]=run[k]+re[k]*re[k]+im[k]*im[k];
  // The outline: energy averaged over about 340 Hz, wide enough to hide the single notes.
  for(int k=0;k<=M;k++){int a=Math.Max(0,k-4),b=Math.Min(M,k+4);env[k]=(run[b+1]-run[a])/(b-a+1)+1e-9;}
  for(int k=1;k<M;k++){double f=k*48000.0/N,s=f<700?Lo:f<1400?Lo+(Mid-Lo)*(f-700)/700:f<2800?Mid:f<4200?Mid+(Hi-Mid)*(f-2800)/1400:Hi,q=k/Math.Pow(2,s/12);int i=(int)Math.Min(M-1,q);double e=env[i]+(env[i+1]-env[i])*Math.Min(1,q-i),g=Math.Max(.05,Math.Min(6,Math.Sqrt(e/env[k])));re[k]*=g;im[k]*=g;re[N-k]=re[k];im[N-k]=-im[k];}
  Fft(true);for(int i=0;i<N;i++)ola[i]+=(float)(re[i]/N*w[i]*.5);Array.Copy(ola,o,H);Array.Copy(ola,H,ola,0,N-H);Array.Clear(ola,N-H,H);Array.Copy(inb,H,inb,0,N-H);}
}
// The strip itself: gate, compressor, tone, voice, equalizer, level. A part that is off does nothing at all.
public class SideChain{Side s=new Side();Biquad[] q=new Biquad[0];readonly Biquad sc=new Biquad(),b1=new Biquad(),b2=new Biquad(),b3=new Biquad(),c1=new Biquad(),c2=new Biquad(),c3=new Biquad();Room room;Pitcher pit;Shape mouth;double ge,gg=1,ce,lim=1,aA,aR,cA,cR,thr,damp,ci,mk,wet,lev,top;int hold;
 public bool Open=true;public float Cut;
 static double A(double ms){return ms<.02?1:1-Math.Exp(-1/(48.0*ms));}static double P(double db){return Math.Pow(10,db/20);}
 public void Set(Side n){s=n.Copy();var on=s.Cells.Where(c=>c.On).ToArray();if(q.Length!=on.Length)q=on.Select(c=>new Biquad()).ToArray();for(int i=0;i<on.Length;i++)q[i].Of(on[i],s.Plain);
  sc.Band(s.GateSide,.92);/* one and a half octaves */thr=P(s.GateThr);damp=s.GateDamp<=-59.9?0:P(s.GateDamp);aA=A(s.GateAtk/3);aR=A(s.GateRel/3);
  ci=P(s.CompIn);cA=A(s.CompAtk);cR=A(s.CompRel);mk=P(s.CompOut+(s.CompAuto?-s.CompThr*(1-1/s.CompRatio)/2:0));
  b1.Shelf(200,s.Bass,false);b2.Peak(1000,s.Med,.7);b3.Shelf(4000,s.Treble,true);double x=s.ColorX*2,y=s.ColorY*2;c1.Shelf(250,-8*x,false);c2.Peak(1200,y<0?6*y:0,.6);c3.Shelf(3500,8*x,true);
  room=s.ColorOn&&s.ColorY>.01f?room??new Room():null;pit=s.PitchOn&&Math.Abs(s.Pitch)>.01?pit??new Pitcher():null;mouth=s.PitchOn&&(Math.Abs(s.Lo)>.01||Math.Abs(s.Mid)>.01||Math.Abs(s.Hi)>.01)?mouth??new Shape():null;if(mouth!=null){mouth.Lo=s.Lo;mouth.Mid=s.Mid;mouth.Hi=s.Hi;}wet=(s.Wet+100)/200;lev=P(s.Fader);top=P(s.Limit);}
 public float Do(float x){
  if(s.GateOn){double d=Math.Abs(s.GateSide<=100.5?x:sc.Do(x)*1.4f);ge+=(d-ge)*(d>ge?.02:.0004);if(ge>thr)hold=(int)(s.GateHold*48)+1;else if(hold>0)hold--;Open=hold>0;gg+=((Open?1:damp)-gg)*(Open?aA:aR);x*=(float)gg;}
  if(s.CompOn){x*=(float)ci;double d=Math.Abs(x);ce+=(d-ce)*(d>ce?cA:cR);double o=20*Math.Log10(ce+1e-9)-s.CompThr,w=12*s.CompKnee,r;if(o<=-w/2)r=0;else if(o<w/2)r=(o+w/2)*(o+w/2)/(2*w);else r=o;r*=1-1/s.CompRatio;Cut=(float)r;x*=(float)(P(-r)*mk);}
  if(s.ToneOn)x=b3.Do(b2.Do(b1.Do(x)));
  if(s.ColorOn){x=c3.Do(c2.Do(c1.Do(x)));if(room!=null)x=room.Do(x,s.ColorY*.35f);}
  if(pit!=null||mouth!=null){float v=x;if(pit!=null)v=pit.Do(v,s.Pitch);if(mouth!=null)v=mouth.Do(v);x=(float)(v*wet+x*(1-wet));}
  if(s.EqOn){for(int i=0;i<q.Length;i++)x=q[i].Do(x);if(s.Trim!=0)x*=(float)P(s.Trim);}
  if(s.LevelOn){x*=(float)lev;if(s.Limit<11.95f){double p=Math.Abs(x)*lim;if(p>top)lim=top/Math.Abs(x);else lim+=(1-lim)*.00026;x*=(float)lim;}}
  return x;}
}
// Reads the settings somebody sends you: a Voicemeeter file, Equalizer APO, a Nabra code, or plain "100 Hz +3 dB" lines.
public class Taken{public Preset P;public string Name,Kind;/* parts found, and things that could only be done roughly */public List<string> Parts=new List<string>(),Near=new List<string>();}
public static class Import{
 const RegexOptions I=RegexOptions.IgnoreCase|RegexOptions.CultureInvariant;const string Num=@"([+\-\u2212\u2013]?\d+(?:[.,]\d+)?)";
 static bool N(string s,out float v){v=0;return s!=null&&float.TryParse(s.Trim().Replace('\u2212','-').Replace('\u2013','-').Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out v)&&!float.IsNaN(v)&&!float.IsInfinity(v);}
 class Tag{public string Name,In;public int InIndex=1;public Dictionary<string,string> A;public float this[string k,float def]{get{string s;float v;return A.TryGetValue(k,out s)&&N(s,out v)?v:def;}}public bool Has(string k){return A.ContainsKey(k);}}
 // Only ever looks at tags and their values: nothing inside a file can make Nabra open or fetch anything.
 static List<Tag> Tags(string x){var l=new List<Tag>();string sec="";int si=1;foreach(Match m in Regex.Matches(x,@"<(/?)([A-Za-z_][\w.]*)((?:\s+[\w:]+\s*=\s*(?:'[^']*'|""[^""]*""))*)\s*(/?)>")){var t=new Tag{Name=m.Groups[2].Value,A=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase)};if(m.Groups[1].Length>0){if(t.Name==sec)sec="";continue;}
   foreach(Match a in Regex.Matches(m.Groups[3].Value,@"([\w:]+)\s*=\s*(?:'([^']*)'|""([^""]*)"")"))t.A[a.Groups[1].Value]=a.Groups[2].Success?a.Groups[2].Value:a.Groups[3].Value;if(m.Groups[4].Length==0&&t.Name.IndexOf("EQ",StringComparison.OrdinalIgnoreCase)>=0){sec=t.Name;si=(int)t["index",1];}t.In=sec;t.InIndex=si;l.Add(t);if(l.Count>40000)break;}return l;}
 static bool Moved(List<Cell> c){return c.Any(z=>z.On&&(!z.Pulls||Math.Abs(z.G)>.04));}
 static List<Cell> Cells(IEnumerable<Tag> t){var l=t.OrderBy(z=>z["cell",0]).Take(Side.Most).Select(z=>new Cell{On=z["EQon",1]>0,T=(int)z["EQtype",0],G=z["dblevel",0],F=z["freq",1000],Q=z["Q",3]}).ToList();foreach(var c in l)c.Fix();return l;}
 static Taken Meter(string x){var tags=Tags(x);if(tags.Count==0)return null;var r=new Taken{Kind="Voicemeeter"};var s=new Side();
  // Which strip is the mic: a real input with something on it, and of those the one that was worked on the most.
  var strips=tags.Where(t=>Regex.IsMatch(t.Name,"^Strip",I)&&t.Has("index")&&!t.Has("cell")).GroupBy(t=>(int)t["index",1]).ToList();var named=tags.Where(t=>t.Name.Equals("InputDev",StringComparison.OrdinalIgnoreCase)&&t.Has("name")&&t.A["name"].Trim().Length>1).Select(t=>(int)t["index",0]).ToList();
  Func<IGrouping<int,Tag>,double> work=g=>{double n=0;foreach(var t in g){if(t.Has("comprate")&&t["comprate",1]>1.001)n+=2;if(t.Has("thresin")&&t["thresin",-60]>-59.9)n+=2;if(Math.Abs(t["dblevel",0])>.05)n++;if(t["dblimit",12]<11.9)n++;foreach(var k in new[]{"ColorPanelx","ColorPanely","EQGain1","EQGain2","EQGain3"})if(Math.Abs(t[k,0])>.005)n++;}if(named.Contains(g.Key))n+=1.5;if(g.Any(t=>t.Has("ColorPanelx")))n+=.5;return n;};
  var g0=strips.OrderByDescending(work).ThenBy(g=>g.Key).FirstOrDefault();int me=g0==null?1:g0.Key;var routes=new List<int>();
  if(g0!=null)foreach(var t in g0){
   if(t.Has("comprate")&&t["comprate",1]>1.001){s.CompOn=true;s.CompIn=t["gainin",0];s.CompRatio=t["comprate",1];s.CompThr=t["threshold",-40];s.CompAtk=t["attack",10];s.CompRel=t["release",50];s.CompKnee=t["knee",.5f];s.CompOut=t["gainout",0];s.CompAuto=t["automakeup",1]>0;}
   if(t.Has("thresin")&&t["thresin",-60]>-59.9){s.GateOn=true;s.GateThr=t["thresin",-60];s.GateDamp=t["damping",-60];s.GateSide=t["bpsidechain",100];s.GateAtk=t["attack",10];s.GateHold=t["hold",200];s.GateRel=t["release",1250];}
   if(t.Has("dblevel")){float f=t["dblevel",0],l=t["dblimit",12];if(Math.Abs(f)>.05||l<11.9){s.LevelOn=true;s.Fader=f;s.Limit=l;}int a=t.A.Keys.Count(k=>Regex.IsMatch(k,"^busa\\d?$",I));foreach(var k in t.A.Keys)if(t[k,0]>0){var m=Regex.Match(k,"^bus([ab])(\\d?)$",I);if(m.Success){int n=m.Groups[2].Length==0?1:int.Parse(m.Groups[2].Value);if(char.ToLowerInvariant(m.Groups[1].Value[0])=='b')routes.Insert(0,a+n);else routes.Add(n);}}}
   if(t.Has("ColorPanelx")&&(Math.Abs(t["ColorPanelx",0])>.005||Math.Abs(t["ColorPanely",0])>.005)){s.ColorOn=true;s.ColorX=t["ColorPanelx",0];s.ColorY=t["ColorPanely",0];}
   if(new[]{"EQGain1","EQGain2","EQGain3"}.Any(k=>Math.Abs(t[k,0])>.04)){s.ToneOn=true;s.Bass=t["EQGain1",0];s.Med=t["EQGain2",0];s.Treble=t["EQGain3",0];}
   if(Math.Abs(t["ModPanelx",0])>.005||Math.Abs(t["ModPanely",0])>.005)r.Near.Add("Modulation");}
  // The older, simpler Voicemeeter only has the two knobs.
  if(g0!=null&&g0.All(t=>!t.Has("comprate")))foreach(var t in g0){float c=t["audibility_c",0],g=t["audibility_g",0];if(c>.02){s.CompOn=true;s.CompRatio=1+.3f*c;s.CompThr=-40;}if(g>.02){s.GateOn=true;s.GateThr=-60+5*g;}}
  // The full equalizer sits on the mic itself in Potato, and on the output the mic is sent to in Banana.
  var on=tags.Where(t=>t.Has("EQon")&&!t.Has("cell")&&t.Has("index")).GroupBy(t=>(Regex.IsMatch(t.Name,"Strip",I)?"s":"b")+(int)t["index",1]).ToDictionary(g=>g.Key,g=>g.Any(t=>t["EQon",0]>0));
  var eqs=tags.Where(t=>t.Has("cell")&&t.Has("freq")).GroupBy(t=>new{Mem=Regex.IsMatch(t.In+t.Name,"mem",I),Strip=Regex.IsMatch(t.In+t.Name,"Strip",I),At=(int)(t.Has("index")?t["index",1]:t.InIndex),Ch=(int)t["channel",1]}).Select(g=>new{g.Key,C=Cells(g.GroupBy(z=>z["cell",0]).Select(z=>z.First()))}).Where(e=>Moved(e.C)).ToList();bool alone=strips.Count==0;
  var best=eqs.Where(e=>!e.Key.Mem||alone).Select(e=>{string k=(e.Key.Strip?"s":"b")+e.Key.At;bool sw;bool live=alone||(on.TryGetValue(k,out sw)?sw:true);bool mine=e.Key.Strip?e.Key.At==me:alone||routes.Contains(e.Key.At);return new{E=e,Live=live,Mine=mine,W=(live?100:0)+(mine?50:0)+(e.Key.Strip?20:0)-(e.Key.Strip||!routes.Contains(e.Key.At)?5:routes.IndexOf(e.Key.At))-e.Key.Ch*.1};}).Where(z=>z.Mine||z.Live).OrderByDescending(z=>z.W).FirstOrDefault();
  if(best!=null){s.Cells=best.E.C;s.EqOn=best.Live;var tr=tags.FirstOrDefault(t=>t.Has("trim")&&!t.Has("cell")&&(alone||(int)(t.Has("index")?t["index",1]:t.InIndex)==best.E.Key.At)&&Regex.IsMatch(t.In+t.Name,"Strip",I)==best.E.Key.Strip&&Regex.IsMatch(t.In+t.Name,"mem",I)==best.E.Key.Mem&&(int)t["channel",1]==best.E.Key.Ch);if(tr!=null)s.Trim=tr["trim",0];}
  if(s.Count()==0&&best==null)return strips.Count>0||tags.Any(t=>t.Has("cell")&&t.Has("freq"))?r:null;r.P=new Preset{Vm=s};return r;}
 // Voicemeeter's own command language, as people post it: Strip[0].Comp.Ratio = 3;
 static Taken Script(string x){var ms=Regex.Matches(x,@"(Strip|Bus)\s*[\[(]\s*(\d+)\s*[\])]\s*\.\s*([A-Za-z][\w.\[\]() ]*?)\s*=\s*"+Num,I).Cast<Match>().ToList();if(ms.Count==0)return null;var r=new Taken{Kind="Voicemeeter"};var s=new Side();var p=new Preset{Vm=s};var cell=new SortedDictionary<int,Cell>();bool any=false;int at=-1;
  foreach(var m in ms){float v;if(!N(m.Groups[4].Value,out v))continue;string k=Regex.Replace(m.Groups[3].Value.ToLowerInvariant(),@"\s","").Replace('(','[').Replace(')',']');bool strip=m.Groups[1].Value.ToLowerInvariant()=="strip";int i=int.Parse(m.Groups[2].Value.PadLeft(1).Length>3?"0":m.Groups[2].Value);
   var c=Regex.Match(k,@"^eq\.channel\[(\d)\]\.cell\[(\d{1,2})\]\.(on|type|f|gain|q)$");if(c.Success){if(c.Groups[1].Value!="0")continue;int n=int.Parse(c.Groups[2].Value);Cell z;if(!cell.TryGetValue(n,out z))cell[n]=z=new Cell{Q=3,F=n<6?Side.Six()[n].F:1000};switch(c.Groups[3].Value){case "on":z.On=v>0;break;case "type":z.T=(int)v;break;case "f":z.F=v;break;case "gain":z.G=v;break;default:z.Q=v;break;}any=true;continue;}
   if(k=="eq.on"||k=="eq.channel[0].trim"){if(k=="eq.on")s.EqOn|=v>0;else s.Trim=v;any=true;continue;}if(!strip)continue;if(at<0)at=i;if(i!=at)continue;any=true;
   switch(k){case "gain":s.LevelOn=true;s.Fader=v;break;case "limit":s.LevelOn=true;s.Limit=v;break;case "comp":s.CompOn=v>0;s.CompRatio=1+.3f*v;s.CompThr=-40;break;case "comp.gainin":s.CompIn=v;s.CompOn=true;break;case "comp.ratio":s.CompRatio=v;s.CompOn=v>1;break;case "comp.threshold":s.CompThr=v;s.CompOn=true;break;case "comp.attack":s.CompAtk=v;break;case "comp.release":s.CompRel=v;break;case "comp.knee":s.CompKnee=v;break;case "comp.gainout":s.CompOut=v;break;case "comp.makeup":s.CompAuto=v>0;break;
    case "gate":s.GateOn=v>0;s.GateThr=-60+5*v;break;case "gate.threshold":s.GateThr=v;s.GateOn=v>-59.9;break;case "gate.damping":s.GateDamp=v;break;case "gate.bpsidechain":s.GateSide=v;break;case "gate.attack":s.GateAtk=v;break;case "gate.hold":s.GateHold=v;break;case "gate.release":s.GateRel=v;break;
    case "eqgain1":s.Bass=v;s.ToneOn=true;break;case "eqgain2":s.Med=v;s.ToneOn=true;break;case "eqgain3":s.Treble=v;s.ToneOn=true;break;case "color_x":s.ColorX=v;s.ColorOn=true;break;case "color_y":s.ColorY=v;s.ColorOn=true;break;case "denoiser":p.NoiseOn=v>0;p.Noise=v/10;break;
    case "pitch.on":s.PitchOn=v>0;break;case "pitch.drywet":s.Wet=v;break;case "pitch.pitchvalue":s.Pitch=v;s.PitchOn=true;break;case "pitch.loformant":s.Lo=v;break;case "pitch.medformant":s.Mid=v;break;case "pitch.hiformant":s.Hi=v;break;}}
  if(cell.Count>0){s.Cells=cell.Values.ToList();foreach(var z in s.Cells)z.Fix();s.EqOn=s.EqOn||Moved(s.Cells);}if(!any||s.Count()==0&&!p.NoiseOn)return null;r.P=p;return r;}
 // Many fixed bands at once: finds bells that add up to the same curve.
 static List<Cell> Fit(List<float[]> pts){pts=pts.OrderBy(p=>p[0]).ToList();Func<double,double> want=f=>{if(f<=pts[0][0])return pts[0][1];for(int i=1;i<pts.Count;i++)if(f<=pts[i][0]){double u=Math.Log(f/pts[i-1][0])/Math.Log(pts[i][0]/pts[i-1][0]);return pts[i-1][1]+(pts[i][1]-pts[i-1][1])*u;}return pts[pts.Count-1][1];};
  const int n=24;var c=Enumerable.Range(0,n).Select(i=>new Cell{F=(float)(30*Math.Pow(18000/30.0,i/(n-1.0))),Q=3.4f}).ToList();for(int round=0;round<60;round++){var q=c.Select(z=>{var b=new Biquad();b.Of(z,true);return b;}).ToArray();foreach(var z in c)z.G=Settings.In((float)(z.G+.45*(want(z.F)-q.Sum(b=>b.Db(z.F)))),-24,24,0);}foreach(var z in c)z.G=(float)Math.Round(z.G,1);return c;}
 static Taken Lines(string x){var cells=new List<Cell>();var s=new Side();float v;string kind=null;bool gate=false,comp=false;var g=Regex.Match(x,@"GraphicEQ\s*:\s*([^\r\n]+)",I);if(g.Success){var pts=Regex.Matches(g.Groups[1].Value,Num+@"\s+"+Num).Cast<Match>().Select(m=>{float a,b;N(m.Groups[1].Value,out a);N(m.Groups[2].Value,out b);return new[]{a,b};}).Where(p=>p[0]>0).GroupBy(p=>p[0]).Select(p=>p.First()).Take(300).ToList();if(pts.Count>1){cells.AddRange(Fit(pts));kind="Equalizer APO";}}
  foreach(string raw in Regex.Split(x,@"\r?\n|;")){string l=raw.Trim();if(l.Length==0||l.Length>300||l[0]=='#')continue;Func<string,string> get=p=>{var m=Regex.Match(l,p+Num,I);return m.Success?m.Groups[1].Value:null;};
   if(Regex.IsMatch(l,"^Preamp",I)){if(N(get(@"^Preamp\s*:\s*"),out v)){s.Trim=v;kind="Equalizer APO";}continue;}
   var f=Regex.Match(l,@"^Filter[^:]*:\s*(ON|OFF)\s+(PK|PEQ|Modal|LPQ?|HPQ?|BP|NO|LSC?|HSC?)\b(.*)$",I);if(f.Success){string t=f.Groups[2].Value.ToUpperInvariant(),e=f.Groups[3].Value;var c=new Cell{On=f.Groups[1].Value.ToUpperInvariant()=="ON"};var m=Regex.Match(e,@"Fc\s+"+Num,I);if(!m.Success||!N(m.Groups[1].Value,out c.F))continue;m=Regex.Match(e,@"Gain\s+"+Num,I);if(m.Success)N(m.Groups[1].Value,out c.G);
    c.T=t[0]=='P'||t[0]=='M'?0:t[0]=='N'?1:t[0]=='B'?2:t.StartsWith("LP")?3:t.StartsWith("HP")?4:t.StartsWith("LS")?5:6;c.Q=c.T==1?30:.7071f;m=Regex.Match(e,@"\bQ\s+"+Num,I);if(m.Success)N(m.Groups[1].Value,out c.Q);else{m=Regex.Match(e,@"BW\s+Oct\s+"+Num,I);if(m.Success&&N(m.Groups[1].Value,out v)&&v>0)c.Q=(float)(1/(2*Math.Sinh(Math.Log(2)/2*v)));}cells.Add(c);kind="Equalizer APO";continue;}
   // Written by a person.
   if(Regex.IsMatch(l,@"\bgate\b",I)){gate=true;comp=false;}else if(Regex.IsMatch(l,@"\bcomp",I)){comp=true;gate=false;}
   var hz=Regex.Match(l,@"(\d+(?:[.,]\d+)?)\s*(k)?\s*hz",I);if(hz.Success){float hf;if(!N(hz.Groups[1].Value,out hf))continue;if(hz.Groups[2].Length>0)hf*=1000;var c=new Cell{F=hf,Q=1.4f};var q=Regex.Match(l,@"\bQ\s*[:=]?\s*"+Num,I);bool hasQ=q.Success&&N(q.Groups[1].Value,out c.Q);var db=Regex.Match(l,Num+@"\s*db(?!\s*/)",I);
     if(Regex.IsMatch(l,@"high.?pass|low.?cut|\bHPF?\b",I)){c.T=4;if(!hasQ)c.Q=.7071f;}else if(Regex.IsMatch(l,@"low.?pass|high.?cut|\bLPF?\b",I)){c.T=3;if(!hasQ)c.Q=.7071f;}else if(!db.Success||!N(db.Groups[1].Value,out c.G))continue;else if(Regex.IsMatch(l,"low.?shelf",I)){c.T=5;if(!hasQ)c.Q=.7071f;}else if(Regex.IsMatch(l,"high.?shelf",I)){c.T=6;if(!hasQ)c.Q=.7071f;}cells.Add(c);kind=kind??"Text";continue;}
   if(comp||Regex.IsMatch(l,"ratio",I)){bool hit=false;if(N(get(@"ratio\D{0,6}?"),out v)){s.CompRatio=v;hit=true;}if(N(get(@"thresh\w*[^\d+\-\u2212\u2013]{0,6}"),out v)&&v<0){s.CompThr=v;hit=true;}if(N(get(@"attack\D{0,6}?"),out v))s.CompAtk=v;if(N(get(@"release\D{0,6}?"),out v))s.CompRel=v;if(hit){s.CompOn=true;s.CompAuto=false;if(N(get(@"make.?up\D{0,8}?"),out v))s.CompOut=v;kind=kind??"Text";}}
   else if(gate){if(N(get(@"(?:thresh\w*|gate)[^\d+\-\u2212\u2013]{0,6}"),out v)&&v<0){s.GateOn=true;s.GateThr=v;kind=kind??"Text";}if(N(get(@"attack\D{0,6}?"),out v))s.GateAtk=v;if(N(get(@"hold\D{0,6}?"),out v))s.GateHold=v;if(N(get(@"release\D{0,6}?"),out v))s.GateRel=v;}}
  if(cells.Count>0){s.Plain=true;s.Cells=cells.Take(Side.Most).ToList();s.EqOn=true;foreach(var c in s.Cells)c.Fix();}if(kind==null||s.Count()==0)return null;return new Taken{Kind=kind,P=new Preset{Vm=s}};}
 // Peace, the window many people use for Equalizer APO, keeps its lists as Frequencies1=, Gains1=, Qualities1=.
 static Taken Peace(string x){Func<string,Dictionary<int,float>> get=k=>Regex.Matches(x,@"^\s*"+k+@"(\d+)\s*=\s*"+Num,I|RegexOptions.Multiline).Cast<Match>().GroupBy(m=>m.Groups[1].Value).Take(200).ToDictionary(m=>int.Parse(m.Key.Substring(0,Math.Min(4,m.Key.Length))),m=>{float v;N(m.First().Groups[2].Value,out v);return v;});var f=get("(?:Frequency|Frequencies)");var g=get("(?:Gain|Gains)");if(f.Count==0||g.Count==0)return null;var q=get("(?:Quality|Qualities)");float d;var c=f.OrderBy(z=>z.Value).Where(z=>z.Value>0).Select(z=>new Cell{F=z.Value,G=g.TryGetValue(z.Key,out d)?d:0,Q=q.TryGetValue(z.Key,out d)&&d>0?d:1.41f}).Where(z=>z.G!=0).Take(Side.Most).ToList();if(c.Count==0)return null;foreach(var z in c)z.Fix();return new Taken{Kind="Equalizer APO",P=new Preset{Vm=new Side{EqOn=true,Plain=true,Cells=c}}};}
 // ---- A Nabra preset as one line of text ----
 public static string Code(Preset p){var js=new JavaScriptSerializer().Serialize(p);using(var m=new MemoryStream()){using(var z=new DeflateStream(m,CompressionLevel.Optimal,true)){var b=Encoding.UTF8.GetBytes(js);z.Write(b,0,b.Length);}return "nabra1:"+Convert.ToBase64String(m.ToArray()).TrimEnd('=').Replace('+','-').Replace('/','_');}}
 static Taken Own(string x){var m=Regex.Match(x,"nabra1:([A-Za-z0-9_-]{20,60000})");if(!m.Success)return null;try{string s=m.Groups[1].Value.Replace('-','+').Replace('_','/');s+=new string('=',(4-s.Length%4)%4);using(var z=new DeflateStream(new MemoryStream(Convert.FromBase64String(s)),CompressionMode.Decompress)){var b=new byte[200000];int n=0,k;while(n<b.Length&&(k=z.Read(b,n,b.Length-n))>0)n+=k;if(n==b.Length)return null;var p=new JavaScriptSerializer().Deserialize<Preset>(Encoding.UTF8.GetString(b,0,n));if(p==null)return null;p.Fix();if(p.From!=null&&Preset.BuiltIn().All(q=>q.Name!=p.From))p.From=null;return new Taken{Kind="Nabra",P=p,Name=p.Name};}}catch{return null;}}
 // P stays empty when the file was understood but nothing in it was changed. Your own Nabra settings stay under it.
 public static Taken Read(string x,Preset mine){if(string.IsNullOrWhiteSpace(x)||x.Length>4000000)return null;var r=Own(x);if(r!=null)return r;r=x.IndexOf('<')>=0?Meter(x):null;if(r==null||r.P==null)r=Script(x)??r??Peace(x)??Lines(x);if(r==null||r.P==null)return r;
  var p=mine.Copy();p.Fun=false;p.From=null;p.Eq=new float[Preset.Bands];p.LowCut=20;p.Vm=r.P.Vm;p.Vm.Fix();var v=p.Vm;if(r.P.NoiseOn&&r.Kind=="Voicemeeter"&&Regex.IsMatch(x,"denoiser",I)){p.NoiseOn=true;p.Noise=r.P.Noise;}
  // Never two gates or two compressors on top of each other.
  if(v.GateOn)p.GateOn=false;if(v.CompOn)p.CompOn=false;p.Fix();r.P=p;var n=r.Parts;if(v.GateOn)n.Add("Full gate");if(v.CompOn)n.Add("Full compressor");if(v.Cells.Count>0&&v.EqOn)n.Add("Full equalizer");if(v.ToneOn)n.Add("Bass, mid, treble");if(v.ColorOn)n.Add("Color panel");if(v.PitchOn)n.Add("Voice shape");if(v.LevelOn)n.Add("Volume");return r;}
 public static Taken File(string path,Preset mine){try{var f=new FileInfo(path);if(!f.Exists||f.Length>3000000)return null;var r=Read(System.IO.File.ReadAllText(path),mine);if(r!=null&&string.IsNullOrWhiteSpace(r.Name)){string s=Path.GetFileNameWithoutExtension(path).Replace('_',' ').Trim();r.Name=s.Length>30?s.Substring(0,30).Trim():s;}return r;}catch{return null;}}
}
}
