using System;using System.Collections.Generic;using System.Diagnostics;using System.Linq;using System.Runtime.InteropServices;using System.Threading;
namespace Nabra{
[ComImport,Guid("5CDF2C82-841E-4546-9722-0CF74078229A"),InterfaceType(1)]interface IAudioEndpointVolume{[PreserveSig]int a(IntPtr x);[PreserveSig]int b(IntPtr x);[PreserveSig]int c(out int n);[PreserveSig]int d(float v,ref Guid g);[PreserveSig]int e(float v,ref Guid g);[PreserveSig]int f(out float v);[PreserveSig]int h(out float v);[PreserveSig]int i(int n,float v,ref Guid g);[PreserveSig]int j(int n,float v,ref Guid g);[PreserveSig]int k(int n,out float v);[PreserveSig]int l(int n,out float v);[PreserveSig]int SetMute([MarshalAs(UnmanagedType.Bool)]bool m,ref Guid g);[PreserveSig]int GetMute([MarshalAs(UnmanagedType.Bool)]out bool m);}
// Windows' own "choose the output for this app" setting (Settings > Sound > Volume mixer).
[ComImport,Guid("ab3d4648-e242-459f-b02f-541c70306324"),InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]interface IAudioPolicyConfig{
 void a1();void a2();void a3();void a4();void a5();void a6();void a7();void a8();void a9();void a10();void a11();void a12();void a13();void a14();void a15();void a16();void a17();void a18();void a19();
 [PreserveSig]int Set(uint pid,int flow,int role,IntPtr dev);[PreserveSig]int Get(uint pid,int flow,int role,[MarshalAs(UnmanagedType.HString)]out string dev);}
// The same thing on Windows 10, under another id.
[ComImport,Guid("2a59116d-6c4f-45e0-a74f-707e3fef9258"),InterfaceType(ComInterfaceType.InterfaceIsIInspectable)]interface IAudioPolicyConfig10{
 void a1();void a2();void a3();void a4();void a5();void a6();void a7();void a8();void a9();void a10();void a11();void a12();void a13();void a14();void a15();void a16();void a17();void a18();void a19();
 [PreserveSig]int Set(uint pid,int flow,int role,IntPtr dev);[PreserveSig]int Get(uint pid,int flow,int role,[MarshalAs(UnmanagedType.HString)]out string dev);}
static class Route{
 [DllImport("combase.dll")]static extern int RoGetActivationFactory([MarshalAs(UnmanagedType.HString)]string n,ref Guid iid,[MarshalAs(UnmanagedType.IUnknown)]out object o);
 [DllImport("combase.dll",CharSet=CharSet.Unicode)]static extern int WindowsCreateString(string s,int n,out IntPtr h);[DllImport("combase.dll")]static extern int WindowsDeleteString(IntPtr h);
 static Guid none=Guid.Empty;static object P(){foreach(var i in new[]{typeof(IAudioPolicyConfig),typeof(IAudioPolicyConfig10)}){var g=i.GUID;object o;if(RoGetActivationFactory("Windows.Media.Internal.AudioPolicyConfig",ref g,out o)>=0)return o;}return null;}
 static int Set(object p,int pid,int role,IntPtr h){var n=p as IAudioPolicyConfig;return n!=null?n.Set((uint)pid,0,role,h):((IAudioPolicyConfig10)p).Set((uint)pid,0,role,h);}
 public static string Full(string id){return "\\\\?\\SWD#MMDEVAPI#"+id+"#{e6327cad-dcec-4949-ae8a-991e976a79d2}";}
 public static string Get(int pid){try{var p=P();if(p==null)return "";string s;var n=p as IAudioPolicyConfig;return (n!=null?n.Get((uint)pid,0,1,out s):((IAudioPolicyConfig10)p).Get((uint)pid,0,1,out s))>=0?s??"":"";}catch{return "";}}
 public static bool Set(int pid,string full){var p=P();if(p==null)return false;IntPtr h=IntPtr.Zero;if(!string.IsNullOrEmpty(full))WindowsCreateString(full,full.Length,out h);int a=Set(p,pid,1,h),b=Set(p,pid,0,h);if(h!=IntPtr.Zero)WindowsDeleteString(h);return a>=0&&b>=0;}
 static IAudioEndpointVolume V(string id){IMMDevice d;if(id==null||Wasapi.Enum().GetDevice(id,out d)<0)return null;var g=typeof(IAudioEndpointVolume).GUID;object o;return d.Activate(ref g,23,IntPtr.Zero,out o)<0?null:(IAudioEndpointVolume)o;}
 public static bool Muted(string id){var v=V(id);bool m=false;if(v!=null)v.GetMute(out m);return m;}
 public static void Mute(string id,bool on){var v=V(id);if(v!=null)v.SetMute(on,ref none);}
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct PE{public int size,u;public int pid;public IntPtr heap;public int mod,threads,parent,pri,flags;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)]public string exe;}
 [DllImport("kernel32.dll")]static extern IntPtr CreateToolhelp32Snapshot(int f,int p);[DllImport("kernel32.dll",CharSet=CharSet.Unicode)]static extern bool Process32FirstW(IntPtr h,ref PE e);[DllImport("kernel32.dll",CharSet=CharSet.Unicode)]static extern bool Process32NextW(IntPtr h,ref PE e);[DllImport("kernel32.dll")]static extern bool CloseHandle(IntPtr h);
 // Recording a program also records its children, so drop any whose parent is already on the list.
 public static List<int> Roots(List<int> pids){if(pids.Count<2)return pids;var up=new Dictionary<int,int>();var s=CreateToolhelp32Snapshot(2,0);var e=new PE();e.size=Marshal.SizeOf(typeof(PE));if(Process32FirstW(s,ref e))do up[e.pid]=e.parent;while(Process32NextW(s,ref e));CloseHandle(s);
  return pids.Where(p=>{int q=p;for(int i=0;i<12&&up.TryGetValue(q,out q);i++)if(pids.Contains(q))return false;return true;}).ToList();}
}
public class RouteInfo{public string Prev;public float Level=1;}
// Plays private copies of apps to the headphones. No recording of the PC can hear these.
public class PrivateBus{
 // 10 ms chunks in, 10 ms chunks out, and the two clocks slide: under 20 ms of reserve skips every few seconds.
 class Src{public Ring R=new Ring(2,1440,2880);public volatile float Gain;public volatile bool Trip,Stop;public float G,Limit;}
 readonly Dictionary<int,Src> src=new Dictionary<int,Src>();volatile Src[] list=new Src[0];volatile int gen;string dev;public volatile string Error;public Action<float[],int> Tap;public volatile bool TestSilent;
 public string Device{get{return dev;}}
 public void Start(string id){if(dev==id)return;Stop();dev=id;int g=++gen;var t=new Thread(()=>{int i=0;Wasapi.AvSetMmThreadCharacteristicsW("Pro Audio",ref i);while(g==gen){try{Render(g,id);}catch(Exception x){Error=x.Message.Trim();}if(g==gen)Thread.Sleep(500);}});Go(t);}
 public void Stop(){gen++;dev=null;foreach(var s in src.Values)s.Stop=true;src.Clear();list=new Src[0];}
 static void Go(Thread t){t.IsBackground=true;t.Priority=ThreadPriority.Highest;t.SetApartmentState(ApartmentState.MTA);t.Start();}
 public void Keep(ICollection<int> pids){foreach(var p in src.Keys.Where(k=>!pids.Contains(k)).ToList()){src[p].Stop=true;src.Remove(p);}list=src.Values.ToArray();}
 public void Add(int pid){Src have;if(src.TryGetValue(pid,out have)&&!have.Stop)return;var s=new Src();src[pid]=s;list=src.Values.ToArray();Go(new Thread(()=>{int i=0;Wasapi.AvSetMmThreadCharacteristicsW("Pro Audio",ref i);try{Capture(s,pid);}catch(Exception x){Error=x.Message.Trim();}s.Stop=true;}));}
 // Sound that comes from one of Nabra's own devices instead of from recording an app.
 public void Feed(int key,Ring r){src[key]=new Src{R=r};list=src.Values.ToArray();}
 public void Gain(int pid,float g,float limit){Src s;if(src.TryGetValue(pid,out s)){s.Limit=limit*1.4f+.001f;s.Gain=g;s.Trip=false;}}
 public void Cut(int pid){Src s;if(src.TryGetValue(pid,out s))s.Gain=0;}
 public bool Tripped(int pid){Src s;return src.TryGetValue(pid,out s)&&s.Trip;}
 public int Drops{get{return list.Sum(s=>s.R.Drops);}}
 public string Speeds{get{return string.Join(" ",list.Select(s=>"buffer "+(s.R.Held/48f).ToString("F0")+" ms "+((s.R.Step-1)*100).ToString("F3")+"%"));}}
 void Capture(Src s,int pid){using(var ev=new AutoResetEvent(false)){var c=Wasapi.OpenShareCapture(pid,true,Wasapi.EVENT);Wasapi.Ok(c.SetEventHandle(ev.SafeWaitHandle.DangerousGetHandle()));object o;Wasapi.Ok(c.GetService(ref Wasapi.CC,out o));var cc=(IAudioCaptureClient)o;Wasapi.Ok(c.Start());var b=new float[19200];try{while(!s.Stop){ev.WaitOne(200);uint k;Wasapi.Ok(cc.GetNextPacketSize(out k));while(k>0){IntPtr p;uint n,f;ulong x,y;Wasapi.Ok(cc.GetBuffer(out p,out n,out f,out x,out y));int m=(int)Math.Min(n,9600u);if((f&2)!=0)Array.Clear(b,0,m*2);else Marshal.Copy(p,b,0,m*2);cc.ReleaseBuffer(n);s.R.Write(b,m);Wasapi.Ok(cc.GetNextPacketSize(out k));}}}finally{c.Stop();}}}
 void Render(int g,string id){var c=Wasapi.OpenPrivate(id);using(var ev=new AutoResetEvent(false)){Wasapi.Ok(c.SetEventHandle(ev.SafeWaitHandle.DangerousGetHandle()));object o;Wasapi.Ok(c.GetService(ref Wasapi.RC,out o));var rc=(IAudioRenderClient)o;uint size;c.GetBufferSize(out size);Wasapi.Ok(c.Start());Error=null;var mix=new float[size*2];var b=new float[size*2];
  try{while(g==gen){ev.WaitOne(200);uint pad;Wasapi.Ok(c.GetCurrentPadding(out pad));int n=(int)Math.Min(size,1200u)-(int)pad;if(n<=0)continue;Array.Clear(mix,0,n*2);
   foreach(var s in list){s.R.Read(b,n);float want=s.Trip?0:s.Gain;for(int i=0;i<n*2;i++){s.G+=(want-s.G)*(want<s.G?.02f:.001f);float v=b[i]*s.G;if(v>s.Limit||v<-s.Limit){s.Trip=true;s.G=0;want=0;v=0;}mix[i]+=v;}}
   for(int i=0;i<n*2;i++)mix[i]=Math.Max(-1f,Math.Min(1f,mix[i]));var t=Tap;if(t!=null)t(mix,n);if(TestSilent)Array.Clear(mix,0,n*2);IntPtr p;Wasapi.Ok(rc.GetBuffer((uint)n,out p));Marshal.Copy(mix,0,p,n*2);Wasapi.Ok(rc.ReleaseBuffer((uint)n,0));}}finally{c.Stop();}}}
}
public class Want{public string Name;public float You,Stream;}
// Gives an app one volume for you and another for the stream. The app plays to a muted output:
// a screen share still records it there, at the app's volume, and you hear Nabra's private copy.
public class Splitter{
 const float Floor=.0005f;readonly Settings S;public readonly PrivateBus Bus=new PrivateBus();public readonly HashSet<string> Waiting=new HashSet<string>();public string Problem;readonly Dictionary<string,DateTime> asked=new Dictionary<string,DateTime>();readonly Dictionary<string,float> vol=new Dictionary<string,float>();
 public Splitter(Settings s){S=s;}
 public static bool CanSplit(string n){return !n.StartsWith("Discord",StringComparison.OrdinalIgnoreCase);}
 public static Dev FindQuiet(string ear,Settings s){var all=Wasapi.Devices(false);IMMDevice d;string def=null;if(Wasapi.Enum().GetDefaultAudioEndpoint(0,1,out d)>=0)d.GetId(out def);
  var ok=all.Where(x=>!x.Virtual&&x.Id!=ear&&x.Id!=def&&(x.Id==s.QuietId||!Mixer.Sessions(x.Id).Any(a=>a.Active&&a.Pid!=0&&a.Name!="audiodg"))).ToList();return ok.FirstOrDefault(x=>x.Id==s.QuietId)??ok.FirstOrDefault(x=>x.Adapter.Contains("High Definition Audio")&&!x.Adapter.Contains("Realtek"))??ok.FirstOrDefault();}
 public void Sync(List<Want> wants,string ear){
  wants=wants.Where(w=>CanSplit(w.Name)).ToList();Problem=null;Waiting.Clear();
  if(wants.Count==0&&S.Routed.Count==0&&S.QuietId==null)return;
  if(wants.Count>0&&!Wasapi.Win11){Problem="A separate stream volume for one app needs Windows 11.";wants.Clear();}
  Dev q=wants.Count==0||ear==null?null:FindQuiet(ear,S);
  if(wants.Count>0&&q==null){Problem="Separate stream volume needs a spare sound output, like a monitor's speakers, and Nabra can't find one.";wants.Clear();}
  if(q!=null&&S.QuietId!=q.Id){Unquiet();S.QuietWasMuted=Route.Muted(q.Id);S.QuietId=q.Id;S.Save();StartWatch();}
  if(q!=null){StartWatch();if(!Route.Muted(q.Id))Route.Mute(q.Id,true);}
  var on=new List<KeyValuePair<string,App>>();foreach(var d in Wasapi.Devices(false))foreach(var a in Mixer.Sessions(d.Id))if(a.Pid!=0)on.Add(new KeyValuePair<string,App>(d.Id,a));
  foreach(var name in S.Routed.Keys.Where(k=>!wants.Any(w=>w.Name==k)).ToList()){var pids=on.Where(x=>x.Value.Name==name).Select(x=>x.Value.Pid).Distinct().ToList();if(pids.Count==0)continue;Bus.Keep(new int[0]);var r=S.Routed[name];Mixer.Set(new[]{name},r.Level,false);foreach(int p in pids)Route.Set(p,r.Prev);lock(S)S.Routed.Remove(name);vol.Remove(name);asked.Remove(name);S.Save();}
  if(q==null){Bus.Stop();if(S.QuietId!=null){Unquiet();S.Save();}return;}
  Bus.Start(ear);var live=new List<int>();var plan=new List<Action>();
  foreach(var w0 in wants){var w=w0;var mine=on.Where(x=>x.Value.Name==w.Name).ToList();if(mine.Count==0)continue;RouteInfo r;string full=Route.Full(q.Id);
   if(!S.Routed.TryGetValue(w.Name,out r)){r=new RouteInfo{Prev=Route.Get(mine[0].Value.Pid),Level=w.You};lock(S)S.Routed[w.Name]=r;S.Save();}r.Level=w.You;
   if(!asked.ContainsKey(w.Name)){asked[w.Name]=DateTime.UtcNow;foreach(int p in mine.Select(x=>x.Value.Pid).Distinct())Route.Set(p,full);continue;}
   bool here=mine.Any(x=>x.Key==q.Id),away=mine.Any(x=>x.Key!=q.Id&&x.Value.Active);
   if(!here||away){vol.Remove(w.Name);if(Math.Abs(mine.Max(x=>x.Value.Volume)-w.You)>.004)Mixer.Set(new[]{w.Name},w.You,false);if(away&&(DateTime.UtcNow-asked[w.Name]).TotalSeconds>3)Waiting.Add(w.Name);continue;}
   float st=Math.Max(Floor,w.Stream),old;var roots=Route.Roots(mine.Where(x=>x.Key==q.Id&&x.Value.Active).Select(x=>x.Value.Pid).Distinct().ToList());live.AddRange(roots);
   float now=mine.Where(x=>x.Key==q.Id).Select(x=>x.Value.Volume).DefaultIfEmpty(1).Max();bool change=!vol.TryGetValue(w.Name,out old)||Math.Abs(now-st)>st*.02f+1e-5f;
   plan.Add(()=>{foreach(int p in roots)Bus.Add(p);if(change){foreach(int p in roots)Bus.Cut(p);Thread.Sleep(30);Mixer.Set(new[]{w.Name},st,false);vol[w.Name]=st;Thread.Sleep(90);}foreach(int p in roots)Bus.Gain(p,w.You/st,w.You);});}
  Bus.Keep(live);foreach(var a in plan)a();}
 void Unquiet(){if(S.QuietId!=null)Route.Mute(S.QuietId,S.QuietWasMuted);S.QuietId=null;}
 public void Release(){Bus.Stop();Recover(S);}
 // Puts apps and devices back the way they were. Apps that aren't running are fixed next time they show up.
 public static void Recover(Settings s){var apps=Wasapi.Devices(false).SelectMany(d=>Mixer.Sessions(d.Id)).Where(a=>a.Pid!=0).ToList();foreach(var k in s.Routed.Keys.ToList()){var pids=apps.Where(a=>a.Name==k).Select(a=>a.Pid).Distinct().ToList();if(pids.Count==0)continue;Mixer.Set(new[]{k},s.Routed[k].Level,false);foreach(int p in pids)Route.Set(p,s.Routed[k].Prev);lock(s)s.Routed.Remove(k);}if(s.QuietId!=null){Route.Mute(s.QuietId,s.QuietWasMuted);s.QuietId=null;}s.Save();}
 bool watching;void StartWatch(){if(watching||S.InMemory)return;watching=true;try{Process.Start(new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName,"--watch "+Process.GetCurrentProcess().Id){UseShellExecute=false,CreateNoWindow=true});}catch{}}
 public static void Watch(int pid){try{Process.GetProcessById(pid).WaitForExit();}catch{}Thread.Sleep(300);var s=Settings.Load();if(s.Routed.Count>0||s.QuietId!=null)Recover(s);}
}}
