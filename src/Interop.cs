using System;using System.Collections.Generic;using System.Runtime.InteropServices;using System.Threading;
namespace Nabra{
[ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]class MMDeviceEnumerator{}
[ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(1)]interface IMMDeviceEnumerator{[PreserveSig]int EnumAudioEndpoints(int flow,int mask,out IMMDeviceCollection c);[PreserveSig]int GetDefaultAudioEndpoint(int flow,int role,out IMMDevice d);[PreserveSig]int GetDevice([MarshalAs(UnmanagedType.LPWStr)]string id,out IMMDevice d);}
[ComImport,Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E"),InterfaceType(1)]interface IMMDeviceCollection{[PreserveSig]int GetCount(out int n);[PreserveSig]int Item(int i,out IMMDevice d);}
[ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(1)]interface IMMDevice{[PreserveSig]int Activate(ref Guid g,int ctx,IntPtr p,[MarshalAs(UnmanagedType.IUnknown)]out object o);[PreserveSig]int OpenPropertyStore(int access,out IPropertyStore s);[PreserveSig]int GetId([MarshalAs(UnmanagedType.LPWStr)]out string id);}
[StructLayout(LayoutKind.Sequential)]struct PropKey{public Guid F;public int P;}
[StructLayout(LayoutKind.Sequential)]struct PropVar{public ushort vt;public ushort a,b,c;public IntPtr p;public IntPtr q;}
[ComImport,Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99"),InterfaceType(1)]interface IPropertyStore{[PreserveSig]int GetCount(out int n);[PreserveSig]int GetAt(int i,out PropKey k);[PreserveSig]int GetValue(ref PropKey k,out PropVar v);}
[ComImport,Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2"),InterfaceType(1)]interface IAudioClient{
[PreserveSig]int Initialize(int share,uint flags,long dur,long per,IntPtr fmt,IntPtr g);[PreserveSig]int GetBufferSize(out uint n);[PreserveSig]int GetStreamLatency(out long l);[PreserveSig]int GetCurrentPadding(out uint n);[PreserveSig]int IsFormatSupported(int s,IntPtr f,out IntPtr c);[PreserveSig]int GetMixFormat(out IntPtr f);[PreserveSig]int GetDevicePeriod(out long d,out long m);[PreserveSig]int Start();[PreserveSig]int Stop();[PreserveSig]int Reset();[PreserveSig]int SetEventHandle(IntPtr h);[PreserveSig]int GetService(ref Guid g,[MarshalAs(UnmanagedType.IUnknown)]out object o);}
[ComImport,Guid("F294ACFC-3146-4483-A7BF-ADDCA7C260E2"),InterfaceType(1)]interface IAudioRenderClient{[PreserveSig]int GetBuffer(uint n,out IntPtr p);[PreserveSig]int ReleaseBuffer(uint n,uint f);}
[ComImport,Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317"),InterfaceType(1)]interface IAudioCaptureClient{[PreserveSig]int GetBuffer(out IntPtr p,out uint n,out uint f,out ulong a,out ulong b);[PreserveSig]int ReleaseBuffer(uint n);[PreserveSig]int GetNextPacketSize(out uint n);}
[ComImport,Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"),InterfaceType(1)]interface IAudioSessionManager2{[PreserveSig]int a(IntPtr x,int y,out IntPtr z);[PreserveSig]int b(IntPtr x,int y,out IntPtr z);[PreserveSig]int GetSessionEnumerator(out IAudioSessionEnumerator e);}
[ComImport,Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"),InterfaceType(1)]interface IAudioSessionEnumerator{[PreserveSig]int GetCount(out int n);[PreserveSig]int GetSession(int i,[MarshalAs(UnmanagedType.IUnknown)]out object s);}
[ComImport,Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d"),InterfaceType(1)]interface IAudioSessionControl2{[PreserveSig]int GetState(out int s);[PreserveSig]int n1(out IntPtr s);[PreserveSig]int n2(IntPtr a,IntPtr b);[PreserveSig]int n3(out IntPtr s);[PreserveSig]int n4(IntPtr a,IntPtr b);[PreserveSig]int n5(out Guid g);[PreserveSig]int n6(IntPtr a,IntPtr b);[PreserveSig]int n7(IntPtr a);[PreserveSig]int n8(IntPtr a);[PreserveSig]int n9(out IntPtr s);[PreserveSig]int n10(out IntPtr s);[PreserveSig]int GetProcessId(out uint p);}
[ComImport,Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"),InterfaceType(1)]interface IAudioMeterInformation{[PreserveSig]int GetPeakValue(out float p);}
[ComImport,Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"),InterfaceType(1)]interface ISimpleAudioVolume{[PreserveSig]int SetMasterVolume(float v,ref Guid g);[PreserveSig]int GetMasterVolume(out float v);[PreserveSig]int SetMute([MarshalAs(UnmanagedType.Bool)]bool m,ref Guid g);[PreserveSig]int GetMute([MarshalAs(UnmanagedType.Bool)]out bool m);}
[ComImport,Guid("94ea2b94-e9cc-49e0-c0ff-ee64ca8f5b90"),InterfaceType(1)]interface IAgileObject{}
[ComImport,Guid("72A22D78-CDE4-431D-B8CC-843A71199B6D"),InterfaceType(1)]interface IActivateOp{[PreserveSig]int GetActivateResult(out int hr,[MarshalAs(UnmanagedType.IUnknown)]out object o);}
[ComImport,Guid("41D949AB-9862-444A-80F6-C261334DA5EB"),InterfaceType(1)]interface IActivateDone{[PreserveSig]int ActivateCompleted(IActivateOp op);}
class ActivateDone:IActivateDone,IAgileObject{public ManualResetEvent E=new ManualResetEvent(false);public object O;public int Hr;public int ActivateCompleted(IActivateOp op){op.GetActivateResult(out Hr,out O);E.Set();return 0;}}

public class Dev{public string Id,Name,Desc,Adapter,Label;public bool Capture;
 // One of the sound devices Nabra makes itself.
 public bool Nabra{get{return NabraName!=null;}}
 // Windows puts "2- " in front when it has seen the same name before.
 public string NabraName{get{var m=System.Text.RegularExpressions.Regex.Match(Adapter??"","^(?:\\d+- ?)?(Nabra (?:Gaming|Chat|Mix|Mic|Stream))$");return m.Success?m.Groups[1].Value:null;}}
 public bool Virtual{get{string s=(Name??"").ToLowerInvariant();return Nabra||s.Contains("virtual")||s.Contains("cable")||s.Contains("voicemeeter")||s.Contains("vb-audio")||s.Contains("vaio");}}
 public override string ToString(){return Label??Name;}}

static class Wasapi{
 public const uint AUTOCONVERT=0x88000000u,EVENT=0x00040000u,LOOPBACK=0x00020000u;
 // Windows keeps a stream opened with this flag out of every loopback recording,
 // which is what Discord's "entire screen" audio is made of.
 public const uint PREVENT_LOOPBACK=0x01000000u;
 static Guid AC=new Guid("1CB9AD4C-DBFA-4c32-B178-C2F568A703B2");
 public static Guid RC=new Guid("F294ACFC-3146-4483-A7BF-ADDCA7C260E2"),CC=new Guid("C8ADBD64-E71E-48a0-A4DE-185C395CD317"),SM=new Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F");
 [DllImport("Mmdevapi.dll",ExactSpelling=true)]static extern int ActivateAudioInterfaceAsync([MarshalAs(UnmanagedType.LPWStr)]string id,ref Guid iid,IntPtr pv,IActivateDone h,out IActivateOp op);
 [DllImport("ole32.dll")]static extern int PropVariantClear(ref PropVar v);
 [DllImport("avrt.dll",CharSet=CharSet.Unicode)]public static extern IntPtr AvSetMmThreadCharacteristicsW(string t,ref int i);
 public static void Ok(int hr){if(hr<0)Marshal.ThrowExceptionForHR(hr);}
 public static IMMDeviceEnumerator Enum(){return (IMMDeviceEnumerator)(object)new MMDeviceEnumerator();}
 public static string Prop(IPropertyStore s,string g,int p){var k=new PropKey{F=new Guid(g),P=p};PropVar v;if(s.GetValue(ref k,out v)<0)return "";string r=v.vt==31?Marshal.PtrToStringUni(v.p):"";PropVariantClear(ref v);return r??"";}
 // The format the device itself runs at, not the one Windows mixes in.
 public static Dev Describe(IMMDevice d,bool cap){var x=new Dev{Capture=cap};d.GetId(out x.Id);IPropertyStore s;if(d.OpenPropertyStore(0,out s)>=0){x.Name=Prop(s,"a45c254e-df1c-4efd-8020-67d146a850e0",14);x.Desc=Prop(s,"a45c254e-df1c-4efd-8020-67d146a850e0",2);x.Adapter=Prop(s,"b3f8fa53-0004-438e-9003-51a46e139bfc",6);}if(Plain&&(x.Adapter==null||x.Adapter.IndexOf("Nabra")<0)){x.Adapter="USB Headset";x.Desc=cap?"Microphone":"Speakers";x.Name=x.Desc+" (USB Headset)";}return x;}
 public static bool Plain;// pictures for the website don't show what this PC really has
 public static List<Dev> Devices(bool capture){var r=new List<Dev>();IMMDeviceCollection c;if(Enum().EnumAudioEndpoints(capture?1:0,1,out c)<0)return r;int n;c.GetCount(out n);for(int i=0;i<n;i++){IMMDevice d;c.Item(i,out d);r.Add(Describe(d,capture));}return r;}
 public static IntPtr Format(int ch){int ba=ch*4;var p=Marshal.AllocHGlobal(18);Marshal.WriteInt16(p,0,3);Marshal.WriteInt16(p,2,(short)ch);Marshal.WriteInt32(p,4,48000);Marshal.WriteInt32(p,8,48000*ba);Marshal.WriteInt16(p,12,(short)ba);Marshal.WriteInt16(p,14,32);Marshal.WriteInt16(p,16,0);return p;}
 public static IAudioClient Open(string id){IMMDevice d;Ok(Enum().GetDevice(id,out d));object o;Ok(d.Activate(ref AC,23,IntPtr.Zero,out o));return (IAudioClient)o;}
 public static void Init(IAudioClient c,uint flags,int ms,int ch){var f=Format(ch);try{Ok(c.Initialize(0,flags,ms*10000L,0,f,IntPtr.Zero));}finally{Marshal.FreeHGlobal(f);}}
 // Windows 10 has neither the flag above nor separate copies that a screen share can't hear.
 public static readonly bool Win11=Build()>=22000;static int Build(){int n;try{using(var k=Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))return int.TryParse(k.GetValue("CurrentBuildNumber") as string,out n)?n:22000;}catch{return 22000;}}
 // Plays to a device, kept out of recordings where Windows can do that. Only "I don't know this flag" makes it try without.
 public static IAudioClient OpenPrivate(string id){var c=Open(id);try{Init(c,AUTOCONVERT|EVENT|PREVENT_LOOPBACK,40,2);return c;}catch(Exception x){int h=Marshal.GetHRForException(x);if(Win11||h!=unchecked((int)0x80070057)&&h!=unchecked((int)0x88890021))throw;}c=Open(id);Init(c,AUTOCONVERT|EVENT,40,2);return c;}
 // Records the whole PC except one program, the way a screen share does (or only that program).
 public static IAudioClient OpenShareCapture(int pid,bool only=false,uint extra=0){
  var ap=Marshal.AllocHGlobal(12);Marshal.WriteInt32(ap,0,1);Marshal.WriteInt32(ap,4,pid);Marshal.WriteInt32(ap,8,only?0:1);
  var pv=Marshal.AllocHGlobal(24);for(int i=0;i<24;i++)Marshal.WriteByte(pv,i,0);Marshal.WriteInt16(pv,0,65);Marshal.WriteInt32(pv,8,12);Marshal.WriteIntPtr(pv,16,ap);
  try{var h=new ActivateDone();IActivateOp op;Ok(ActivateAudioInterfaceAsync("VAD\\Process_Loopback",ref AC,pv,h,out op));if(!h.E.WaitOne(5000))throw new TimeoutException();Ok(h.Hr);var c=(IAudioClient)h.O;Init(c,LOOPBACK|extra,200,2);return c;}
  finally{Marshal.FreeHGlobal(pv);Marshal.FreeHGlobal(ap);}}
}}
