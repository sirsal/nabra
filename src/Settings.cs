using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Text.RegularExpressions;using System.Web.Script.Serialization;
namespace Nabra{
// Split: its sound is routed separately right now. Apart: the user unlinked the two volumes.
public class ChannelState{public float Level=1,Stream=1;public bool Muted,StreamMuted,Touched,Split,Apart;}
public class ChannelInfo{public string Key,Name,Icon,Color;
 public static readonly string[] Icons={"\uE7FC","\uE8BD","\uE8D6","\uE977","\uE774","\uE714","\uE95F","\uE77B","\uE734","\uEB51","\uE945","\uE708"},Colors={"#F28C6A","#F2B45A","#A8CB7A","#5CCBB0","#69AEEB","#9A93F0","#D88BE0","#F07F9E"};
 public static List<ChannelInfo> Default(){return new List<ChannelInfo>{new ChannelInfo{Key="Game",Name="Games",Icon=Icons[0],Color=Colors[2]},new ChannelInfo{Key="Chat",Name="Chat",Icon=Icons[1],Color=Colors[4]},new ChannelInfo{Key="Media",Name="Music",Icon=Icons[2],Color=Colors[6]}};}}
public class Settings{
 public string Mic,Out,Ear,/* the same devices by name, for when Windows gives one a new id */MicName,EarName,Language,PresetName="Natural";public Preset Current,/* what you set yourself; all main presets share it */Base;/* only read, to take the old mic setup off again */public MicFit Fit;public int Ver;public string Last;public List<Preset> Mine=new List<Preset>(),/* built-in presets with your own effect settings */Tuned=new List<Preset>();public List<string> Stars=new List<string>();public bool Dirty,SonarMutedByUs;public Dictionary<string,string> Assign=new Dictionary<string,string>();public Dictionary<string,ChannelState> Channels=new Dictionary<string,ChannelState>();
 public Dictionary<string,RouteInfo> Routed=new Dictionary<string,RouteInfo>();public float MicLevel=1;public bool On;/* what Windows itself was set to, see Follow */public string[] Win=new string[4];public bool? StreamMode;public List<string> Devices=Hub.Choices.ToList();public string QuietId;public bool QuietWasMuted;
 public List<ChannelInfo> Layout=ChannelInfo.Default();public List<Bind> Binds=new List<Bind>();public string Theme="carpet",ColorBg="#1C2333",ColorMain="#7FC8FF",ColorSecond="#FFB57A";public bool News=true,Motion=true,/* on for everyone: a closed Nabra would take its devices with it */KeepOn=true,WinAuto=true,WinAsked,TrayTold,Top,StartHidden;public float EarLevel=1;public const int MaxChannels=8,Now=80;
 [ScriptIgnore]public bool InMemory;
 static string F{get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"Nabra","settings.json");}}
 // A broken file falls back to the last good copy, so saved presets survive.
 public static Settings Load(){foreach(var f in new[]{F,F+".bak"})try{if(File.Exists(f)&&new FileInfo(f).Length<1000000){var s=Parse(File.ReadAllText(f));if(s!=null)return s;}}catch{}return new Settings{Ver=Now};}
 // Never trusts what is in the file: every number is forced back into its safe range.
 public static Settings Parse(string json){Settings s;try{s=new JavaScriptSerializer().Deserialize<Settings>(json);}catch{return null;}if(s==null)return null;
  s.Mine=(s.Mine??new List<Preset>()).Where(p=>p!=null&&!string.IsNullOrWhiteSpace(p.Name)).Take(100).ToList();foreach(var p in s.Mine){p.Fix();if(p.From!=null&&Preset.Gone.ContainsKey(p.From))p.From=Preset.Gone[p.From];if(p.From!=null&&Preset.BuiltIn().All(q=>q.Name!=p.From))p.From=null;}if(s.Current!=null)s.Current.Fix();s.MicLevel=In(s.MicLevel,0,1,1);s.EarLevel=In(s.EarLevel,0,1,1);
  // The tone always comes from the preset itself, so it improves with every version. Only the effects are yours.
  s.Tuned=(s.Tuned??new List<Preset>()).Where(p=>p!=null&&p.Name!=null&&Preset.BuiltIn().Any(q=>q.Name==p.Name)).ToList();
  // Before 0.8 every main preset had its own effects. The noise and gate settings of the one you used last become the shared ones.
  if(s.Ver<80){var u=s.Tuned.FirstOrDefault(p=>p.Name==s.PresetName&&Preset.Tonal(p.Name));if(u!=null){u.Fix();var b=Preset.BuiltIn()[0];if(s.Ver>=62){b.AiOn=u.AiOn;b.Ai=u.Ai;b.GateOn=u.GateOn;b.Gate=u.Gate;b.NoiseOn=u.NoiseOn;b.Noise=u.Noise;b.CompOn=u.CompOn;b.Comp=u.Comp;b.LevelOn=u.LevelOn;b.Level=u.Level;}s.Base=b;}}if(s.Base!=null){s.Base.Fix();s.Base.Fun=false;}
  s.Tuned=s.Tuned.Where(p=>!Preset.Tonal(p.Name)).GroupBy(p=>p.Name).Select(g=>g.First()).ToList();foreach(var p in s.Tuned){p.Fix();var q=Preset.BuiltIn().First(z=>z.Name==p.Name);p.Eq=q.Eq;p.Freq=q.Freq;p.LowCut=q.LowCut;p.Fun=q.Fun;p.ChimeOn=q.ChimeOn;p.LowerOn=q.LowerOn;p.Lower=q.Lower;}
  // 0.6.2 has new starting points: AI at half with the gate, and no auto volume, compressor or noise reduction. Your own presets are left alone.
  if(s.Ver<62)foreach(var p in s.Tuned){p.AiOn=p.GateOn=true;p.Ai=.5f;p.Gate=-60;p.NoiseOn=p.CompOn=p.LevelOn=false;}
  // 0.6.7 rebuilt the main voices, so the parts that make their sound come from the new version. Noise, gate and the other switches stay as you set them.
  // Since 0.7.0 a gain of 0 dB is a normal voice. Gains saved before that move down with it, once.
  if(s.Ver<71)foreach(var p in s.Mine.Concat(s.Tuned.Where(q=>q.Fun)).Concat(new[]{s.Current}))if(p!=null&&p.StudioOn)p.Gain=Settings.In(p.Gain-(s.Ver<70?7:1.5f),-12,18,0);
  if(s.Ver<71)foreach(var p in s.Tuned)if(!p.Fun){var q=Preset.BuiltIn().First(z=>z.Name==p.Name);p.StudioOn=q.StudioOn;p.Studio=q.Studio;p.WarmOn=q.WarmOn;p.Warm=q.Warm;p.AirOn=q.AirOn;p.Air=q.Air;p.DryOn=q.DryOn;p.Dry=q.Dry;p.DeEssOn=q.DeEssOn;p.DeEss=q.DeEss;p.Gain=q.Gain;}s.Ver=Now;
  s.Stars=(s.Stars??new List<string>()).Select(n=>n!=null&&Preset.Gone.ContainsKey(n)&&s.Mine.All(p=>p.Name!=n)?Preset.Gone[n]:n).Where(n=>n!=null&&(s.Mine.Any(p=>p.Name==n)||Preset.BuiltIn().Any(p=>p.Name==n))).Distinct().Take(100).ToList();
  Func<string,string,string> hex=(c,d)=>c!=null&&Regex.IsMatch(c,"^#[0-9A-Fa-f]{6}$")?c:d;s.ColorBg=hex(s.ColorBg,"#1C2333");s.ColorMain=hex(s.ColorMain,"#7FC8FF");s.ColorSecond=hex(s.ColorSecond,"#FFB57A");
  // The mic setup of 0.6.2 to 0.6.8 is gone. What it had put on the presets comes off; anything you changed yourself stays.
  if(s.Fit!=null){s.Fit.Fix();foreach(var p in s.Tuned.Concat(s.Mine??new List<Preset>()).Concat(new[]{s.Current}))if(p!=null)p.Unfit(s.Fit,Preset.BuiltIn().FirstOrDefault(q=>q.Name==(p.From??p.Name)));s.Fit=null;}
  if(s.Win==null||s.Win.Length!=4)s.Win=new string[4];for(int i=0;i<4;i++)if(s.Win[i]!=null&&(s.Win[i].Length>300||s.Win[i].Length==0))s.Win[i]=null;
  s.Binds=(s.Binds??new List<Bind>()).Where(b=>b!=null&&b.Preset!=null&&b.Keys!=null).Take(20).ToList();string now;Func<string,bool> left=n=>n!=null&&Preset.Gone.ContainsKey(n)&&(s.Mine==null||s.Mine.All(p=>p==null||p.Name!=n));if(left(s.PresetName)){if(!s.Dirty&&Preset.Moved.Contains(s.PresetName))s.PresetName=Preset.Gone[s.PresetName];else{s.PresetName=null;s.Dirty=true;}}foreach(var b in s.Binds){if(left(b.Preset)&&Preset.Gone.TryGetValue(b.Preset,out now))b.Preset=now;}foreach(var b in s.Binds)b.Keys=b.Keys.Where(HotKeys.Usable.Contains).Distinct().Take(3).ToList();
  s.Devices=(s.Devices??Hub.Choices.ToList()).Where(Hub.Choices.Contains).Distinct().ToList();
  s.Layout=(s.Layout??ChannelInfo.Default()).Where(x=>x!=null&&x.Key!=null&&Regex.IsMatch(x.Key,"^[A-Za-z0-9]{1,12}$")).GroupBy(x=>x.Key).Select(g=>g.First()).Take(MaxChannels).ToList();foreach(var c in s.Layout){if(string.IsNullOrWhiteSpace(c.Name))c.Name="Channel";if(c.Name.Length>18)c.Name=c.Name.Substring(0,18);if(!ChannelInfo.Icons.Contains(c.Icon))c.Icon=ChannelInfo.Icons[3];if(c.Color==null||!Regex.IsMatch(c.Color,"^#[0-9A-Fa-f]{6}$"))c.Color=ChannelInfo.Colors[1];}
  Func<string,bool> known=k=>k==""||s.Layout.Any(c=>c.Key==k);
  s.Assign=(s.Assign??new Dictionary<string,string>()).Where(x=>x.Value!=null&&known(x.Value)).Take(500).ToDictionary(x=>x.Key,x=>x.Value);
  s.Channels=(s.Channels??new Dictionary<string,ChannelState>()).Where(x=>known(x.Key)&&x.Value!=null).ToDictionary(x=>x.Key,x=>x.Value);foreach(var c in s.Channels.Values){c.Level=In(c.Level,0,1,1);c.Stream=In(c.Stream,0,1,1);}
  s.Routed=(s.Routed??new Dictionary<string,RouteInfo>()).Where(x=>x.Value!=null).Take(100).ToDictionary(x=>x.Key,x=>x.Value);foreach(var r in s.Routed.Values)r.Level=In(r.Level,0,1,1);return s;}
 public static float In(float v,float lo,float hi,float def){return float.IsNaN(v)||float.IsInfinity(v)?def:Math.Max(lo,Math.Min(hi,v));}
 // A copy of what you had, next to the settings, in case somebody resets by mistake.
 public void Keep(){if(InMemory)return;try{File.Copy(F,F.Replace("settings.json","settings-before-reset.json"),true);}catch{}}
 public void Save(){if(InMemory)return;lock(this){try{Ver=Now;Directory.CreateDirectory(Path.GetDirectoryName(F));File.WriteAllText(F+".tmp",new JavaScriptSerializer().Serialize(this));if(File.Exists(F))File.Replace(F+".tmp",F,F+".bak");else File.Move(F+".tmp",F);}catch{}}}
}}
