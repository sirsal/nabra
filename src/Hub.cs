using System;using System.Collections.Generic;using System.Diagnostics;using System.IO;using System.Linq;using System.Runtime.InteropServices;using System.Security.Cryptography;using System.Threading;
namespace Nabra{
// Keeps Nabra's own devices plugged in and plays what arrives on them to your headphones.
public class Hub{
 public const string MicId="nabra:mic";public static readonly string[] Speakers={"game","chat","mix"},Choices={"game","chat","mix","stream"};public readonly StreamMix Stream;public Hub(){Stream=new StreamMix(Usb["stream"]);}
 public readonly Usb Usb=new Usb();public readonly PrivateBus Bus=new PrivateBus();readonly AutoResetEvent wake=new AutoResetEvent(false);volatile string[] want=new string[0];volatile string ear;volatile bool stop,force;Thread t;DateTime quiet=DateTime.UtcNow;readonly Dictionary<int,float> gain=new Dictionary<int,float>();public volatile bool Ready;
 public string Error{get{return Usb.Error;}}public readonly Follow Win=new Follow();int calm;
 public static Dev Mic{get{return new Dev{Id=MicId,Name="Nabra Mic",Desc="Nabra Mic",Adapter="Nabra Mic",Label="Nabra Mic"};}}
 public void Set(IEnumerable<string> devices,bool mic,string headphones){var w=devices.Where(Choices.Contains).ToList();if(mic)w.Add("mic");ear=headphones;if(!w.SequenceEqual(want)){want=w.ToArray();force=true;}wake.Set();}
 public void Start(){if(t!=null)return;foreach(var d in Usb.All)if(!d.Mic)d.Started=()=>wake.Set();Stream.Start();t=new Thread(Run);t.IsBackground=true;t.SetApartmentState(ApartmentState.MTA);t.Start();}
 void Run(){int bad=0;while(!stop){try{if(Usb.Installed){var w=want;bool lost=w.Any(k=>Usb[k].Link==null);if(force||lost&&bad<4){force=false;Win.Before();if(!Usb.Want(w))bad++;else bad=0;Ready=true;/* The new sound cards show up over the next seconds, each trying to become the default. */for(int i=0,ok=0;i<48&&ok<16&&!stop&&!force&&w.Length>0;i++){Play();if(Win.Settle())ok++;else ok=Math.Min(ok,12);wake.WaitOne(250);}calm=0;}
    else if(!lost&&++calm%5==0)Win.Watch();}
   Play();}catch(Exception){bad++;}wake.WaitOne(400);}
  Stream.Stop();Bus.Stop();try{if(Usb.Installed){if(Usb.All.Any(d=>d.Link!=null))try{Win.Leave();}catch{}Usb.Stop();}}catch{}}
 // The headphones are only kept open while something is really playing.
 void Play(){var e=ear;bool on=e!=null&&Usb.All.Any(d=>!d.Mic&&d.Busy);if(on)quiet=DateTime.UtcNow;if(e==null||!on&&(DateTime.UtcNow-quiet).TotalSeconds>4){if(Bus.Device!=null)Bus.Stop();return;}if(!on||Bus.Device==e)return;Bus.Start(e);foreach(var d in Usb.All)if(!d.Mic){Bus.Feed(d.No,d.R);float g;lock(gain)if(!gain.TryGetValue(d.No,out g))g=1;Bus.Gain(d.No,g,g>1.001f?1/g:1);}}
 // Lets a device be louder for you than for the stream: the app plays at the stream's level and this makes up the difference.
 public void Gain(string key,float g,float limit){var d=Usb[key];lock(gain)gain[d.No]=g;Bus.Gain(d.No,g,limit);}
 public void Cut(string key){Bus.Cut(Usb[key].No);}
 public void Stop(){stop=true;wake.Set();if(t!=null)t.Join(6000);}
}
// Everything the audience should hear as one "microphone": your finished voice plus every app at its stream volume.
// OBS, Streamlabs and the like only need this one device.
public class StreamMix{
 readonly UsbDev dev;public readonly Ring Voice=new Ring(1,1440,2880);Ring pc=new Ring(2,1440,2880);volatile bool stop;bool want{get{return dev.Playing;}}public volatile string Error;Thread b;
 public StreamMix(UsbDev d){dev=d;d.Pull=Fill;}public bool Live{get{return dev.Playing;}}
 public void Start(){if(b!=null)return;b=Go(Listen);}public void Stop(){stop=true;}
 static Thread Go(Action f){var t=new Thread(()=>{int i=0;Wasapi.AvSetMmThreadCharacteristicsW("Pro Audio",ref i);f();});t.IsBackground=true;t.Priority=ThreadPriority.Highest;t.SetApartmentState(ApartmentState.MTA);t.Start();return t;}
 // The device asks for each piece itself, at its own steady pace. Mixing on a clock of our own made the pitch waver.
 float[] v=new float[2400];
 void Fill(float[] x,int n){if(v.Length<n)v=new float[n];pc.Read(x,n);Voice.Read(v,n);for(int i=0;i<n;i++)for(int c=0;c<2;c++){float y=x[i*2+c]+v[i],m=Math.Abs(y);/* gentle ceiling instead of clipping when voice and game are both loud */if(m>.7f)y=Math.Sign(y)*(.7f+.28f*(float)Math.Tanh((m-.7f)/.28f));x[i*2+c]=y;}}
 void Listen(){while(!stop){if(!want){Thread.Sleep(60);continue;}try{using(var ev=new AutoResetEvent(false)){var c=Wasapi.OpenShareCapture(Process.GetCurrentProcess().Id,false,Wasapi.EVENT);Wasapi.Ok(c.SetEventHandle(ev.SafeWaitHandle.DangerousGetHandle()));object o;Wasapi.Ok(c.GetService(ref Wasapi.CC,out o));var cc=(IAudioCaptureClient)o;Wasapi.Ok(c.Start());Error=null;var q=new float[19200];try{while(!stop&&want){ev.WaitOne(200);uint k;Wasapi.Ok(cc.GetNextPacketSize(out k));while(k>0){IntPtr p;uint n,f;ulong x,y;Wasapi.Ok(cc.GetBuffer(out p,out n,out f,out x,out y));int m=(int)Math.Min(n,9600u);if((f&2)!=0)Array.Clear(q,0,m*2);else Marshal.Copy(p,q,0,m*2);cc.ReleaseBuffer(n);pc.Write(q,m);Wasapi.Ok(cc.GetNextPacketSize(out k));}}}finally{c.Stop();}}}catch(Exception e){Error=e.Message.Trim();Thread.Sleep(500);}}}
}
// Installs the free USBip driver that comes with Nabra, exactly the file its author published.
public static class Driver{
 const string Sum="38cad6d4432b52d5bb9409d9ad03b72fdffc4ada4cd3a48fbeca1a2752a8518a";
 public static string File{get{return Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location),"driver","USBip-0.9.8.1-x64.exe");}}
 // null = installed, otherwise what went wrong.
 public static string Install(){if(!System.IO.File.Exists(File))return "The driver file is missing. Download Nabra again and keep the \u201Cdriver\u201D folder next to it.";
  // Held open while it runs, so nothing can swap the file after it was checked.
  using(var f=new FileStream(File,FileMode.Open,FileAccess.Read,FileShare.Read)){string h;using(var s=SHA256.Create())h=string.Concat(s.ComputeHash(f).Select(b=>b.ToString("x2")));if(h!=Sum)return "The driver file is damaged. Download Nabra again.";
   try{var p=Process.Start(new ProcessStartInfo(File,"/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /COMPONENTS=\"main,client\" /TASKS=\"vcredist\""){UseShellExecute=true,Verb="runas"});p.WaitForExit(300000);}catch(System.ComponentModel.Win32Exception){return "You said no to the Windows question, so nothing was installed.";}}
  return Usb.Installed?null:"The driver didn't install. Restart Windows and try again.";}
}
}
