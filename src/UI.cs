using System;using System.Collections.Generic;using System.Globalization;using System.IO;using System.Linq;using System.Reflection;using System.Runtime.InteropServices;using System.Threading;using System.Windows;using System.Windows.Controls;using System.Windows.Controls.Primitives;using System.Windows.Input;using System.Windows.Interop;using System.Windows.Markup;using System.Windows.Media;using System.Windows.Media.Animation;using System.Windows.Media.Imaging;using System.Windows.Threading;
[assembly:AssemblyTitle("Nabra")][assembly:AssemblyProduct("Nabra")][assembly:AssemblyCompany("Nabra")][assembly:AssemblyCopyright("Copyright © 2026 Nabra")][assembly:AssemblyDescription("Your voice and your PC's sound, in one place")][assembly:AssemblyVersion("0.7.1.0")]
namespace Nabra{
static class Icons{
 static readonly Dictionary<string,ImageSource> cache=new Dictionary<string,ImageSource>();
 public static ImageSource Get(string name,int pid){ImageSource r;if(cache.TryGetValue(name,out r))return r;try{var p=Proc.FilePath(pid);if(p!=null)using(var i=System.Drawing.Icon.ExtractAssociatedIcon(p)){r=Imaging.CreateBitmapSourceFromHIcon(i.Handle,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());r.Freeze();}}catch{}cache[name]=r;return r;}
 static readonly Dictionary<string,string> nice=new Dictionary<string,string>{{"LeagueClientUxRender","League client"},{"steamwebhelper","Steam window"},{"steam","Steam"},{"wallpaper64","Wallpaper Engine"},{"wallpaper32","Wallpaper Engine"},{"nvcontainer","NVIDIA"},{"XboxPcApp","Xbox"},{"chrome","Chrome"},{"msedge","Edge"},{"firefox","Firefox"},{"claude","Claude"}};
 public static string Nice(string n){string s;return nice.TryGetValue(n,out s)?s:n;}
}
public partial class Shell{
 [DllImport("user32.dll")]static extern int GetWindowLong(IntPtr h,int i);[DllImport("user32.dll")]static extern int SetWindowLong(IntPtr h,int i,int v);
 [DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr h,int a,ref int v,int s);
 // Tests set Quiet so nothing pops up over what the user is doing, and Dry so no real app's volume is touched.
 internal static bool Quiet,Gpu;internal static volatile bool Dry;
 readonly bool demo;readonly Settings S;readonly Engine E=new Engine();readonly Splitter split;readonly Hub hub=new Hub();readonly Thread mixer;volatile string[] waiting=new string[0];volatile string problem;volatile bool quit,small;volatile List<App> apps=new List<App>();
 public Window W;Window names;string page="Mixer";ComboBox mic,mic2,ear,outb;ToggleButton power;TextBlock status,hint,pairNote;Button check;bool filling,busy,leaving;string naming;Action onSay;double setAt;
 readonly object volLock=new object();readonly Dictionary<string,ChannelState> pending=new Dictionary<string,ChannelState>(),moved=new Dictionary<string,ChannelState>();readonly HashSet<string> seen=new HashSet<string>();readonly DispatcherTimer saver=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(600)};
 readonly System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew();double last;
 T1 Find<T1>(string n)where T1:class{return names.FindName(n) as T1;}
 Style Look(string n){return (Style)names.FindResource(n);}
 static string T(string s,params object[] a){return Lang.T(s,a);}

