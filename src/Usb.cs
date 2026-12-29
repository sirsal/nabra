using System;using System.Collections.Generic;using System.Diagnostics;using System.IO;using System.Linq;using System.Net;using System.Net.Sockets;using System.Runtime.InteropServices;using System.Text;using System.Threading;
namespace Nabra{
// Nabra's own sound devices (Nabra Gaming, Nabra Chat, Nabra Mix, Nabra Mic). To Windows they are USB sound cards.
// The USBip driver carries the USB traffic to this small server, which only answers this PC.
[ComImport,Guid("f8679f50-850a-41cf-9c72-430f290290c8"),InterfaceType(1)]interface IPolicyConfig{void a1();void a2();void a3();void a4();void a5();void a6();void a7();void a8();void a9();void a10();[PreserveSig]int SetDefault([MarshalAs(UnmanagedType.LPWStr)]string id,int role);}
[ComImport,Guid("870af99c-171d-4f9e-af0d-e63df40c2bc9")]class PolicyConfig{}
// Which mic and headphones Windows itself uses. Nabra's devices leave with Nabra, so on every update or restart Windows falls back to something else.
// This remembers what you had and puts it back as soon as the devices return. It never takes a place you did not give it.
// Four places: sound, call sound, mic, call mic. A choice is a device's id, or "nabra:" and the name for one of Nabra's own.
public class Follow{
 public const string Own="nabra:";public volatile bool Auto=true;public string[] Choice=new string[4];public Action Changed;public string Ear,Mic;readonly string[] was=new string[4],seen=new string[4];readonly bool[] due=new bool[4];
 public Func<int,string> Now=RealNow;public Action<int,string> Put=RealPut;public Func<string,string> Ours=RealOurs;public Func<string,int,string> Live=RealLive;
 static string RealNow(int i){IMMDevice d;string s=null;if(Wasapi.Enum().GetDefaultAudioEndpoint(i/2,i%2*2,out d)>=0)d.GetId(out s);return s;}
 // Role 0 (console) and 1 (multimedia) move together, 2 is for calls.
 static void RealPut(int i,string id){var p=(IPolicyConfig)(object)new PolicyConfig();if(i%2==0){p.SetDefault(id,0);p.SetDefault(id,1);}else p.SetDefault(id,2);}
 static string RealOurs(string id){IMMDevice d;return id!=null&&Wasapi.Enum().GetDevice(id,out d)>=0?Wasapi.Describe(d,false).NabraName:null;}
 static string RealLive(string c,int i){var d=Wasapi.Devices(i>1).FirstOrDefault(x=>c.StartsWith(Own)?x.NabraName==c.Substring(Own.Length):x.Id==c);return d==null?null:d.Id;}
 string Goal(int i){var c=Auto?Choice[i]:null;return c==null?null:Live(c,i);}
 // Remember how things stand just before Nabra's devices are plugged in.
 public void Before(){lock(this)for(int i=0;i<4;i++){was[i]=Now(i);seen[i]=null;}}
 // Called while the new devices show up. true = everything is where it belongs.
 public bool Settle(){lock(this){bool ok=true;for(int i=0;i<4;i++){string n=Now(i),g=Goal(i);if(g==null){/* Windows makes a newly plugged sound card the default one. Nabra's devices must not take that place on their own. */if(Auto&&Choice[i]!=null)ok=false;if(was[i]!=null&&n!=was[i]&&Ours(was[i])==null&&Ours(n)!=null){Put(i,was[i]);ok=false;}}else{due[i]=false;if(n!=g){Put(i,g);ok=false;}}}return ok;}}
 // Every few seconds while all is calm. What you pick in Windows becomes the choice, but a device Windows only falls back to does not.
 public void Watch(){if(!Auto)return;bool news=false;lock(this)for(int i=0;i<4;i++){string n=Now(i);if(n==null||n==seen[i]&&!due[i])continue;var c=Choice[i];if(c!=null){string g=Live(c,i);if(g==null){due[i]=true;continue;}if(due[i]){due[i]=false;if(n!=g)Put(i,g);seen[i]=g;continue;}}
   string o=Ours(n),k=o==null?n:Own+o;seen[i]=n;if(k!=c){Choice[i]=k;news=true;}}if(news&&Changed!=null)Changed();}
 // You picked a mic or headphones inside Nabra. Sound that already goes to a Nabra device stays there, because that one plays to your headphones.
 public void Pick(bool mic,string c){if(!Auto||c==null)return;lock(this)for(int i=mic?2:0;i<(mic?4:2);i++){if(!mic&&(Choice[i]??"").StartsWith(Own))continue;Choice[i]=c;due[i]=true;}if(Changed!=null)Changed();}
 // Nabra closes: hand Windows the real mic and headphones first, so nothing goes silent meanwhile. The choice stays remembered.
 public void Leave(){lock(this)for(int i=0;i<4;i++){if(Ours(Now(i))==null)continue;string r=i<2?Ear:Mic;if(r!=null&&(r=Live(r,i))!=null)Put(i,r);}}
}
public class UsbDev{
 public readonly string Key,Name;public readonly int No,Ch;public readonly bool Mic;public readonly Ring R;public volatile bool Playing,Here;public Action<float[],int> Sink,Pull;public Action Started;internal volatile Socket Link;/* open only while Nabra itself is plugging this device in */internal volatile bool Door;
 readonly byte[] dev,cfg;byte conf,alt;const int Rate=48000;public int Frame{get{return 3*Ch;}}
 public UsbDev(int no,string key,string name,bool mic,int channels=2){No=no;Key=key;Name=name;Mic=mic;Ch=channels;R=new Ring(Ch,1440,2880);int max=48*Frame;
  dev=new byte[]{18,1,0x10,1,0,0,0,64,0xFF,0xFF,(byte)no,0x4E,1,0,1,2,3,1};var c=new List<byte>();Action<byte[]> a=x=>c.AddRange(x);byte ch=(byte)Ch,map=(byte)(Ch==1?0:3);
  a(new byte[]{9,2,0,0,2,1,0,0x80,50});a(new byte[]{9,4,0,0,0,1,1,0,0});a(new byte[]{9,0x24,1,0,1,30,0,1,1});
  // Sound comes in at one terminal and leaves at the other: USB to speakers, or a line input to USB.
  // It must not say "microphone": Windows then runs its own noise removal over a voice that is already clean.
  a(new byte[]{12,0x24,2,1,(byte)(mic?3:1),(byte)(mic?6:1),0,ch,map,0,0,0});a(new byte[]{9,0x24,3,2,1,(byte)(mic?1:3),0,1,0});
  a(new byte[]{9,4,1,0,0,1,2,0,0});a(new byte[]{9,4,1,1,1,1,2,0,0});a(new byte[]{7,0x24,1,(byte)(mic?2:1),1,1,0});a(new byte[]{11,0x24,2,1,ch,3,24,1,Rate&255,Rate>>8&255,Rate>>16});
  a(new byte[]{9,5,(byte)(mic?0x81:1),(byte)(mic?0x0D:9),(byte)max,(byte)(max>>8),1,0,0});a(new byte[]{7,0x25,1,0,0,0,0});c[2]=(byte)c.Count;c[3]=(byte)(c.Count>>8);cfg=c.ToArray();}
 static byte[] Str(string s){var t=Encoding.Unicode.GetBytes(s);return new byte[]{(byte)(t.Length+2),3}.Concat(t).ToArray();}
 public string Bus{get{return "1-"+No;}}
 // What a USB/IP server says about a device.
 public byte[] Info(){var b=new byte[312];Encoding.ASCII.GetBytes("/nabra/"+Key).CopyTo(b,0);Encoding.ASCII.GetBytes(Bus).CopyTo(b,256);Usb.Put(b,288,1);Usb.Put(b,292,No);Usb.Put(b,296,2);b[300]=dev[9];b[301]=dev[8];b[302]=dev[11];b[303]=dev[10];b[304]=dev[13];b[305]=dev[12];b[309]=1;b[310]=1;b[311]=2;return b;}
 // Answers the questions Windows asks while setting a device up. null means "not supported".
 public byte[] Control(byte[] s){int type=s[0],req=s[1],val=s[2]|s[3]<<8,idx=s[4]|s[5]<<8;var none=new byte[0];
  if((type&0x60)==0)switch(req){
   case 6:int t=val>>8,n=val&255;if(t==1)return dev;if(t==2&&n==0)return cfg;if(t==3)return n==0?new byte[]{4,3,9,4}:n==1?Str("Nabra"):n==2?Str(Name):n==3?Str("NABRA"+Key.ToUpperInvariant()):null;return null;
   case 9:conf=(byte)val;alt=0;Playing=false;return none;case 8:return new[]{conf};case 11:if((idx&255)>1||val>1)return null;if((idx&255)==1){alt=(byte)val;Playing=alt==1;R.Ending=alt==0;if(alt==1&&Started!=null)Started();}return none;case 10:return new[]{(idx&255)==1?alt:(byte)0};
   case 0:case 12:return new byte[2];case 1:case 3:case 5:return none;default:return null;}
  if((type&0x1F)==2&&val>>8==1)return req==1?none:req==0x84?new byte[]{1,0,0}:new byte[]{Rate&255,Rate>>8&255,Rate>>16};return null;}
 float[] buf=new float[960];
 // Windows can keep a device open long after the last sound, so what counts is whether sound data still arrives.
 int at0;public bool Busy{get{return Playing&&unchecked(Environment.TickCount-at0)<1000;}}
 public void Took(byte[] b,int at,int bytes){int n=bytes/6,now=Environment.TickCount;bool woke=unchecked(now-at0)>=500;at0=now;if(woke&&Started!=null)Started();if(buf.Length<n*2)buf=new float[n*2];for(int i=0;i<n*2;i++,at+=3)buf[i]=(b[at]<<8|b[at+1]<<16|b[at+2]<<24)/2147483648f;R.Write(buf,n);var s=Sink;if(s!=null)s(buf,n);}
 public void Give(byte[] b,int at,int n){var x=new float[n*Ch];var u=Pull;if(u!=null)u(x,n);else R.Read(x,n);for(int i=0;i<n*Ch;i++,at+=3){int v=(int)(Math.Max(-1f,Math.Min(1f,x[i]))*8388607);b[at]=(byte)v;b[at+1]=(byte)(v>>8);b[at+2]=(byte)(v>>16);}}
}
public class Usb{
 [DllImport("winmm.dll")]static extern int timeBeginPeriod(int ms);[DllImport("winmm.dll")]static extern int timeEndPeriod(int ms);
 public readonly UsbDev[] All={new UsbDev(1,"game","Nabra Gaming",false),new UsbDev(2,"chat","Nabra Chat",false),new UsbDev(3,"mix","Nabra Mix",false),new UsbDev(5,"mic","Nabra Mic",true,1),new UsbDev(6,"stream","Nabra Stream",true)};
 TcpListener server;public int Port;volatile bool stop;public volatile string Error;readonly object busy=new object();
 public static void Put(byte[] b,int at,int v){b[at]=(byte)(v>>24);b[at+1]=(byte)(v>>16);b[at+2]=(byte)(v>>8);b[at+3]=(byte)v;}static int Get(byte[] b,int at){return b[at]<<24|b[at+1]<<16|b[at+2]<<8|b[at+3];}
 public static string Tool{get{var p=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"USBip","usbip.exe");return File.Exists(p)?p:null;}}
 public static bool Pretend;public static bool Installed{get{return !Pretend&&Tool!=null;}}
 public UsbDev this[string k]{get{return All.First(d=>d.Key==k);}}
 public void Start(){if(server!=null)return;stop=false;for(int p=37240;p<37250&&server==null;p++)try{var l=new TcpListener(IPAddress.Loopback,p){ExclusiveAddressUse=true};l.Start();server=l;Port=p;}catch(SocketException){}if(server==null)throw new IOException("no free port");
  var t=new Thread(()=>{while(!stop)try{var s=server.AcceptSocket();s.NoDelay=true;var c=new Thread(()=>{try{Serve(s);}catch(Exception){}finally{s.Close();}});c.IsBackground=true;c.Start();}catch{if(stop)return;Thread.Sleep(50);}});t.IsBackground=true;t.Start();}
 // Which program holds the other end. The USBip driver connects from inside Windows itself, and that is always process 4, so another program can't ask for your voice here.
 [DllImport("iphlpapi.dll")]static extern int GetExtendedTcpTable(byte[] t,ref int size,bool sort,int family,int kind,int zero);
 public static int Owner(Socket s){int far=((IPEndPoint)s.RemoteEndPoint).Port,near=((IPEndPoint)s.LocalEndPoint).Port,size=1<<16;for(int k=0;k<6;k++){var t=new byte[size];int r=GetExtendedTcpTable(t,ref size,false,2,5,0);if(r==122){size+=8192;continue;}if(r!=0)return -1;int n=BitConverter.ToInt32(t,0);Func<int,int> port=at=>t[at]<<8|t[at+1];
   for(int i=0;i<n;i++){int at=4+i*24;if(port(at+8)==far&&port(at+16)==near&&t[at+4]==127&&t[at+12]==127)return BitConverter.ToInt32(t,at+20);}return -1;}return -1;}
 static bool Fill(Socket s,byte[] b,int n){int k=0;while(k<n){int r=s.Receive(b,k,n-k,SocketFlags.None);if(r<=0)return false;k+=r;}return true;}
 static void Send(Socket s,byte[] b,int n){lock(s){int k=0;while(k<n)k+=s.Send(b,k,n-k,SocketFlags.None);}}
 void Serve(Socket s){s.ReceiveTimeout=5000;var h=new byte[8];if(!Fill(s,h,8)||h[0]!=1||h[1]!=0x11)return;var o=new byte[8];o[0]=1;o[1]=0x11;o[3]=(byte)(h[3]);
  if(h[2]==0x80&&h[3]==5){var m=new List<byte>(o);m.AddRange(new byte[]{0,0,0,(byte)All.Length});foreach(var d in All){m.AddRange(d.Info());m.AddRange(new byte[]{1,1,0,0,1,2,0,0});}Send(s,m.ToArray(),m.Count);return;}
  if(h[2]!=0x80||h[3]!=3)return;var id=new byte[32];if(!Fill(s,id,32))return;var bus=Encoding.ASCII.GetString(id).TrimEnd('\0');var dev=All.FirstOrDefault(d=>d.Bus==bus&&d.Link==null&&d.Door);if(dev==null||Owner(s)!=4){o[7]=1;Send(s,o,8);return;}dev.Door=false;Send(s,o.Concat(dev.Info()).ToArray(),320);s.ReceiveTimeout=0;dev.Link=s;try{Talk(s,dev);}finally{dev.Playing=false;dev.R.Ending=true;dev.Link=null;}}
 class Job{public int Seq,Len,Packs;public byte[] Desc;public long Due;}
 // One device's traffic. Sound packets are answered at the speed a real sound card would, which is what sets its clock.
 void Talk(Socket s,UsbDev d){var q=new Queue<Job>();var wake=new AutoResetEvent(false);bool end=false;long next=0,ms=Stopwatch.Frequency/1000;
  var pace=new Thread(()=>{int ti=0;Wasapi.AvSetMmThreadCharacteristicsW("Pro Audio",ref ti);bool fine=false;try{while(!end){Job j=null;lock(q)if(q.Count>0)j=q.Peek();if(j==null){if(!wake.WaitOne(400)&&fine){timeEndPeriod(1);fine=false;}continue;}if(!fine){timeBeginPeriod(1);fine=true;}
    long left=(j.Due-Stopwatch.GetTimestamp())/ms;if(left>0){Thread.Sleep((int)Math.Min(left,20));continue;}lock(q){if(q.Count==0||q.Peek()!=j)continue;q.Dequeue();}Answer(s,d,j);}}catch(Exception){try{s.Close();}catch{}}finally{if(fine)timeEndPeriod(1);}});
  pace.IsBackground=true;pace.Priority=ThreadPriority.Highest;pace.Start();var h=new byte[48];var data=new byte[65536];
  try{while(Fill(s,h,48)){int cmd=Get(h,0),seq=Get(h,4),dir=Get(h,12),ep=Get(h,16);
    if(cmd==2){int target=Get(h,20);bool had=false;lock(q){var keep=q.Where(j=>j.Seq!=target).ToList();had=keep.Count<q.Count;if(had){q.Clear();foreach(var j in keep)q.Enqueue(j);}}var r=new byte[48];Put(r,0,4);Put(r,4,seq);Put(r,20,had?-104:0);Send(s,r,48);continue;}
    if(cmd!=1)return;int len=Get(h,24),packs=Get(h,32);if(len<0||len>1<<20||packs>1024)return;if(data.Length<len)data=new byte[len];if(dir==0&&len>0&&!Fill(s,data,len))return;
    if(ep==0){var a=d.Control(h.Skip(40).Take(8).ToArray());int n=a==null||dir==0?0:Math.Min(a.Length,len);var r=new byte[48+n];Put(r,0,3);Put(r,4,seq);Put(r,20,a==null?-32:0);Put(r,24,dir==0&&a!=null?len:n);Put(r,32,-1);if(n>0)Array.Copy(a,0,r,48,n);Send(s,r,r.Length);continue;}
    if(packs<=0){var r=new byte[48];Put(r,0,3);Put(r,4,seq);Put(r,20,-32);Put(r,32,-1);Send(s,r,48);continue;}
    var desc=new byte[packs*16];if(!Fill(s,desc,desc.Length))return;if(!d.Mic&&dir==0)for(int i=0;i<packs;i++){int off=Get(desc,i*16),k=Get(desc,i*16+4);if(off>=0&&k>0&&off+k<=len)d.Took(data,off,k);}
    long now=Stopwatch.GetTimestamp();if(next<now)next=now;next+=packs*ms;lock(q)q.Enqueue(new Job{Seq=seq,Len=len,Packs=packs,Desc=desc,Due=next});wake.Set();}}
  finally{end=true;wake.Set();}}
 void Answer(Socket s,UsbDev d,Job j){int fr=d.Frame*48,total=0;for(int i=0;i<j.Packs;i++){int k=Get(j.Desc,i*16+4);if(d.Mic)k=Math.Min(k,fr);Put(j.Desc,i*16+8,k);Put(j.Desc,i*16+12,0);total+=k;}
  int body=d.Mic?total:0;var r=new byte[48+body+j.Desc.Length];Put(r,0,3);Put(r,4,j.Seq);Put(r,24,total);Put(r,32,j.Packs);if(d.Mic)d.Give(r,48,total/d.Frame);Array.Copy(j.Desc,0,r,48+body,j.Desc.Length);Send(s,r,r.Length);}
 string Run(string args,int wait=15000){var p=new Process{StartInfo=new ProcessStartInfo(Tool,"-t "+Port+" "+args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true}};var o=new StringBuilder();DataReceivedEventHandler f=(a,b)=>{if(b.Data!=null)lock(o)o.AppendLine(b.Data);};p.OutputDataReceived+=f;p.ErrorDataReceived+=f;p.Start();p.BeginOutputReadLine();p.BeginErrorReadLine();if(!p.WaitForExit(wait)){try{p.Kill();}catch{}return "timeout";}p.WaitForExit();lock(o)return p.ExitCode==0?"":"error "+p.ExitCode+" "+o.ToString().Trim();}
 // Plugs in the devices that are wanted and unplugs the rest.
 public bool Want(ICollection<string> keys){lock(busy){if(!Installed)return false;Error=null;foreach(var d in All){bool on=keys.Contains(d.Key);if(on&&d.Link==null){Start();string e;d.Door=true;try{e=Run("attach -r 127.0.0.1 -b "+d.Bus+" --once");}finally{d.Door=false;}if(e!="")Error=e;}else if(!on&&d.Link!=null)Unplug(d);d.Here=on&&d.Link!=null;}return Error==null;}}
 void Unplug(UsbDev d){var l=d.Link;d.Here=false;Detach(d);for(int i=0;i<40&&d.Link!=null;i++)Thread.Sleep(50);if(d.Link!=null)try{l.Close();}catch{}}
 void Detach(UsbDev d){int port=0;foreach(var line in List().Split('\n')){var m=System.Text.RegularExpressions.Regex.Match(line,@"^\s*Port\s+(\d+)");if(m.Success)port=int.Parse(m.Groups[1].Value);if(port>0&&line.Contains("127.0.0.1:"+Port+"/"+d.Bus)){Run("detach -p "+port);return;}}}
 public string List(){var p=Process.Start(new ProcessStartInfo(Tool,"port"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true});string s=p.StandardOutput.ReadToEnd();p.WaitForExit(5000);return s;}
 public void Stop(){lock(busy){if(server==null)return;foreach(var d in All)if(d.Link!=null)Unplug(d);stop=true;server.Stop();server=null;}}
}
}
