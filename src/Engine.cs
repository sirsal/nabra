using System;using System.Collections.Generic;using System.Diagnostics;using System.IO;using System.Linq;using System.Net;using System.Runtime.InteropServices;using System.Text.RegularExpressions;using System.Threading;
namespace Nabra{
public class Engine{
 public readonly VoiceChain Chain=new VoiceChain();public volatile float InPeak,OutPeak;public volatile string Error;public volatile bool Running,Mute,Silent,Tone;public volatile bool MicOk,OutOk;public volatile float Level=1,EarLevel=1;
 public string MicId,OutId,EarId;public Ring Own,Voice;bool direct;
 // The test: records the bare mic for up to ten seconds, then plays it to your headphones through whatever preset is on. It stays in memory and is never saved or sent.
 const int Longest=480000;float[] take;volatile int taken;int playAt;volatile VoiceChain trial;volatile Preset sound;public volatile bool Recording,Playing;public int Taken{get{return taken;}}
 public void Record(){Playing=false;take=new float[Longest];taken=0;Recording=true;}
 public void Play(){Recording=false;if(taken<4800)return;var c=new VoiceChain();if(sound!=null)c.Set(sound);trial=c;playAt=0;Playing=true;}
 public void Hush(){Recording=Playing=false;trial=null;}
 public void Set(Preset p){sound=p.Copy();Chain.Set(p);var c=trial;if(c!=null)c.Set(p);}
 internal void Note(float[] b,int m){if(!Recording)return;int at=taken,k=Math.Min(m,Longest-at);Array.Copy(b,0,take,at,k);taken=at+k;if(taken>=Longest)Recording=false;}
 // Goes round and round with a short breath in between, so presets can be compared by ear.
 internal bool Replay(float[] b,int n){var c=trial;if(!Playing||c==null)return false;int end=taken;for(int i=0;i<n;i++){b[i]=playAt<end?take[playAt]:0;if(++playAt>=end+24000)playAt=0;}c.Process(b,n);return true;}
float[] quiet=new float[9600];long tone;float[] own=new float[9600];public volatile bool Monitor;Ring toOut,toEar;int gen;public int Drops{get{return toOut==null?0:toOut.Drops;}}
 public void Start(){Chain.Hello();Stop();int g=Interlocked.Increment(ref gen);Error=null;MicOk=OutOk=false;direct=Own!=null&&OutId==Hub.MicId;toOut=direct?Own:new Ring();toEar=new Ring();Running=true;string m=MicId,o=OutId,e=EarId;
  Go(g,"mic",()=>Capture(g,m));if(direct)OutOk=true;else Go(g,"virtual mic",()=>Render(g,o,toOut,false));if(e!=null)Go(g,"headphones",()=>Render(g,e,toEar,true));}
 public void Stop(){Interlocked.Increment(ref gen);Running=false;Hush();InPeak=OutPeak=0;MicOk=OutOk=false;Thread.Sleep(30);}
 bool Live(int g){return g==Volatile.Read(ref gen);}
 void Go(int g,string what,Action run){var t=new Thread(()=>{int i=0;Wasapi.AvSetMmThreadCharacteristicsW("Pro Audio",ref i);while(Live(g)){try{run();}catch(Exception x){if(Live(g))Error="Lost the "+what+", trying again ("+x.Message.Trim()+")";}for(int k=0;k<10&&Live(g);k++)Thread.Sleep(100);}});t.IsBackground=true;t.Priority=ThreadPriority.Highest;t.SetApartmentState(ApartmentState.MTA);t.Start();}
 void Capture(int g,string id){var c=Wasapi.Open(id);Wasapi.Init(c,Wasapi.AUTOCONVERT|Wasapi.EVENT,40,1);using(var ev=new AutoResetEvent(false)){Wasapi.Ok(c.SetEventHandle(ev.SafeWaitHandle.DangerousGetHandle()));object s;Wasapi.Ok(c.GetService(ref Wasapi.CC,out s));var cc=(IAudioCaptureClient)s;Wasapi.Ok(c.Start());MicOk=true;Error=null;var b=new float[9600];
  try{while(Live(g)){ev.WaitOne(200);uint k;Wasapi.Ok(cc.GetNextPacketSize(out k));while(k>0){IntPtr p;uint n,f;ulong x,y;Wasapi.Ok(cc.GetBuffer(out p,out n,out f,out x,out y));int m=(int)Math.Min(n,(uint)b.Length);if((f&2)!=0)Array.Clear(b,0,m);else Marshal.Copy(p,b,0,m);cc.ReleaseBuffer(n);
    InPeak=Math.Max(Peak(b,m),InPeak*.9f);Note(b,m);Chain.Process(b,m);float lv=Level;if(lv<1)for(int i=0;i<m;i++)b[i]*=lv;if(Mute)Array.Clear(b,0,m);OutPeak=Math.Max(Peak(b,m),OutPeak*.9f);if(direct){/* Straight into Nabra Mic. It is never played anywhere, so no recording of the PC can pick it up. */bool q=Silent,tn=Tone;for(int i=0;i<m;i++,tone++)own[i]=(q?0:b[i])+(tn?(float)(Guard.Amp*Math.Sin(2*Math.PI*Guard.Hz*tone/48000)):0);toOut.Write(own,m);}else toOut.Write(b,m);if(Voice!=null)Voice.Write(Silent?quiet:b,m);toEar.Write(b,m);Wasapi.Ok(cc.GetNextPacketSize(out k));}}}finally{if(Live(g))MicOk=false;c.Stop();}}}
 void Render(int g,string id,Ring r,bool ear){var c=Wasapi.OpenPrivate(id);using(var ev=new AutoResetEvent(false)){Wasapi.Ok(c.SetEventHandle(ev.SafeWaitHandle.DangerousGetHandle()));object s;Wasapi.Ok(c.GetService(ref Wasapi.RC,out s));var rc=(IAudioRenderClient)s;uint size;c.GetBufferSize(out size);Wasapi.Ok(c.Start());if(!ear)OutOk=true;var b=new float[size];var st=new float[size*2];long t=0;
  try{while(Live(g)){ev.WaitOne(200);uint pad;Wasapi.Ok(c.GetCurrentPadding(out pad));int n=(int)Math.Min(size,1440u)-(int)pad;if(n<=0)continue;r.Read(b,n);bool quiet=ear?!Monitor:Silent;if(ear&&Replay(b,n))quiet=false;for(int i=0;i<n;i++,t++){float v=quiet?0:ear?b[i]*EarLevel*(Playing?1:.6f):b[i];if(!ear&&Tone)v+=(float)(Guard.Amp*Math.Sin(2*Math.PI*Guard.Hz*t/48000));st[i*2]=v;st[i*2+1]=v;}IntPtr p;Wasapi.Ok(rc.GetBuffer((uint)n,out p));Marshal.Copy(st,0,p,n*2);Wasapi.Ok(rc.ReleaseBuffer((uint)n,0));}}finally{if(!ear&&Live(g))OutOk=false;c.Stop();}}}
 static float Peak(float[] b,int n){float m=0;for(int i=0;i<n;i++){float a=Math.Abs(b[i]);if(a>m)m=a;}return m;}
}
public class GuardResult{public double Mic=-999,Share=-999;public string Culprit,Error;public bool Reached{get{return Mic>-85;}}public bool Leaks{get{return Share>Mic-25;}}}
// Sends a tone nobody can hear and checks where it turns up.
public static class Guard{
 public const double Hz=15000,Amp=0.0006;
 internal static double Measure(IAudioClient c,int ms){object s;Wasapi.Ok(c.GetService(ref Wasapi.CC,out s));var g=(IAudioCaptureClient)s;Wasapi.Ok(c.Start());double re=0,im=0;long t=0;var x=new float[19200];var sw=Stopwatch.StartNew();
  while(sw.ElapsedMilliseconds<ms){uint k;g.GetNextPacketSize(out k);while(k>0){IntPtr p;uint n,f;ulong a,b;if(g.GetBuffer(out p,out n,out f,out a,out b)!=0)break;int m=(int)Math.Min(n,9600u);if((f&2)!=0)Array.Clear(x,0,m*2);else Marshal.Copy(p,x,0,m*2);for(int i=0;i<m;i++,t++){double w=2*Math.PI*Hz*t/48000;re+=x[i*2]*Math.Cos(w);im+=x[i*2]*Math.Sin(w);}g.ReleaseBuffer(n);g.GetNextPacketSize(out k);}Thread.Sleep(5);}
  c.Stop();return t==0?-999:20*Math.Log10(2*Math.Sqrt(re*re+im*im)/t+1e-9);}
 public static int DiscordPid(){try{var a=Process.GetProcesses().Where(p=>p.ProcessName.StartsWith("Discord",StringComparison.OrdinalIgnoreCase)&&!p.ProcessName.Contains("System")&&!p.ProcessName.Contains("Helper")).ToList();var d=a.OrderBy(p=>{try{return p.StartTime;}catch{return DateTime.MaxValue;}}).FirstOrDefault();return d==null?4:d.Id;}catch{return 4;}}
 public static Dev Pair(Dev o){var c=Wasapi.Devices(true);if(o.Id==Hub.MicId)return c.FirstOrDefault(d=>d.NabraName=="Nabra Mic");return c.FirstOrDefault(d=>d.Adapter==o.Adapter&&d.Desc==o.Desc)??c.FirstOrDefault(d=>d.Adapter==o.Adapter);}
 public static string FindCulprit(string outId){try{foreach(var a in outId==Hub.MicId?new List<App>():Mixer.Sessions(outId))if(a.Active&&a.Pid!=Process.GetCurrentProcess().Id&&a.Pid!=0&&a.Peak>1e-6f)return a.Name;}catch{}return null;}
 public static GuardResult Check(Engine e,Dev o){var r=new GuardResult();var pair=Pair(o);bool was=e.Tone;e.Tone=true;Thread.Sleep(250);try{
  var a=new Thread(()=>{try{r.Share=Measure(Wasapi.OpenShareCapture(DiscordPid()),1800);}catch(Exception x){r.Error="Couldn't record the PC sound: "+x.Message.Trim();}});
  var b=new Thread(()=>{try{if(pair!=null){var c=Wasapi.Open(pair.Id);Wasapi.Init(c,Wasapi.AUTOCONVERT,200,2);r.Mic=Measure(c,1800);}}catch(Exception x){r.Error="Couldn't listen to the virtual mic: "+x.Message.Trim();}});
  foreach(var t in new[]{a,b}){t.SetApartmentState(ApartmentState.MTA);t.IsBackground=true;t.Start();}a.Join(9000);b.Join(9000);r.Culprit=FindCulprit(o.Id);}finally{e.Tone=was;}return r;}
}
public static class Proc{
 [DllImport("kernel32.dll")]static extern IntPtr OpenProcess(int a,bool b,int pid);[DllImport("kernel32.dll")]static extern bool CloseHandle(IntPtr h);[DllImport("kernel32.dll",CharSet=CharSet.Unicode)]static extern bool QueryFullProcessImageNameW(IntPtr h,int f,System.Text.StringBuilder s,ref int n);
 public static string FilePath(int pid){var h=OpenProcess(0x1000,false,pid);if(h==IntPtr.Zero)return null;var s=new System.Text.StringBuilder(1024);int n=1024;bool ok=QueryFullProcessImageNameW(h,0,s,ref n);CloseHandle(h);return ok?s.ToString():null;}
 public static string Name(int pid){var p=FilePath(pid);if(p!=null)return Path.GetFileNameWithoutExtension(p);try{return Process.GetProcessById(pid).ProcessName;}catch{return null;}}
}
public class App{public List<object> Raw=new List<object>();public string Name,On;public int Pid;public bool Active,Muted;public float Peak,Volume;}
public static class Mixer{
 static Guid none=Guid.Empty;static readonly string[] skip={"Idle","audiodg","SteelSeriesSonar","Nabra","System",Process.GetCurrentProcess().ProcessName};
 static IEnumerable<object> Raw(string id){IMMDevice d;if(Wasapi.Enum().GetDevice(id,out d)<0)yield break;object o;if(d.Activate(ref Wasapi.SM,23,IntPtr.Zero,out o)<0)yield break;IAudioSessionEnumerator se;if(((IAudioSessionManager2)o).GetSessionEnumerator(out se)<0)yield break;int n;se.GetCount(out n);for(int i=0;i<n;i++){object s;if(se.GetSession(i,out s)>=0)yield return s;}}
 static App Read(object s){int st;uint pid;var c=(IAudioSessionControl2)s;c.GetState(out st);c.GetProcessId(out pid);var a=new App{Pid=(int)pid,Active=st==1};a.Raw.Add(s);((IAudioMeterInformation)s).GetPeakValue(out a.Peak);((ISimpleAudioVolume)s).GetMasterVolume(out a.Volume);((ISimpleAudioVolume)s).GetMute(out a.Muted);if(pid==0){a.Name="Idle";return a;}a.Name=Proc.Name((int)pid);return a;}
 // Quick look at the level only, so the meters can move smoothly without asking Windows for the whole list.
 public static void Poll(App a){float m=0;foreach(var s in a.Raw){float p;if(((IAudioMeterInformation)s).GetPeakValue(out p)>=0&&p>m)m=p;}a.Peak=m;}
 public static List<App> Sessions(string id){return Raw(id).Select(Read).Where(a=>a.Name!=null).ToList();}
 public static List<App> All(){var m=new Dictionary<string,App>();foreach(var d in Wasapi.Devices(false))foreach(var a in Sessions(d.Id)){if(skip.Contains(a.Name))continue;if(a.Active&&d.Nabra)a.On=d.NabraName=="Nabra Gaming"?"game":d.NabraName=="Nabra Chat"?"chat":"mix";App x;if(!m.TryGetValue(a.Name,out x))m[a.Name]=a;else{x.Raw.AddRange(a.Raw);x.Active|=a.Active;x.On=x.On??a.On;x.Peak=Math.Max(x.Peak,a.Peak);if(a.Active){x.Volume=a.Volume;x.Muted=a.Muted;}}}return m.Values.OrderBy(a=>a.Name).ToList();}
 public static void Set(ICollection<string> names,float vol,bool mute){foreach(var d in Wasapi.Devices(false))foreach(var s in Raw(d.Id)){var a=Read(s);if(a.Name==null||!names.Contains(a.Name)||skip.Contains(a.Name))continue;var v=(ISimpleAudioVolume)s;v.SetMasterVolume(vol,ref none);v.SetMute(mute,ref none);}}
 public static string Guess(string n){n=n.ToLowerInvariant();if(new[]{"discord","telegram","whatsapp","teams","zoom","skype"}.Any(n.Contains))return "Chat";if(new[]{"spotify","music","itunes","vlc","foobar","anghami","chrome","msedge","firefox","opera","brave"}.Any(n.Contains))return "Media";if(new[]{"steam","xbox","nvcontainer","riot","epic","claude","wallpaper","explorer","shellexperience"}.Any(n.Contains))return "Other";return "Game";}
}
// If SteelSeries Sonar is feeding the same virtual mic, its copy has to be quiet while Nabra runs.
public static class Sonar{
 static string Http(string method,string url){var q=(HttpWebRequest)WebRequest.Create(url);q.Method=method;q.Timeout=2500;q.Proxy=null;q.AllowAutoRedirect=false;if(method=="PUT")q.ContentLength=0;q.ServerCertificateValidationCallback=(a,b,c,d)=>new Uri(url).Host=="127.0.0.1";using(var r=q.GetResponse())using(var s=new StreamReader(r.GetResponseStream()))return s.ReadToEnd();}
 static string Base(){try{string f=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),@"SteelSeries\SteelSeries Engine 3\coreProps.json");if(!File.Exists(f))return null;var m=Regex.Match(File.ReadAllText(f),"\"ggEncryptedAddress\"\\s*:\\s*\"(127\\.0\\.0\\.1:\\d+)\"");if(!m.Success)return null;var s=Http("GET","https://"+m.Groups[1].Value+"/subApps");var u=Regex.Match(s,"\"webServerAddress\"\\s*:\\s*\"(http://127\\.0\\.0\\.1:\\d+)\"");return u.Success?u.Groups[1].Value:null;}catch{return null;}}
 public static bool? MicMuted(){try{var b=Base();if(b==null)return null;var s=Http("GET",b+"/volumeSettings/classic");var m=Regex.Match(s,"\"chatCapture\":\\{\"stream\":\\{[^}]*\\},\"classic\":\\{\"volume\":[\\d.]+,\"muted\":(true|false)");return m.Success?(bool?)(m.Groups[1].Value=="true"):null;}catch{return null;}}
 public static bool SetMicMute(bool on){try{var b=Base();if(b==null)return false;Http("PUT",b+"/volumeSettings/classic/chatCapture/Mute/"+(on?"true":"false"));return MicMuted()==on;}catch{return false;}}
}}