 // demo: draws the window for a screenshot without touching saved settings, apps or devices.
 public Shell(bool demo=false,bool test=false,string lang=null,string theme=null){this.demo=demo;S=demo||test?new Settings{InMemory=true}:Settings.Load();late=new[]{S.Mic,S.Out,S.Ear};Lang.Set(lang??S.Language??"en");if(theme!=null)S.Theme=theme;Mix();Ui.Use(Theme.Get(S.Theme));
  if(S.Current==null)S.Current=Preset.BuiltIn()[0].Copy();else if(!S.Dirty&&Own()==null){/* Built-in presets improve between versions. */var bi=S.Tuned.FirstOrDefault(p=>p.Name==S.PresetName)??Built(S.PresetName);if(bi!=null)S.Current=bi.Copy();else S.Dirty=true;}if(S.PresetName==null)S.Dirty=true;foreach(var c in S.Channels.Values)c.Apart|=c.Split;E.Level=S.MicLevel;E.EarLevel=S.EarLevel;E.Set(S.Current);
  // Drawn by the CPU: with graphics-card drawing the real window stayed blank on some PCs, and this also uses less memory.
  RenderOptions.ProcessRenderMode=Gpu?RenderMode.Default:RenderMode.SoftwareOnly;Build();Ids();saver.Tick+=(a,b)=>{saver.Stop();S.Save();};var t=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(50)};t.Tick+=(a,b)=>{if(!small)Tick();};t.Start();
  W.Icon=Logo(256);W.Topmost=S.Top;W.StateChanged+=(a,b)=>{Awake();Find<Grid>("Body").Margin=new Thickness(W.WindowState==WindowState.Maximized?7:0);};W.IsVisibleChanged+=(a,b)=>Awake();W.SourceInitialized+=(a,b)=>{Glass();if(!hidden)Veil();};beat.Tick+=Frame;beat.Start();W.KeyDown+=(a,e)=>{if(e.Key==Key.Escape)DropWire(true);};
  E.Own=hub.Usb["mic"].R;E.Voice=hub.Stream.Voice;hub2.Changed=Keyed;hub2.Set(S.Binds.Where(b=>Find(b.Preset)!=null));if(!demo&&!test){hub.Win.Auto=S.WinAuto;hub.Win.Choice=(string[])S.Win.Clone();hub.Win.Changed=()=>W.Dispatcher.BeginInvoke((Action)(()=>{lock(hub.Win)S.Win=(string[])hub.Win.Choice.Clone();S.Save();}));Plug();hub.Start();hub2.Start();}split=new Splitter(S);mixer=new Thread(MixLoop);mixer.IsBackground=true;mixer.SetApartmentState(ApartmentState.MTA);mixer.Start();
  W.Closing+=(a,b)=>{if(S.KeepOn&&!leaving&&!demo&&!test){b.Cancel=true;W.Hide();Tray();if(!S.TrayTold){S.TrayTold=true;S.Save();tray.ShowBalloonTip(6000,"Nabra",T("Nabra is still running here. To close it fully, right-click this icon and choose Quit."),System.Windows.Forms.ToolTipIcon.None);}return;}quit=true;beat.Stop();if(tray!=null)tray.Dispose();if(!demo)Restore();hub2.Stop();E.Stop();hub.Stop();mixer.Join(4000);S.Save();};
  // Everything is saved and put back by now. If Windows' sound parts hang while closing, end anyway so Nabra can open again.
  W.Closed+=(a,b)=>{var k=new Thread(()=>{Thread.Sleep(1500);System.Diagnostics.Process.GetCurrentProcess().Kill();});k.IsBackground=true;k.Start();};
  if(!demo&&S.On)W.Loaded+=(a,b)=>First();
  else if(!demo&&S.SonarMutedByUs)ThreadPool.QueueUserWorkItem(o=>{if(!E.Running&&Sonar.SetMicMute(false)){S.SonarMutedByUs=false;S.Save();}});}
 // Out of sight, the window's own memory is handed back to Windows.
 [DllImport("kernel32.dll")]static extern bool SetProcessWorkingSetSize(IntPtr p,IntPtr a,IntPtr b);
 void Shrink(){W.Dispatcher.BeginInvoke((Action)(()=>{if(small)Give();}),DispatcherPriority.ApplicationIdle);}
 static void Give(){System.Runtime.GCSettings.LargeObjectHeapCompactionMode=System.Runtime.GCLargeObjectHeapCompactionMode.CompactOnce;GC.Collect(2,GCCollectionMode.Forced,false);SetProcessWorkingSetSize(System.Diagnostics.Process.GetCurrentProcess().Handle,new IntPtr(-1),new IntPtr(-1));}
 // Its own slow clock instead of one call for every refresh of a fast screen, so a 180 Hz monitor costs no more than a 60 Hz one.
 readonly DispatcherTimer beat=new DispatcherTimer(DispatcherPriority.Render){Interval=TimeSpan.FromMilliseconds(15)};
 bool ticking=true;void Awake(){small=W.WindowState==WindowState.Minimized||!W.IsVisible;if(small==ticking){if(small)beat.Stop();else beat.Start();ticking=!small;if(small)Shrink();}}

 // The see-through theme asks Windows for its frosted glass. Others paint their own background.
 void Glass(){var h=new WindowInteropHelper(W).Handle;if(h==IntPtr.Zero)return;int dark=Ui.Now.Light?0:1,round=2,back=Ui.Now.Glass?3:1;HwndSource.FromHwnd(h).CompositionTarget.BackgroundColor=Ui.Now.Glass?Colors.Transparent:Ui.C(Ui.Now.BgB);DwmSetWindowAttribute(h,20,ref dark,4);DwmSetWindowAttribute(h,33,ref round,4);if(DwmSetWindowAttribute(h,38,ref back,4)<0&&Ui.Now.Glass)/* no frosted glass before Windows 11 */HwndSource.FromHwnd(h).CompositionTarget.BackgroundColor=(Color)ColorConverter.ConvertFromString("#FF1C1822");/* Through glass, Windows' own buttons would show behind ours. */int st=GetWindowLong(h,-16);SetWindowLong(h,-16,Ui.Now.Glass?st&~0x80000:st|0x80000);}
 static BitmapSource Logo(int n){var m=new Mark{Tile=true,T=Theme.All[0]};m.Measure(new Size(n,n));m.Arrange(new Rect(0,0,n,n));var b=new RenderTargetBitmap(n,n,96,96,PixelFormats.Pbgra32);b.Render(m);b.Freeze();return b;}
 System.Windows.Forms.NotifyIcon tray;public void Tray(){if(tray!=null)return;using(var s=new MemoryStream()){var p=new PngBitmapEncoder();p.Frames.Add(BitmapFrame.Create(Logo(32)));p.Save(s);using(var b=new System.Drawing.Bitmap(s))tray=new System.Windows.Forms.NotifyIcon{Icon=System.Drawing.Icon.FromHandle(b.GetHicon()),Text="Nabra",Visible=true};}
  tray.MouseUp+=(a,e)=>{if(e.Button==System.Windows.Forms.MouseButtons.Left)Show();};tray.ContextMenu=new System.Windows.Forms.ContextMenu(new[]{new System.Windows.Forms.MenuItem(T("Open Nabra"),(a,b)=>Show()),new System.Windows.Forms.MenuItem(T("Quit"),(a,b)=>{leaving=true;W.Close();})});}
 // Windows shows a new window before anything is drawn in it, as a dark empty box. It stays invisible until the first full picture is there.
 bool veiled,hidden;void Veil(){if(veiled||Quiet||demo)return;var h=new WindowInteropHelper(W).Handle;int on=1,off=0;if(h==IntPtr.Zero||DwmSetWindowAttribute(h,13,ref on,4)<0)return;veiled=true;int seen=0,n=0;EventHandler draw=(a,b)=>seen++;CompositionTarget.Rendering+=draw;var t=new DispatcherTimer(DispatcherPriority.Send){Interval=TimeSpan.FromMilliseconds(30)};t.Tick+=(a,b)=>{if(!W.IsVisible){if(n>0){n=0;seen=0;}return;}bool ready=false;try{ready=seen>1&&!Blank();}catch{ready=true;}if(!ready&&++n<50)return;t.Stop();CompositionTarget.Rendering-=draw;veiled=false;DwmSetWindowAttribute(h,13,ref off,4);W.Activate();Tidy();};t.Start();}
 public bool Veiled{get{return veiled;}}
 // Opening the window needs memory only for a moment. A few seconds later what is left over goes back to Windows.
 void Tidy(){int n=0;var t=new DispatcherTimer(DispatcherPriority.Background){Interval=TimeSpan.FromSeconds(4)};t.Tick+=(a,b)=>{if(small){t.Stop();return;}if(W.IsMouseOver&&++n<8)return;t.Stop();Give();};t.Start();}
 public void Show(){if(!W.IsVisible)Veil();W.Show();if(W.WindowState==WindowState.Minimized)W.WindowState=WindowState.Normal;W.Activate();Watch();}
 // Windows is shutting down or signing out: close for real.
 public void Leave(){leaving=true;}
 // The icon inside Nabra.exe, drawn from the same logo in every size Windows asks for.
 public static void SaveIcon(string path){var n=new[]{16,20,24,32,40,48,64,256};var d=n.Select(k=>{using(var m=new MemoryStream()){var p=new PngBitmapEncoder();p.Frames.Add(BitmapFrame.Create(Logo(k)));p.Save(m);return m.ToArray();}}).ToList();using(var w=new BinaryWriter(File.Create(path))){w.Write((short)0);w.Write((short)1);w.Write((short)n.Length);int at=6+16*n.Length;for(int i=0;i<n.Length;i++){w.Write((byte)n[i]);w.Write((byte)n[i]);w.Write((short)0);w.Write((short)1);w.Write((short)32);w.Write(d[i].Length);w.Write(at);at+=d[i].Length;}foreach(var b in d)w.Write(b);}}
 // Opened by Windows at sign-in: the mic and the icon start, but the window is not shown until it is asked for.
 // It used to be shown and hidden again at once, and could then come back blank.
 public bool StartHidden(){if(!S.KeepOn){W.WindowState=WindowState.Minimized;return false;}hidden=true;new WindowInteropHelper(W).EnsureHandle();hidden=false;Tray();First();Awake();return true;}
 // A second look after opening: if Windows shows nothing but one flat colour, the drawing is started again.
 [StructLayout(LayoutKind.Sequential)]struct Edges{public int L,T,R,B;}[DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr h,out Edges r);[DllImport("user32.dll")]static extern bool PrintWindow(IntPtr h,IntPtr d,int f);
 public bool Blank(){var h=new WindowInteropHelper(W).Handle;Edges r;if(h==IntPtr.Zero||!GetWindowRect(h,out r)||r.R-r.L<300||r.B-r.T<300)return false;using(var b=new System.Drawing.Bitmap(r.R-r.L,r.B-r.T)){bool ok;using(var g=System.Drawing.Graphics.FromImage(b)){var d=g.GetHdc();try{ok=PrintWindow(h,d,2);}finally{g.ReleaseHdc(d);}}if(!ok)return false;int one=b.GetPixel(20,60).ToArgb();for(int y=60;y<b.Height-20;y+=9)for(int x=20;x<b.Width-20;x+=9)if(b.GetPixel(x,y).ToArgb()!=one)return false;return true;}}
 public int Mended;public void Watch(){if(Quiet)return;int n=0;var t=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(700)};t.Tick+=(a,b)=>{bool bad=false;try{bad=!small&&Blank();}catch{}if(!bad||++n>4){t.Stop();return;}Mend(n);};t.Start();}
 public void Mend(int n){Mended++;try{var c=HwndSource.FromHwnd(new WindowInteropHelper(W).Handle).CompositionTarget;if(n==1){c.RenderMode=RenderMode.Default;c.RenderMode=RenderMode.SoftwareOnly;((UIElement)W.Content).InvalidateVisual();}else if(n==2){W.Hide();W.Show();}else Build();}catch{}}

 // Draws everything. Runs again when the language or theme changes; the sound keeps going meanwhile.
 void Build(){ImageSource old=null;if(W!=null&&S.Motion&&!Quiet&&W.IsVisible){var g=(FrameworkElement)W.Content;var b=new RenderTargetBitmap(Math.Max(1,(int)g.ActualWidth),Math.Max(1,(int)g.ActualHeight),96,96,PixelFormats.Pbgra32);b.Render(g);b.Freeze();old=b;}
  Window n;string x;using(var r=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("ui.xaml")))x=r.ReadToEnd();n=(Window)XamlReader.Parse(Ui.Now.Fill(x),new ParserContext{BaseUri=Theme.Home});names=n;var root=Find<Grid>("Root");if(W==null)W=n;else{n.Content=null;W.Resources=n.Resources;W.Foreground=Ui.Text;W.Content=root;Glass();}
  W.Title=T("Nabra");root.Language=System.Windows.Markup.XmlLanguage.GetLanguage(Lang.Tags[Lang.Index]);root.FlowDirection=Flow;Translate(root);naming=null;power=Find<ToggleButton>("Power");status=Find<TextBlock>("Status");check=Find<Button>("CheckBtn");Find<Grid>("Logo").Children.Add(new Mark{Tile=true,T=Theme.All[0]});Find<Button>("Coffee").Click+=(a,e)=>{if(Dry||demo){coffee++;return;}try{System.Diagnostics.Process.Start("explorer.exe","\""+Gift+"\"");}catch{Say(Ui.Bad,"Couldn't open the browser.");}};Find<Grid>("Body").Margin=new Thickness(W.WindowState==WindowState.Maximized?7:0);
  Find<Button>("CapMin").Click+=(a,b)=>W.WindowState=WindowState.Minimized;Find<Button>("CapMax").Click+=(a,b)=>W.WindowState=W.WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;Find<Button>("CapX").Click+=(a,b)=>W.Close();foreach(var z in new[]{"Mixer","Flow","Mic","Set"}){var m=z;Find<ToggleButton>("Tab"+z).Click+=(a,b)=>Page(m);}
  Effects();MixerPage();FlowPage();MicPage();SettingsPage();FillDevices();foreach(var bx in new[]{mic,mic2,outb,ear})bx.DropDownOpened+=(a,b)=>FillDevices();mic.SelectionChanged+=Dev;mic2.SelectionChanged+=(a,b)=>{if(!filling&&mic2.SelectedItem!=null)mic.SelectedItem=mic2.SelectedItem;};outb.SelectionChanged+=Dev;ear.SelectionChanged+=Dev;
  power.IsChecked=E.Running;power.Content=T(E.Running?"Mic on":"Mic off");power.Click+=(a,b)=>{S.On=power.IsChecked==true;if(S.On){TurnOn();WinMic();}else TurnOff();};check.IsEnabled=!busy;check.Click+=(a,b)=>RunCheck();Page(page,false);PairNote();if(onSay!=null)onSay();else Idle();
  if(old!=null){var v=Find<Image>("Veil");v.FlowDirection=FlowDirection.LeftToRight;v.Source=old;v.Visibility=Visibility.Visible;var f=new DoubleAnimation(1,0,TimeSpan.FromSeconds(.38)){EasingFunction=new CubicEase()};f.Completed+=(a,b)=>{v.Visibility=Visibility.Collapsed;v.Source=null;};v.BeginAnimation(UIElement.OpacityProperty,f);}}
 static FlowDirection Flow{get{return Lang.Ar?FlowDirection.RightToLeft:FlowDirection.LeftToRight;}}
 void SetLang(string code){if(code==Lang.Code)return;Lang.Set(code);S.Language=code;Build();Later();}
 // Steam's own page for sending a gift card straight to the maker's account.
 const string Home="https://nabra-audio.pages.dev/";void Open(string u){if(Dry||demo)return;try{System.Diagnostics.Process.Start("explorer.exe","\""+u+"\"");/* through Explorer, so a browser opened from here isn't taken for a part of Nabra and left out of the stream */}catch{Say(Ui.Bad,"Couldn't open the browser.");}}
 const string Gift="https://store.steampowered.com/digitalgiftcards/selectgiftcard?giftto=1207366155";int coffee;
 void Mix(){Theme.Own=Theme.Make("own","Your colours",S.ColorBg,S.ColorMain,S.ColorSecond);}
 void SetTheme(string id,bool again=false){if(id==Ui.Now.Id&&!again)return;S.Theme=id;Ui.Use(Theme.Get(id));Build();Later();}
 static void Translate(DependencyObject o){var t=o as TextBlock;if(t!=null&&t.Text!="")t.Text=T(t.Text);var c=o as ContentControl;if(c!=null&&c.Content is string&&((string)c.Content)[0]<0xE000)c.Content=T((string)c.Content);var f=o as FrameworkElement;if(f!=null&&f.ToolTip is string)f.ToolTip=T((string)f.ToolTip);foreach(var k in LogicalTreeHelper.GetChildren(o)){var d=k as DependencyObject;if(d!=null)Translate(d);}}
 static void Name(DependencyObject o,string n){System.Windows.Automation.AutomationProperties.SetName(o,n);}static string NameOf(DependencyObject o){return System.Windows.Automation.AutomationProperties.GetName(o);}
 void Page(string n,bool move=true){bool same=n==page;page=n;if(n!="Mic")E.Hush();foreach(var p in new[]{"Mixer","Flow","Mic","Set"}){bool on=n==p;Find<ToggleButton>("Tab"+p).IsChecked=on;var g=Find<FrameworkElement>("Page"+p);g.Visibility=on?Visibility.Visible:Visibility.Collapsed;if(on&&move&&!same)Rise(g,12);}Find<TextBlock>("PageTitle").Text=T(n=="Mixer"?"Mixer":n=="Flow"?"Audio flow":n=="Mic"?"Microphone":"Settings");}
 // Soft entrance: fades in while sliding up a little.
 void Rise(FrameworkElement f,double y){if(!S.Motion||Quiet)return;var tr=new TranslateTransform(0,y);f.RenderTransform=tr;var e=new CubicEase{EasingMode=EasingMode.EaseOut};var d=TimeSpan.FromSeconds(.26);f.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(0,1,d){EasingFunction=e});tr.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(y,0,d){EasingFunction=e});}
 void Later(){saver.Stop();saver.Start();}

 // Status line. Keeps the English text, so it can be shown again after a language change.
 void Say(Brush dot,string s,params object[] a){onSay=()=>{status.Text=T(s,a);Find<System.Windows.Shapes.Ellipse>("Dot").Fill=dot;};onSay();}
 const string NotVirtual="\u201C{0}\u201D isn't a virtual mic, so Discord can't pick up your voice from it.";
 // Every device can be picked, so catch the picks that would echo.
 string Clash(){var m=mic.SelectedItem as Dev;var o=outb.SelectedItem as Dev;var e=ear.SelectedItem as Dev;if(m==null||o==null)return null;if(o.Virtual){var p=Guard.Pair(o);if(p!=null&&p.Id==m.Id)return "This input is the virtual mic Nabra sends your voice to, so it would loop. Pick your real mic.";}return e!=null&&e.Id==o.Id?"Your output device and \u201CMic for Discord\u201D are the same. Pick two different ones.":null;}
 const string NoMic="Nabra's sound devices aren't installed yet. Install them under Settings to use your mic in Discord.";
 void PairNote(){var o=outb.SelectedItem as Dev;pairNote.Text=o==null?T(NoMic):!o.Virtual?T(NotVirtual,o.Desc):T("In Discord, choose \u201C{0}\u201D as your input device.",PairName());}
 void Idle(){if(outb.SelectedItem==null)Say(Ui.Bad,NoMic);else Say(Ui.Soft,"Your mic is off. Turn it on at the top.");}
 void Live(){var o=outb.SelectedItem as Dev;if(o!=null&&!o.Virtual)Say(Ui.Bad,NotVirtual,o.Desc);else Say(Ui.Good,"Your mic is on. In Discord, use \u201C{0}\u201D.",PairName());}
 string PairName(){var o=outb.SelectedItem as Dev;if(o==null)return T("the virtual mic");if(o.Id==Hub.MicId)return "\u200ENabra Mic\u200E";var p=Guard.Pair(o);return "\u200E"+(p==null?o.Desc:p.Desc)+"\u200E";}
 // The mics Discord can pick, by the name Discord shows. Behind each one is the hidden output Nabra plays your voice into.
 static List<Dev> DiscordMics(){var l=new List<KeyValuePair<Dev,Dev>>();foreach(var o in Wasapi.Devices(false).Where(d=>d.Virtual&&!d.Nabra)){var p=Guard.Pair(o);if(p!=null){o.Label=p.Desc;l.Add(new KeyValuePair<Dev,Dev>(p,o));}}
  return (Usb.Installed?new[]{Hub.Mic}:new Dev[0]).Concat(l.GroupBy(x=>x.Key.Id).Select(g=>g.OrderByDescending(x=>x.Key.Desc==x.Value.Desc).ThenBy(x=>x.Value.Desc.Contains("16ch")).First().Value).OrderByDescending(o=>o.Name.Contains("VB-Audio"))).ToList();}
 // Lists every active device. The first choice is still a sensible one: a real mic, real headphones and a virtual mic to send to.
 void FillDevices(){filling=true;Action<ComboBox,List<Dev>,string,string,Func<Dev,bool>,bool> f=(c,l,want,name,best,any)=>{c.ItemsSource=l;c.SelectedItem=l.FirstOrDefault(d=>d.Id==want)??l.FirstOrDefault(d=>name!=null&&Plain(d.Name)==name)??l.FirstOrDefault(best)??(any?l.FirstOrDefault():null);};var i=Wasapi.Devices(true).Where(d=>!d.Nabra).OrderBy(d=>d.Virtual).ToList();var o=Wasapi.Devices(false).Where(d=>!d.Nabra).ToList();
  Func<ComboBox,string,string> cur=(c,s)=>c.SelectedItem==null?s:((Dev)c.SelectedItem).Id;string mw=cur(mic,S.Mic),ow=cur(outb,S.Out),ew=cur(ear,S.Ear);f(outb,DiscordMics(),ow,null,d=>true,false);f(ear,o.OrderBy(d=>d.Virtual).ToList(),ew,S.EarName,d=>!d.Virtual&&(d.Desc.Contains("Speaker")||d.Desc.Contains("Head")),true);f(mic,i,mw,S.MicName,d=>!d.Virtual&&d.Name.Contains("USB"),true);mic2.ItemsSource=i;mic2.SelectedItem=mic.SelectedItem;filling=false;}
 // Right after the PC starts, a USB mic or headset can show up later than Nabra. Use what is there and move over when yours arrives.
 bool begun;void First(){if(begun||demo||!S.On)return;begun=true;Begin();}
 string[] late;void Begin(){if(E.MicId!=null&&E.OutId!=null)TurnOn();int left=120;var t=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};t.Tick+=(a,b)=>{if(!Late()&&--left>0)return;t.Stop();late=null;if(S.On&&!E.Running)Say(Ui.Bad,"No microphone found. Plug one in and reopen Nabra.");};t.Start();}
 bool Late(){if(late==null||!S.On)return true;var bx=new[]{mic,outb,ear};if(busy||mic2.IsDropDownOpen||bx.Any(b=>b.IsDropDownOpen))return false;Func<ComboBox,string> at=b=>b.SelectedItem==null?null:((Dev)b.SelectedItem).Id;Func<int,bool> ok=k=>late[k]==null||at(bx[k])==late[k];if(E.Running&&ok(0)&&ok(1)&&ok(2))return true;
  FillDevices();bool move=!E.Running&&at(mic)!=null&&at(outb)!=null;for(int k=0;k<3;k++)if(!ok(k)){var d=bx[k].Items.Cast<Dev>().FirstOrDefault(x=>x.Id==late[k]);if(d!=null){filling=true;bx[k].SelectedItem=d;mic2.SelectedItem=mic.SelectedItem;filling=false;move=true;}}
  if(move){if(E.Running)TurnOff();Ids();if(E.MicId!=null&&E.OutId!=null)TurnOn();PairNote();}return false;}
 void Dev(object a,SelectionChangedEventArgs b){if(filling)return;late=null;filling=true;mic2.SelectedItem=mic.SelectedItem;filling=false;Ids();Later();bool on=E.Running;if(on)TurnOff();PairNote();Idle();if(on)TurnOn();if(a==ear)hub.Win.Pick(false,S.Ear);else WinMic();}
 // Windows writes "2- " into a name when a device moves to another USB port.
 static string Plain(string n){return System.Text.RegularExpressions.Regex.Replace(n??"",@"\(\d+- ?","(");}
 void Ids(){Func<ComboBox,string> g=c=>c.SelectedItem==null?null:((Dev)c.SelectedItem).Id;Func<ComboBox,string,string> nm=(c,old)=>c.SelectedItem==null?old:Plain(((Dev)c.SelectedItem).Name);/* a stand-in while yours is still missing must not take its name */bool wait=late!=null;if(!wait||late[0]==null||late[0]==g(mic))S.MicName=nm(mic,S.MicName);if(!wait||late[2]==null||late[2]==g(ear))S.EarName=nm(ear,S.EarName);S.Mic=E.MicId=g(mic);S.Out=E.OutId=g(outb);S.Ear=E.EarId=g(ear);Plug();}
 // Points Windows' own mic setting at the one your voice comes out of.
 void WinMic(){if(!S.On||!S.WinAuto||outb.SelectedItem==null)return;var o=(Dev)outb.SelectedItem;string c;if(o.Id==Hub.MicId)c=Follow.Own+"Nabra Mic";else{var p=Guard.Pair(o);c=p==null?null:p.Id;}if(c==null)return;S.WinAsked=true;hub.Win.Pick(true,c);}
 // Plugs Nabra's own devices in or out to match the settings.
 void Plug(){hub.Win.Mic=S.Mic;hub.Win.Ear=S.Ear;if(!demo&&!Dry)hub.Set(S.Devices,S.Out==Hub.MicId,S.Ear);}
 void TurnOn(){Ids();if(E.MicId==null||E.OutId==null){power.IsChecked=false;S.On=false;Say(Ui.Bad,E.MicId==null?"No microphone found. Plug one in and reopen Nabra.":NoMic);return;}
  string clash=Clash();if(clash!=null){power.IsChecked=false;S.On=false;Say(Ui.Bad,clash);return;}
  E.Start();if(!S.WinAsked)WinMic();power.IsChecked=true;power.Content=T("Mic on");Live();if(((Dev)outb.SelectedItem).Name.Contains("SteelSeries"))ThreadPool.QueueUserWorkItem(o=>{if(Sonar.MicMuted()==false&&E.Running){S.SonarMutedByUs=true;S.Save();if(!Sonar.SetMicMute(true))W.Dispatcher.BeginInvoke((Action)(()=>Say(Ui.Bad,"Sonar is also sending your mic. Mute the mic inside Sonar, or friends will hear you twice.")));}});}
 void Restore(){if(S.SonarMutedByUs&&Sonar.SetMicMute(false))S.SonarMutedByUs=false;}
 void TurnOff(){E.Stop();power.IsChecked=false;power.Content=T("Mic off");Restore();S.Save();Idle();}
 void RunCheck(){if(busy)return;if(!E.Running||!E.OutOk){Say(Ui.Bad,"Turn your mic on first, then test.");return;}busy=true;check.IsEnabled=false;Say(Ui.Soft,"Listening\u2026");var o=(Dev)outb.SelectedItem;string pair=PairName();
  var t=new Thread(()=>{GuardResult r;try{r=Guard.Check(E,o);}catch(Exception x){r=new GuardResult{Error=x.Message};}bool? sm=o.Name.Contains("SteelSeries")?Sonar.MicMuted():null;W.Dispatcher.BeginInvoke((Action)(()=>{busy=false;check.IsEnabled=true;bool other=r.Culprit!=null&&!(r.Culprit=="SteelSeriesSonar"&&sm==true);
   if(r.Error!=null)Say(Ui.Bad,"The test didn't work: {0}",r.Error);else if(!r.Reached)Say(Ui.Bad,"Your voice isn't reaching \u201C{0}\u201D. Pick another device under Settings, Mic for Discord.",pair);
   else if(other)Say(Ui.Bad,"Friends may hear you twice: {0} is also using this virtual mic. Close it or mute your mic there.",r.Culprit);else if(r.Leaks)Say(Ui.Bad,"Friends would hear you twice. Restart Nabra and test again.");
   else Say(Ui.Good,"Friends hear you once.");}));});t.IsBackground=true;t.SetApartmentState(ApartmentState.MTA);t.Start();}
 // ---- Sound of each channel ----
 ChannelInfo Info(string k){return S.Layout.FirstOrDefault(c=>c.Key==k);}
 static string Title(ChannelInfo c){return ChannelInfo.Default().Any(d=>d.Key==c.Key&&d.Name==c.Name)?T(c.Name):c.Name;}
 ChannelState St(string k){lock(S){ChannelState c;if(!S.Channels.TryGetValue(k,out c))S.Channels[k]=c=new ChannelState();return c;}}
 ChannelState State(string k){lock(S){ChannelState c;return k!=""&&S.Channels.TryGetValue(k,out c)?c:null;}}
 // Which of Nabra's devices each app plays into.
 readonly Dictionary<string,string> spot=new Dictionary<string,string>();
 // Picking a device in an app counts as putting that app in the channel, unless you drag it elsewhere afterwards.
 void Spot(List<App> l,Dictionary<string,ChannelState> hop){foreach(var a in l){string was;bool had=spot.TryGetValue(a.Name,out was);if(a.On==was&&had||a.On==null&&!a.Active)continue;lock(S.Assign){spot[a.Name]=a.On;if(had&&a.On!=null&&S.Assign.Remove(a.Name))Later2();}if(a.On!=null&&a.On!=was){var c=State(Where(a.Name));if(c!=null&&c.Touched)hop[a.Name]=new ChannelState{Level=c.Level,Muted=c.Muted};}}}
 void Later2(){W.Dispatcher.BeginInvoke((Action)Later);}
 // Two volumes for an app that plays into a Nabra device: Windows holds the stream's volume, Nabra makes up the rest for you.
 readonly Dictionary<string,string> held=new Dictionary<string,string>();readonly HashSet<string> own=new HashSet<string>();
 void Balance(List<App> l){own.Clear();foreach(var key in Hub.Speakers){var on=l.Where(a=>a.On==key).ToList();var ch=on.Select(a=>Where(a.Name)).Distinct().ToList();var c=ch.Count==1?State(ch[0]):null;bool two=c!=null&&c.Split&&on.Count>0&&on.All(a=>Splitter.CanSplit(a.Name));float you=!two?1:c.Muted?0:c.Level,st=!two?1:Math.Max(.0005f,c.StreamMuted?0:c.Stream);var names=on.Select(a=>a.Name).ToList();if(two)foreach(var n in names)own.Add(n);
  string sig=two?string.Join("|",names)+you.ToString("R")+"/"+st.ToString("R"):"",old;held.TryGetValue(key,out old);if(sig==(old??"")&&(!two||on.All(a=>Math.Abs(a.Volume-st)<=st*.02f+1e-5f)))continue;held[key]=sig;hub.Cut(key);Thread.Sleep(30);if(two)Mixer.Set(names,st,false);else if(on.Count>0&&c!=null)Mixer.Set(names,c.Level,c.Muted);Thread.Sleep(150);hub.Gain(key,two?you/st:1,two?you:1);}}
 // The channel an app belongs to, or "" when it has none.
 string Where(string app){string k;lock(S.Assign)if(!S.Assign.TryGetValue(app,out k)&&!(spot.TryGetValue(app,out k)&&(k=k=="game"?"Game":k=="chat"?"Chat":null)!=null&&Info(k)!=null))k=Mixer.Guess(app);return Info(k)!=null?k:"";}
 bool fake,hover;int frames;double Loud(string k){if(fake){double t=clock.Elapsed.TotalSeconds,z=S.Layout.FindIndex(c=>c.Key==k)+1;return .5+.35*Math.Sin(t*(3+z)+z*2)*Math.Sin(t*7.3+z);}double m=0;foreach(var a in apps)if(a.Peak>m&&Where(a.Name)==k)m=a.Peak;return Ui.Loud(m);}
 double YouHear(string k){var s=St(k);return s.Muted?0:Loud(k)*s.Level;}double StreamHears(string k){var s=St(k);return s.StreamMuted?0:Loud(k)*s.Stream;}
 double MicIn(){return fake?.5+.4*Math.Sin(clock.Elapsed.TotalSeconds*5)*Math.Sin(clock.Elapsed.TotalSeconds*1.7):E.Running?Ui.Loud(E.InPeak):0;}double MicOut(){return fake?MicIn()*.8:E.Running&&!E.Mute?Ui.Loud(E.OutPeak):0;}double MicYou(){return E.Running&&E.Monitor?Ui.Loud(E.OutPeak)*S.EarLevel:0;}
 // An app is only routed separately once the two volumes really differ, so nothing gets extra delay before that.
 void Push(string k){var s=St(k);if(!s.Apart){s.Stream=s.Level;s.StreamMuted=s.Muted;s.Split=false;}else if(s.Muted!=s.StreamMuted||Math.Abs(s.Level-s.Stream)>.005)s.Split=true;s.Touched=true;lock(volLock)pending[k]=new ChannelState{Level=s.Level,Muted=s.Muted};Later();ShowRow(k);}
 void Connect(string k,bool stream,bool on){var s=St(k);if((stream?s.StreamMuted:s.Muted)==!on)return;s.Apart=true;if(stream)s.StreamMuted=!on;else s.Muted=!on;Push(k);}
 // The app takes the volume of the channel it lands in. "" takes it out of its channel.
 void Move(string n,string k){if(Where(n)==k)return;var o=k==""?new ChannelState{Level=St(Where(n)).Level}:St(k);lock(S.Assign)S.Assign[n]=k;lock(volLock)moved[n]=new ChannelState{Level=o.Level,Muted=o.Muted};Later();}
 void AddChannel(){if(S.Layout.Count>=Settings.MaxChannels)return;int n=1;while(S.Layout.Any(c=>c.Key=="C"+n))n++;var used=S.Layout.Select(c=>c.Color).ToList();int k=1;while(S.Layout.Any(c=>c.Name==T("Channel {0}",S.Layout.Count+k)))k++;
  S.Layout=S.Layout.Concat(new[]{new ChannelInfo{Key="C"+n,Name=T("Channel {0}",S.Layout.Count+k),Icon=ChannelInfo.Icons[Math.Min(11,3+S.Layout.Count-1)],Color=ChannelInfo.Colors.FirstOrDefault(c=>!used.Contains(c))??ChannelInfo.Colors[0]}}).ToList();editing="C"+n;Later();Strips();}
 void RemoveChannel(string k){var s=St(k);foreach(var a in apps.Where(a=>Where(a.Name)==k))lock(volLock)moved[a.Name]=new ChannelState{Level=s.Level};S.Layout=S.Layout.Where(c=>c.Key!=k).ToList();lock(S.Assign)foreach(var a in S.Assign.Where(x=>x.Value==k).Select(x=>x.Key).ToList())S.Assign.Remove(a);lock(S)S.Channels.Remove(k);if(editing==k)editing=null;Later();Strips();}
 void Shift(string k,int d){var l=S.Layout.ToList();int i=l.FindIndex(c=>c.Key==k),j=i+d;if(j<0||j>=l.Count)return;var x=l[i];l[i]=l[j];l[j]=x;S.Layout=l;Later();Strips();}

 void MixLoop(){while(!quit){try{var l=Mixer.All();var hop=new Dictionary<string,ChannelState>();Dictionary<string,ChannelState> todo;lock(volLock){todo=new Dictionary<string,ChannelState>(pending);pending.Clear();foreach(var x in moved)hop[x.Key]=x.Value;moved.Clear();}
   if(demo||Dry)apps=l;else{Spot(l,hop);Balance(l);var wants=new List<Want>();foreach(var a in l){var c=State(Where(a.Name));if(c!=null&&c.Split&&Splitter.CanSplit(a.Name)&&!own.Contains(a.Name))wants.Add(new Want{Name=a.Name,You=c.Muted?0:c.Level,Stream=c.StreamMuted?0:c.Stream});}
   split.Sync(wants,S.Ear);waiting=split.Waiting.ToArray();problem=split.Problem;var skip=new HashSet<string>(problem==null?wants.Select(w=>w.Name):new string[0]);skip.UnionWith(own);
   foreach(var a in l)if(!skip.Contains(a.Name)&&seen.Add(a.Name)){var k=Where(a.Name);var c=State(k);if(c!=null&&c.Touched&&!todo.ContainsKey(k))Mixer.Set(new[]{a.Name},c.Level,c.Muted);}
   foreach(var h in hop)if(!skip.Contains(h.Key))Mixer.Set(new[]{h.Key},h.Value.Level,h.Value.Muted);foreach(var t in todo){var nn=l.Select(a=>a.Name).Where(n=>Where(n)==t.Key&&!skip.Contains(n)).ToList();if(nn.Count>0)Mixer.Set(nn,t.Value.Level,t.Value.Muted);}apps=l;}}catch{}
  // Between full looks, read just the levels often enough for smooth movement.
  for(int i=0;i<(small?20:12)&&!quit;i++){Thread.Sleep(small?50:30);if(!small)try{foreach(var a in apps)Mixer.Poll(a);}catch{}lock(volLock)if(pending.Count+moved.Count>0)break;}}if(!demo&&!Dry)try{split.Release();}catch{}}

 // Slow part: words and lists. The moving parts are in Frame.
 string said;bool lost;void Tick(){if(clock.Elapsed.TotalSeconds-askAt>1){askAt=clock.Elapsed.TotalSeconds;UpTick();int q;gaming=SHQueryUserNotificationState(out q)==0&&(q==2||q==3)&&!W.IsActive&&!Quiet;}var pr=problem;if(pr!=said){said=pr;if(pr!=null)Say(Ui.Bad,pr);}bool bad=E.Running&&E.Error!=null&&!busy;if(bad&&!lost)Say(Ui.Bad,"Lost a sound device. Trying again\u2026");else if(!bad&&lost&&E.Running)Live();lost=bad;
  if(page=="Mixer")TickMixer();else if(page=="Flow")SyncFlow();
  else if(page=="Mic")TickMic(clock.Elapsed.TotalSeconds);}
 // 60 pictures a second, or 20 while a full-screen game is in front so the game keeps the power.
 [DllImport("shell32.dll")]static extern int SHQueryUserNotificationState(out int s);bool gaming;double loudAt,due,seenAt,askAt;
 // Runs once per screen refresh and moves everything that moves.
 void Frame(object o,EventArgs e){double n=clock.Elapsed.TotalSeconds,dt=n-last;/* Full speed while you are using the window, half when you only look at it, less behind other windows or a game. */bool use=W.IsMouseOver||loose!=null||hover;double step=!S.Motion?.1:gaming?1/12.0:use?1/60.0:W.IsActive||fake?1/30.0:1/20.0;var gap=TimeSpan.FromMilliseconds(step*900);if(beat.Interval!=gap)beat.Interval=gap;due=Math.Min(due+n-seenAt,step*2);seenAt=n;if(due<step-.002)return;due-=step;last=n;frames++;dt=Math.Min(dt,.1);
  if(page=="Mixer"){/* At full speed the meters move on every second picture, which saves a third of the work. */ribbon.Step(dt);if(use){if((frames&1)==0)return;dt*=2;}double m=MicOut();micYou.Step(MicYou(),dt);micStr.Step(m,dt);foreach(var r in rows){double l=Loud(r.K);var s=St(r.K);r.You.Step(s.Muted?0:l,dt);r.Str.Step((s.Apart?s.StreamMuted:s.Muted)?0:l,dt);}}
  else if(page=="Flow")StepFlow(dt);else if(page=="Mic")StepMic(dt);}
 // Draws a floating menu to a file, because it is not part of the window picture.
 static void Snap(FrameworkElement e,string path){e.UpdateLayout();var b=new RenderTargetBitmap((int)Math.Ceiling(e.ActualWidth),(int)Math.Ceiling(e.ActualHeight),96,96,PixelFormats.Pbgra32);b.Render(e);var p=new PngBitmapEncoder();p.Frames.Add(BitmapFrame.Create(b));using(var o=File.Create(path))p.Save(o);}
}
static class Program{
 [DllImport("kernel32.dll")]static extern bool SetDefaultDllDirectories(int f);[DllImport("kernel32.dll")]static extern bool SetProcessMitigationPolicy(int p,ref int f,IntPtr n);
 // Windows system files only: a planted DLL next to Nabra, or one from a network share, is not loaded.
 static void Lock(){SetDefaultDllDirectories(0x800);int f=5;SetProcessMitigationPolicy(10,ref f,new IntPtr(4));}
 [DllImport("user32.dll")]static extern bool AllowSetForegroundWindow(int p);
 [STAThread]static int Main(string[] a){Lock();if(a.Length>1&&a[0]=="--icon"){Shell.SaveIcon(a[1]);return 0;}
  if(a.Length>1&&a[0]=="--selftest"){string r=null;var t=new Thread(()=>r=SelfTest.Go());t.SetApartmentState(ApartmentState.MTA);t.Start();t.Join();File.WriteAllText(a[1],r);return r.Contains("ALL PASS")?0:1;}
  if(a.Length>1&&(a[0]=="--tone"||a[0]=="--splittest"||a[0]=="--gaps"||a[0]=="--crash"||a[0]=="--devtest"||a[0]=="--crashtest"||a[0]=="--aiprobs"||a[0]=="--aifile")){string r=null;var t=new Thread(()=>{if(a[0]=="--tone")SplitTest.Tone(int.Parse(a[1]),a.Length>2?double.Parse(a[2],CultureInfo.InvariantCulture):Guard.Amp);else if(a[0]=="--crash")SplitTest.Crash();else r=a[0]=="--aiprobs"?SplitTest.AiProbs(a[2]):a[0]=="--aifile"?SplitTest.AiFile(a[2],a[3],a[4]):a[0]=="--devtest"?SplitTest.Devices():a[0]=="--crashtest"?SplitTest.CrashTest():a[0]=="--gaps"?SplitTest.Gaps():SplitTest.Go();});t.SetApartmentState(ApartmentState.MTA);t.Start();t.Join();if(r!=null)File.WriteAllText(a[1],r);return 0;}
  // A switch this version does not know must never start a second full Nabra.
  if(a.Length>0&&!new[]{"--startup","--shot","--uitest","--idle","--perf","--live","--movetest"}.Contains(a[0]))return 2;
  bool auto=a.Length==1&&a[0]=="--startup",plain=a.Length==0||auto;bool first;using(var m=new Mutex(true,plain?"Nabra.App":"Nabra.Test"+System.Diagnostics.Process.GetCurrentProcess().Id,out first))using(var wake=new EventWaitHandle(false,EventResetMode.AutoReset,plain?"Nabra.Show":"Nabra.ShowTest"+System.Diagnostics.Process.GetCurrentProcess().Id)){if(!first){/* only one Nabra: bring the open one to the front and leave */AllowSetForegroundWindow(-1);wake.Set();return 0;}
   if(plain)AppDomain.CurrentDomain.UnhandledException+=(x,y)=>{var t=new Thread(()=>{try{var z=Settings.Load();if(z.Routed.Count>0||z.QuietId!=null)Splitter.Recover(z);}catch{}});t.SetApartmentState(ApartmentState.MTA);t.Start();t.Join(3000);};
   var app=new Application{ShutdownMode=ShutdownMode.OnMainWindowClose};bool shot=a.Length>1&&a[0]=="--shot",ut=a.Length>1&&a[0]=="--uitest",idle=a.Length>1&&a[0]=="--idle",pl=a.Length>1&&a[0]=="--live",pf=a.Length>1&&a[0]=="--perf"||pl,mt=a.Length>1&&a[0]=="--movetest"||ut||idle||pf;Shell.Dry=ut||idle||pf;Shell.Quiet=shot||ut||mt&&!idle&&!pf;Shell.Gpu=a.Contains("gpu");Wasapi.Plain=shot;
   var s=new Shell(shot,mt,shot||mt?(Lang.Codes.FirstOrDefault(c=>a.Contains(c))??"en"):null,Theme.All.Select(x=>x.Id).Concat(new[]{"own"}).FirstOrDefault(x=>a.Contains(x)));if(shot||mt){s.W.WindowStartupLocation=WindowStartupLocation.Manual;s.W.Left=-20000;s.W.Top=0;s.W.ShowInTaskbar=false;s.W.ShowActivated=false;}
   if(idle)s.W.Loaded+=(x,y)=>s.Idle2(int.Parse(a[1]),a.Contains("mic"),a.Length>2?a[2]:"Mixer");else if(mt)s.W.Loaded+=(x,y)=>s.W.Dispatcher.BeginInvoke((Action)(()=>{string r;try{r=pl?s.OnScreen():pf?s.Perf():ut?s.UiTest():s.MoveTest();}catch(Exception e){r=e.ToString();}File.WriteAllText(a[1],r);s.W.Close();}));if(shot)s.W.Loaded+=(x,y)=>s.Shot(a[1],a.Length>2?a[2]:"Mixer",a.Contains("live"));
   if(plain){var w=new Thread(()=>{while(true){wake.WaitOne();s.W.Dispatcher.BeginInvoke((Action)(()=>s.Show()));}});w.IsBackground=true;w.Start();app.SessionEnding+=(x,y)=>s.Leave();/* the installer asks a running Nabra to close properly before it replaces it */var quit=new EventWaitHandle(false,EventResetMode.AutoReset,"Nabra.Quit");var q=new Thread(()=>{quit.WaitOne();s.W.Dispatcher.BeginInvoke((Action)(()=>{s.Leave();s.W.Close();}));});q.IsBackground=true;q.Start();if(auto&&s.StartHidden()){app.MainWindow=s.W;app.Run();return 0;}s.W.Loaded+=(x,y)=>s.Tray();s.W.ContentRendered+=(x,y)=>s.Watch();}app.Run(s.W);return 0;}}
}}
