// NabraSetup.exe installs Nabra for the current user, with no unzipping. The same program without its payload is Uninstall.exe.
using System;using System.Collections.Generic;using System.Diagnostics;using System.Globalization;using System.IO;using System.Linq;using System.Reflection;using System.Runtime.InteropServices;using System.Security.Cryptography;using System.Threading;using System.Windows;using System.Windows.Controls;using System.Windows.Documents;using System.Windows.Input;using System.Windows.Interop;using System.Windows.Media;using System.Windows.Media.Imaging;using Microsoft.Win32;
[assembly:AssemblyTitle("Nabra Setup")][assembly:AssemblyProduct("Nabra")][assembly:AssemblyCompany("Nabra")][assembly:AssemblyCopyright("Copyright \u00a9 2026 Nabra")][assembly:AssemblyVersion("0.7.1.0")]
namespace NabraSetup{
static class Words{
 static readonly string[] Codes={"en","ar","de","ru","zh","ja"};public static int N=Math.Max(0,Array.IndexOf(Codes,CultureInfo.CurrentUICulture.TwoLetterISOLanguageName));public static bool Ar{get{return N==1;}}
 static readonly string[][] W={
  new[]{"Install Nabra","نصّب نبرة","Nabra installieren","Установить Nabra","安装 Nabra","Nabra をインストール"},
  new[]{"Install","نصّب","Installieren","Установить","安装","インストール"},
  new[]{"Nabra fixes how your mic sounds and gives Discord its own devices.","نبرة يحلّي صوت مايكك وينطي ديسكورد أجهزة خاصة بيه.","Nabra verbessert deinen Mikrofonklang und gibt Discord eigene Geräte.","Nabra улучшает звук микрофона и даёт Discord свои устройства.","Nabra 改善麦克风音质，并为 Discord 提供专属设备。","Nabra はマイクの音を整え、Discord 専用のデバイスを用意します。"},
  new[]{"Add Nabra's devices","ضيف أجهزة نبرة","Nabras Geräte hinzufügen","Добавить устройства Nabra","添加 Nabra 设备","Nabra のデバイスを追加"},
  new[]{"Windows asks you once. Your mouse, keyboard and other USB devices stop for a few seconds, so not in the middle of a game.","ويندوز يسألك مرة وحدة. الماوس والكيبورد وأجهزة USB توگف كم ثانية، فلا تسويها وإنت تلعب.","Windows fragt einmal nach. Maus, Tastatur und andere USB-Geräte setzen ein paar Sekunden aus, also nicht mitten im Spiel.","Windows спросит один раз. Мышь, клавиатура и другие USB-устройства отключатся на несколько секунд, поэтому не во время игры.","Windows 会询问一次。鼠标、键盘等 USB 设备会停几秒，请勿在游戏中进行。","Windows が一度だけ確認します。マウスやキーボードなどの USB 機器が数秒止まるので、ゲーム中は避けてください。"},
  new[]{"Already on this PC.","موجودة بحاسبتك.","Schon auf diesem PC.","Уже есть на этом ПК.","此电脑上已有。","この PC に導入済みです。"},
  new[]{"Put an icon on the desktop","حط أيقونة على سطح المكتب","Symbol auf den Desktop legen","Добавить значок на рабочий стол","在桌面放置图标","デスクトップにアイコンを置く"},
  new[]{"Open Nabra when the PC starts","افتح نبرة ويا الحاسبة","Nabra beim Start des PCs öffnen","Открывать Nabra при включении ПК","开机时打开 Nabra","PC の起動時に Nabra を開く"},
  new[]{"It opens quietly next to the clock, so your mic is always ready.","يفتح بهدوء يم الساعة، والمايك يبقى جاهز.","Nabra öffnet sich leise neben der Uhr, dein Mikrofon ist immer bereit.","Открывается незаметно у часов, микрофон всегда готов.","它会安静地在时钟旁打开，麦克风随时可用。","時計の横で静かに開き、マイクはいつでも使えます。"},
  new[]{"Installing means you accept the","من تنصّبه إنت توافق على","Mit der Installation akzeptierst du die","Устанавливая, ты принимаешь","安装即表示你接受","インストールすると次に同意したことになります："},
  new[]{"licence","الرخصة","Lizenz","лицензию","许可协议","ライセンス"},
  new[]{"Closing the old Nabra…","دا أسد نبرة القديم…","Altes Nabra wird geschlossen…","Закрываю старую Nabra…","正在关闭旧版 Nabra…","以前の Nabra を終了しています…"},
  new[]{"Copying Nabra…","دا أنسخ نبرة…","Nabra wird kopiert…","Копирую Nabra…","正在复制 Nabra…","Nabra をコピーしています…"},
  new[]{"Adding the devices. Say yes when Windows asks…","دا أضيف الأجهزة. وافق من يسألك ويندوز…","Geräte werden hinzugefügt. Sag Ja, wenn Windows fragt…","Добавляю устройства. Нажми «Да», когда Windows спросит…","正在添加设备。Windows 询问时请选择“是”…","デバイスを追加しています。Windows の確認で「はい」を選んでください…"},
  new[]{"Nabra is ready.","نبرة جاهز.","Nabra ist bereit.","Nabra готова.","Nabra 已就绪。","Nabra の準備ができました。"},
  new[]{"Open Nabra","افتح نبرة","Nabra öffnen","Открыть Nabra","打开 Nabra","Nabra を開く"},
  new[]{"Nabra is installed, but its devices are not. You can add them later in Nabra's settings.","نبرة تنصّب، بس أجهزته ما انضافت. تگدر تضيفها بعدين من إعدادات نبرة.","Nabra ist installiert, die Geräte aber nicht. Du kannst sie später in den Einstellungen hinzufügen.","Nabra установлена, но без устройств. Их можно добавить позже в настройках Nabra.","Nabra 已安装，但设备未添加。你可以稍后在设置中添加。","Nabra は入りましたが、デバイスは未追加です。あとで設定から追加できます。"},
  new[]{"Nabra is still open. Right-click its icon next to the clock, choose Quit, then try again.","نبرة بعده مفتوح. اضغط يمين على أيقونته يم الساعة، اختار «سد البرنامج»، وجرّب مرة ثانية.","Nabra läuft noch. Rechtsklick auf das Symbol neben der Uhr, „Beenden“ wählen und erneut versuchen.","Nabra ещё открыта. Нажми правой кнопкой на значок у часов, выбери «Выйти» и попробуй снова.","Nabra 仍在运行。右键点击时钟旁的图标，选择“退出”，然后重试。","Nabra がまだ動いています。時計の横のアイコンを右クリックして「終了」を選び、もう一度試してください。"},
  new[]{"Something went wrong: ","صار خطأ: ","Etwas ist schiefgelaufen: ","Что-то пошло не так: ","出错了：","問題が起きました："},
  new[]{"Try again","جرّب مرة ثانية","Erneut versuchen","Попробовать снова","重试","もう一度"},
  new[]{"Remove Nabra","امسح نبرة","Nabra entfernen","Удалить Nabra","卸载 Nabra","Nabra を削除"},
  new[]{"This removes Nabra from this PC.","هذا يمسح نبرة من حاسبتك.","Das entfernt Nabra von diesem PC.","Nabra будет удалена с этого ПК.","这将从此电脑中移除 Nabra。","この PC から Nabra を削除します。"},
  new[]{"Remove","امسح","Entfernen","Удалить","卸载","削除"},
  new[]{"Also delete my presets and settings","امسح أصواتي وإعداداتي هم","Auch meine Voreinstellungen und Einstellungen löschen","Удалить также мои пресеты и настройки","同时删除我的预设和设置","プリセットと設定も削除する"},
  new[]{"Nabra is gone. Its driver, USBip, stays until you remove it in Windows Settings > Apps.","انمسح نبرة. الدرايفر USBip يبقى لحد ما تمسحه من إعدادات ويندوز > التطبيقات.","Nabra ist entfernt. Der Treiber USBip bleibt, bis du ihn in den Windows-Einstellungen > Apps entfernst.","Nabra удалена. Драйвер USBip останется, пока ты не удалишь его в «Параметры Windows > Приложения».","Nabra 已移除。驱动 USBip 会保留，可在 Windows 设置 > 应用中卸载。","Nabra を削除しました。ドライバー USBip は Windows の設定 > アプリから削除できます。"},
  new[]{"Updating Nabra…","دا أحدّث نبرة…","Nabra wird aktualisiert…","Обновляю Nabra…","正在更新 Nabra…","Nabra を更新しています…"},
  new[]{"It opens again by itself in a few seconds.","يرجع ينفتح وحده بعد كم ثانية.","Es öffnet sich gleich von selbst wieder.","Она сама откроется через несколько секунд.","几秒后会自动重新打开。","数秒後に自動でまた開きます。"},
  new[]{"Close","سد","Schließen","Закрыть","关闭","閉じる"}};
 public static string T(string s){var r=W.FirstOrDefault(x=>x[0]==s);if(r==null)throw new Exception("no translation: "+s);return r[N];}
 public static string Check(){foreach(var r in W)if(r.Length!=6||r.Any(string.IsNullOrWhiteSpace))return r[0];return null;}
}
static class Work{
 public const string DriverSum="38cad6d4432b52d5bb9409d9ad03b72fdffc4ada4cd3a48fbeca1a2752a8518a",DriverFile="USBip-0.9.8.1-x64.exe";
 // Every file that is installed, and nothing else is ever deleted.
 public static readonly string[] Files={"Nabra.exe","LICENSE.txt","THIRD-PARTY.txt","Uninstall.exe",@"driver\"+DriverFile};
 public static string Test;// a folder for the automatic check: nothing outside it is touched
 public static string Dir{get{return Test!=null?Path.Combine(Test,"Nabra"):Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","Nabra");}}
 static string Menu{get{return Path.Combine(Test??Environment.GetFolderPath(Environment.SpecialFolder.Programs),"Nabra.lnk");}}
 static string Desk{get{return Path.Combine(Test??Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),Test!=null?"Desk.lnk":"Nabra.lnk");}}
 static string Key{get{return Test!=null?@"Software\NabraSetupTest":@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Nabra";}}const string Run=@"Software\Microsoft\Windows\CurrentVersion\Run";
 public static bool HasDriver{get{return File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"USBip","usbip.exe"));}}
 public static Stream Res(string n){return Assembly.GetExecutingAssembly().GetManifestResourceStream(n);}
 public static bool HasPayload{get{using(var s=Res("Nabra.exe"))return s!=null;}}
 static bool Open{get{Mutex m;try{if(!Mutex.TryOpenExisting("Nabra.App",out m))return false;m.Dispose();return true;}catch(UnauthorizedAccessException){return true;}}}
 // Asks a running Nabra to close properly, so its devices and Windows' sound settings are put back. It is never killed.
 public static bool Quit(){if(Test!=null)return true;for(int i=0;i<60;i++){if(!Open)return true;if(i%20==0){EventWaitHandle e;if(EventWaitHandle.TryOpenExisting("Nabra.Quit",out e)){e.Set();e.Dispose();}}Thread.Sleep(200);}return !Open;}
 // On unless it was already asked and switched off.
 public static bool Boot{get{using(var k=Registry.CurrentUser.OpenSubKey(Key))if(k==null||k.GetValue("BootAsked")==null)return true;using(var k=Registry.CurrentUser.OpenSubKey(Run))return k!=null&&k.GetValue("Nabra")!=null;}}
 public static void Copy(bool desk,bool boot){string dir=Dir;Directory.CreateDirectory(Path.Combine(dir,"driver"));
  foreach(var f in Files){string to=Path.Combine(dir,f),tmp=to+".new";using(var s=Res(f.Replace("driver\\","")))using(var o=File.Create(tmp))s.CopyTo(o);for(int i=0;;i++)try{if(File.Exists(to))File.Delete(to);File.Move(tmp,to);break;}catch(Exception){if(i>24)throw;Thread.Sleep(200);}}
  string exe=Path.Combine(dir,"Nabra.exe");Link(Menu,exe,dir);if(desk)Link(Desk,exe,dir);
  using(var k=Registry.CurrentUser.CreateSubKey(Key)){k.SetValue("DisplayName","Nabra");k.SetValue("DisplayVersion",Assembly.GetExecutingAssembly().GetName().Version.ToString(3));k.SetValue("Publisher","Nabra");k.SetValue("DisplayIcon",exe);k.SetValue("InstallLocation",dir);k.SetValue("UninstallString","\""+Path.Combine(dir,"Uninstall.exe")+"\"");k.SetValue("URLInfoAbout","https://nabra-audio.pages.dev/");k.SetValue("BootAsked",1);k.SetValue("NoModify",1);k.SetValue("NoRepair",1);k.SetValue("EstimatedSize",(int)(Files.Sum(f=>new FileInfo(Path.Combine(dir,f)).Length)/1024));}
  if(Test==null)using(var k=Registry.CurrentUser.CreateSubKey(Run))if(boot)k.SetValue("Nabra","\""+exe+"\" --startup");else k.DeleteValue("Nabra",false);}
 static void Link(string at,string exe,string dir){var t=Type.GetTypeFromProgID("WScript.Shell");object sh=Activator.CreateInstance(t),l=t.InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,sh,new object[]{at});var y=l.GetType();Action<string,string> set=(n,v)=>y.InvokeMember(n,BindingFlags.SetProperty,null,l,new object[]{v});set("TargetPath",exe);set("WorkingDirectory",dir);set("Description","Nabra");y.InvokeMember("Save",BindingFlags.InvokeMethod,null,l,null);}
 // The driver's own signed installer, unchanged. It is held open while it runs, so nothing can swap it after the check.
 public static bool Driver(){if(HasDriver)return true;string p=Path.Combine(Dir,"driver",DriverFile);using(var f=new FileStream(p,FileMode.Open,FileAccess.Read,FileShare.Read)){using(var s=SHA256.Create())if(string.Concat(s.ComputeHash(f).Select(b=>b.ToString("x2")))!=DriverSum)return false;
   try{using(var r=Process.Start(new ProcessStartInfo(p,"/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /COMPONENTS=\"main,client\" /TASKS=\"vcredist\""){UseShellExecute=true,Verb="runas"}))r.WaitForExit(300000);}catch(System.ComponentModel.Win32Exception){return false;}}return HasDriver;}
 public static void Launch(){Process.Start(new ProcessStartInfo(Path.Combine(Dir,"Nabra.exe")){UseShellExecute=true,WorkingDirectory=Dir});}
 // The update that Nabra itself starts: same folder, same choices as before, nothing to press.
 public static bool Refresh(){if(!Quit())return false;Copy(File.Exists(Desk),Boot);return true;}
 public static void Remove(bool mine){string dir=Dir,me=Assembly.GetExecutingAssembly().Location;
  // A running program can't delete itself, but it can be moved out of the way.
  string un=Path.Combine(dir,"Uninstall.exe");if(string.Equals(me,un,StringComparison.OrdinalIgnoreCase))File.Move(un,Path.Combine(Path.GetTempPath(),"Nabra-uninstall-"+Guid.NewGuid().ToString("N").Substring(0,8)+".exe"));
  foreach(var f in Files){string p=Path.Combine(dir,f);if(File.Exists(p))File.Delete(p);}foreach(var d in new[]{Path.Combine(dir,"driver"),dir})if(Directory.Exists(d)&&!Directory.EnumerateFileSystemEntries(d).Any())Directory.Delete(d);
  foreach(var l in new[]{Menu,Desk})if(File.Exists(l))File.Delete(l);Registry.CurrentUser.DeleteSubKeyTree(Key,false);
  if(Test==null){using(var k=Registry.CurrentUser.OpenSubKey(Run,true))if(k!=null)k.DeleteValue("Nabra",false);if(mine){string s=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"Nabra");foreach(var f in new[]{"settings.json","settings.json.bak","settings.json.tmp"})File.Delete(Path.Combine(s,f));if(Directory.Exists(s)&&!Directory.EnumerateFileSystemEntries(s).Any())Directory.Delete(s);}}}
}
class Win:Window{
 public const string Ice="#8FD9EA";readonly bool add;readonly StackPanel body=new StackPanel();readonly CheckBox devs,desk,boot,mine;readonly TextBlock say;readonly Button go;readonly ProgressBar bar;readonly FrameworkElement opts;bool busy,done;
 internal static Brush B(string c){var b=(Brush)new BrushConverter().ConvertFromString(c);b.Freeze();return b;}static string T(string s){return Words.T(s);}
 internal static TextBlock Tx(string s,double z,string c){return new TextBlock{Text=s,FontSize=z,Foreground=B(c),TextWrapping=TextWrapping.Wrap,LineHeight=z*1.45};}
 static CheckBox Ck(string s,string more,bool on){var p=new StackPanel{Margin=new Thickness(8,-2,0,0)};p.Children.Add(Tx(s,14.5,"#F5F3EA"));if(more!=null)p.Children.Add(Tx(more,12.5,"#B5CCCD"));return new CheckBox{Content=p,IsChecked=on,Margin=new Thickness(0,0,0,13),Cursor=Cursors.Hand,Foreground=B("#F5F3EA")};}
 internal static BitmapImage Img(string n){var i=new BitmapImage();i.BeginInit();i.CacheOption=BitmapCacheOption.OnLoad;i.StreamSource=Work.Res(n);i.EndInit();i.Freeze();return i;}
 public Win(bool add){this.add=add;RenderOptions.ProcessRenderMode=RenderMode.SoftwareOnly;Title=T(add?"Install Nabra":"Remove Nabra");Width=600;SizeToContent=SizeToContent.Height;ResizeMode=ResizeMode.NoResize;WindowStyle=WindowStyle.None;WindowStartupLocation=WindowStartupLocation.CenterScreen;FontFamily=new FontFamily("Segoe UI Variable Text, Segoe UI");FlowDirection=Words.Ar?FlowDirection.RightToLeft:FlowDirection.LeftToRight;Icon=Img("logo.png");UseLayoutRounding=true;
  var g=new Grid{Background=new LinearGradientBrush((Color)ColorConverter.ConvertFromString("#0F4250"),(Color)ColorConverter.ConvertFromString("#04151E"),-62)};
  g.Children.Add(body);body.Margin=new Thickness(44,40,44,32);g.MouseLeftButtonDown+=(a,e)=>{if(e.ButtonState==MouseButtonState.Pressed)DragMove();};
  body.Children.Add(new Image{Source=Img("word.png"),Width=430,HorizontalAlignment=HorizontalAlignment.Center,FlowDirection=FlowDirection.LeftToRight,Margin=new Thickness(0,0,0,22)});System.Windows.Automation.AutomationProperties.SetName(body.Children[0],"Nabra نبرة");
  var o=new StackPanel();opts=o;var lead=Tx(T(add?"Nabra fixes how your mic sounds and gives Discord its own devices.":"This removes Nabra from this PC."),15.5,"#F5F3EA");lead.Margin=new Thickness(0,0,0,20);o.Children.Add(lead);
  if(add){bool has=Work.HasDriver;devs=Ck(T("Add Nabra's devices"),T(has?"Already on this PC.":"Windows asks you once. Your mouse, keyboard and other USB devices stop for a few seconds, so not in the middle of a game."),true);devs.IsEnabled=!has;desk=Ck(T("Put an icon on the desktop"),null,true);boot=Ck(T("Open Nabra when the PC starts"),T("It opens quietly next to the clock, so your mic is always ready."),Work.Boot);o.Children.Add(devs);o.Children.Add(boot);o.Children.Add(desk);
   var l=Tx("",12.5,"#B5CCCD");l.Inlines.Add(new Run(T("Installing means you accept the")+" "));var h=new Hyperlink(new Run(T("licence"))){Foreground=B(Ice)};h.Click+=(a,e)=>Licence();l.Inlines.Add(h);l.Margin=new Thickness(0,4,0,0);o.Children.Add(l);}
  else{mine=Ck(T("Also delete my presets and settings"),null,false);o.Children.Add(mine);}
  body.Children.Add(o);say=Tx("",15,"#F5F3EA");say.Visibility=Visibility.Collapsed;System.Windows.Automation.AutomationProperties.SetLiveSetting(say,System.Windows.Automation.AutomationLiveSetting.Polite);body.Children.Add(say);
  bar=new ProgressBar{Height=5,IsIndeterminate=true,Foreground=B(Ice),Background=B("#14485a"),BorderThickness=new Thickness(0),Margin=new Thickness(0,16,0,0),Visibility=Visibility.Collapsed};body.Children.Add(bar);
  var row=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,26,0,0)};go=Bt(T(add?"Install":"Remove"),Ice,"#07202b",true);go.Click+=(a,e)=>Go();var no=Bt(T("Close"),"#14485a","#F5F3EA",false);no.IsCancel=true;no.Click+=(a,e)=>Close();row.Children.Add(go);row.Children.Add(no);body.Children.Add(row);
  Content=new Border{BorderBrush=B("#3F7F8C"),BorderThickness=new Thickness(1),Child=g};Closing+=(a,e)=>{if(busy)e.Cancel=true;};Loaded+=(a,e)=>go.Focus();}
 internal static Button Bt(string s,string bg,string fg,bool main){var f=new FrameworkElementFactory(typeof(Border));f.Name="b";f.SetValue(Border.CornerRadiusProperty,new CornerRadius(12));f.SetValue(Border.BackgroundProperty,B(bg));f.SetValue(Border.PaddingProperty,new Thickness(26,11,26,12));f.SetValue(Border.BorderThicknessProperty,new Thickness(2));f.SetValue(Border.BorderBrushProperty,B(bg));var c=new FrameworkElementFactory(typeof(ContentPresenter));c.SetValue(HorizontalAlignmentProperty,HorizontalAlignment.Center);f.AppendChild(c);var t=new ControlTemplate(typeof(Button)){VisualTree=f};
  var k=new Trigger{Property=IsKeyboardFocusedProperty,Value=true};k.Setters.Add(new Setter(Border.BorderBrushProperty,B("#F5F3EA"),"b"));t.Triggers.Add(k);var h=new Trigger{Property=IsMouseOverProperty,Value=true};h.Setters.Add(new Setter(Border.BackgroundProperty,B(main?"#B4E8F4":"#1c5a6c"),"b"));t.Triggers.Add(h);var x=new Trigger{Property=IsEnabledProperty,Value=false};x.Setters.Add(new Setter(OpacityProperty,.45));t.Triggers.Add(x);
  return new Button{Content=s,Template=t,Foreground=B(fg),FontSize=15,FontWeight=FontWeights.SemiBold,Cursor=Cursors.Hand,Margin=new Thickness(0,0,12,0),IsDefault=main,FocusVisualStyle=null};}
 void Licence(){string s;using(var r=new StreamReader(Work.Res("LICENSE.txt")))s=r.ReadToEnd();new Window{Title=T("licence"),Owner=this,Width=620,Height=560,WindowStartupLocation=WindowStartupLocation.CenterOwner,Icon=Icon,Content=new TextBox{Text=s,IsReadOnly=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Padding=new Thickness(20),BorderThickness=new Thickness(0),FontSize=13.5,Background=B("#1c5a6c"),Foreground=B("#F5F3EA")}}.ShowDialog();}
 void Say(string s,bool work){Dispatcher.Invoke((Action)(()=>{opts.Visibility=Visibility.Collapsed;say.Visibility=Visibility.Visible;say.Text=s;bar.Visibility=work?Visibility.Visible:Visibility.Collapsed;}));}
 public void Go(){if(busy)return;if(done){if(add)Work.Launch();Close();return;}busy=true;go.IsEnabled=false;bool d=add&&devs.IsChecked==true,k=add&&desk.IsChecked==true,s=add&&boot.IsChecked==true,m=!add&&mine.IsChecked==true;
  var t=new Thread(()=>{string end,btn=null;bool ok=false;try{Say(T("Closing the old Nabra…"),true);if(!Work.Quit())end=T("Nabra is still open. Right-click its icon next to the clock, choose Quit, then try again.");
    else if(add){Say(T("Copying Nabra…"),true);Work.Copy(k,s);bool dev=true;if(d&&!Work.HasDriver){Say(T("Adding the devices. Say yes when Windows asks…"),true);dev=Work.Driver();}ok=true;btn=T("Open Nabra");end=T(dev?"Nabra is ready.":"Nabra is installed, but its devices are not. You can add them later in Nabra's settings.");}
    else{Work.Remove(m);ok=true;end=T("Nabra is gone. Its driver, USBip, stays until you remove it in Windows Settings > Apps.");}}catch(Exception x){end=T("Something went wrong: ")+x.Message;}
   Say(end,false);Dispatcher.BeginInvoke((Action)(()=>{busy=false;done=ok;go.IsEnabled=true;if(ok&&!add)go.Visibility=Visibility.Collapsed;else go.Content=btn??T("Try again");Activate();go.Focus();}));});t.SetApartmentState(ApartmentState.STA);t.IsBackground=true;t.Start();}
 public void Shot(string path){Draw(this,path);}
 public static void Draw(Window w,string path){w.UpdateLayout();var e=(FrameworkElement)w.Content;var b=new RenderTargetBitmap((int)Math.Ceiling(e.ActualWidth),(int)Math.Ceiling(e.ActualHeight),96,96,PixelFormats.Pbgra32);b.Render(w);var p=new PngBitmapEncoder();p.Frames.Add(BitmapFrame.Create(b));using(var o=File.Create(path))p.Save(o);}
}
// A small note while an update runs. It closes by itself and Nabra comes back.
class Note:Window{
 readonly TextBlock head,more;readonly ProgressBar bar;readonly Button again,close;readonly StackPanel row;bool busy;
 public Note(){RenderOptions.ProcessRenderMode=RenderMode.SoftwareOnly;Title="Nabra";Width=440;SizeToContent=SizeToContent.Height;ResizeMode=ResizeMode.NoResize;WindowStyle=WindowStyle.None;WindowStartupLocation=WindowStartupLocation.CenterScreen;FontFamily=new FontFamily("Segoe UI Variable Text, Segoe UI");FlowDirection=Words.Ar?FlowDirection.RightToLeft:FlowDirection.LeftToRight;Icon=Win.Img("logo.png");UseLayoutRounding=true;
  var b=new StackPanel{Margin=new Thickness(30,26,30,28)};head=Win.Tx(Words.T("Updating Nabra…"),18,"#F5F3EA");head.FontWeight=FontWeights.SemiBold;more=Win.Tx(Words.T("It opens again by itself in a few seconds."),13.5,"#B5CCCD");System.Windows.Automation.AutomationProperties.SetLiveSetting(more,System.Windows.Automation.AutomationLiveSetting.Polite);bar=new ProgressBar{Height=5,IsIndeterminate=true,Foreground=Win.B(Win.Ice),Background=Win.B("#14485a"),BorderThickness=new Thickness(0),Margin=new Thickness(0,18,0,0)};b.Children.Add(head);b.Children.Add(more);b.Children.Add(bar);
  row=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(0,18,0,0),Visibility=Visibility.Collapsed};again=Win.Bt(Words.T("Try again"),Win.Ice,"#07202b",true);again.Click+=(a,e)=>Go();close=Win.Bt(Words.T("Close"),"#14485a","#F5F3EA",false);close.IsCancel=true;close.Click+=(a,e)=>Close();row.Children.Add(again);row.Children.Add(close);b.Children.Add(row);
  Content=new Border{BorderBrush=Win.B("#3F7F8C"),BorderThickness=new Thickness(1),Background=new LinearGradientBrush((Color)ColorConverter.ConvertFromString("#0F4250"),(Color)ColorConverter.ConvertFromString("#04151E"),-62),Child=b};Closing+=(a,e)=>{if(busy)e.Cancel=true;};}
 public void Go(){if(busy)return;busy=true;row.Visibility=Visibility.Collapsed;bar.Visibility=Visibility.Visible;head.Text=Words.T("Updating Nabra…");more.Text=Words.T("It opens again by itself in a few seconds.");
  var t=new Thread(()=>{string bad=null;try{if(!Work.Refresh())bad=Words.T("Nabra is still open. Right-click its icon next to the clock, choose Quit, then try again.");else Work.Launch();}catch(Exception x){bad=Words.T("Something went wrong: ")+x.Message;}
   Dispatcher.BeginInvoke((Action)(()=>{busy=false;if(bad==null){Close();return;}more.Text=bad;bar.Visibility=Visibility.Collapsed;row.Visibility=Visibility.Visible;Activate();again.Focus();}));});t.SetApartmentState(ApartmentState.STA);t.IsBackground=true;t.Start();}
}
static class Program{
 [DllImport("kernel32.dll")]static extern bool SetDefaultDllDirectories(int f);
 [STAThread]static int Main(string[] a){SetDefaultDllDirectories(0x800);/* Windows' own files only, so a planted DLL in the Downloads folder is not loaded */bool add=Work.HasPayload;
  if(a.Length==2&&a[0]=="--test"){Work.Test=Path.GetFullPath(a[1]);string r;try{r=Words.Check();if(r==null){if(add&&File.Exists(Path.Combine(Work.Dir,"Nabra.exe")))Work.Refresh();else if(add)Work.Copy(true,true);else Work.Remove(false);r="OK";}}catch(Exception x){r=x.ToString();}File.WriteAllText(Path.Combine(Work.Test,add?"install.txt":"remove.txt"),r);return 0;}
  if(a.Length==4&&a[0]=="--shot"){Words.N=int.Parse(a[2]);var w=new Note{ShowInTaskbar=false,ShowActivated=false,WindowStartupLocation=WindowStartupLocation.Manual,Left=-20000};w.Show();Win.Draw(w,a[1]);w.Close();return 0;}
  if(a.Length==3&&a[0]=="--shot"){Words.N=int.Parse(a[2]);var w=new Win(add){ShowInTaskbar=false,ShowActivated=false,WindowStartupLocation=WindowStartupLocation.Manual,Left=-20000};w.Show();w.Shot(a[1]);w.Close();return 0;}
  bool first;using(new Mutex(true,"Nabra.Setup",out first)){if(!first)return 0;if(add&&a.Length==1&&a[0]=="--update"){var n=new Note();n.Loaded+=(q,e)=>n.Go();new Application().Run(n);}else new Application().Run(new Win(add));}return 0;}
}}
