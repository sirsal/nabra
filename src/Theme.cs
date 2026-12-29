using System;using System.Collections.Generic;using System.Globalization;using System.Linq;using System.Windows;using System.Windows.Media;
namespace Nabra{
public class Theme{
 public string Id,Name,BgA,BgB,Side,Panel,Raised,Pop,Line,Ink,Text,Soft,Voice,Voice2,Good,Glow1,Glow2,OnVoice="#FF1A1210",Knob="#FFFFF8F0";public bool Glass,Light;
 public static readonly Theme[] All={
  new Theme{Id="carpet",Name="Night carpet",BgA="#FF05161F",BgB="#FF0E3A49",Side="#70030707",Panel="#D20C303C",Raised="#FF14465A",Pop="#FF0F3947",Line="#FF3F7F8C",Ink="#FF041219",Text="#FFEEF7F9",Soft="#FFA9C7D0",Voice="#FF8FD9EA",Voice2="#FF7FE0C8",Good="#FF5CC48A",Glow1="#243FA9C8",Glow2="#1C2A9FAE"},
  Make("arctic","Arctic","#123244","#A9E9FF","#86EBCB","#040C18",2),
  Make("aurora","Aurora","#06302F","#7CFFB2","#B58CFF","#2A1250",1.7),
  new Theme{Id="dusk",Name="Dusk",BgA="#FF33203F",BgB="#FF171228",Side="#66130D20",Panel="#B8302347",Raised="#FF42315F",Pop="#FF42315F",Line="#FF5E4B7E",Ink="#FF150F22",Text="#FFF5EDFC",Soft="#FFBDADD4",Voice="#FFFFA283",Voice2="#FFC98AFF",Good="#FF9BD6A2",Glow1="#58FF7A6B",Glow2="#48884DFF"},
  new Theme{Id="night",Name="Night",BgA="#FF11203D",BgB="#FF0A1020",Side="#66070C19",Panel="#B8162545",Raised="#FF21355D",Pop="#FF21355D",Line="#FF354C79",Ink="#FF080E1C",Text="#FFE9F1FF",Soft="#FFA2B5D8",Voice="#FF8FBCFF",Voice2="#FF8D8BFF",Good="#FF86D9B4",Glow1="#3C4A7DFF",Glow2="#307FD8FF"},
  new Theme{Id="obsidian",Name="Obsidian",BgA="#FF121216",BgB="#FF070709",Side="#FF0B0B0E",Panel="#F016161B",Raised="#FF24242B",Pop="#FF24242B",Line="#FF383842",Ink="#FF040406",Text="#FFF1F1F6",Soft="#FFA0A0AF",Voice="#FFB9A0FF",Voice2="#FF73E2D3",Good="#FF73E2B0",Glow1="#20B69CFF",Glow2="#186FE0D0"},
  new Theme{Id="translucent",Name="Translucent",BgA="#A81C1822",BgB="#8C131019",Side="#50000000",Panel="#5C2A2534",Raised="#8C443D52",Pop="#FF2E2839",Line="#50FFFFFF",Ink="#80000000",Text="#FFF8F4FC",Soft="#FFCFC6DA",Voice="#FFFFB67E",Voice2="#FFD892FF",Good="#FFA6DFA0",Glow1="#28FF9E6B",Glow2="#207F6BFF",Glass=true},
  new Theme{Id="dark",Name="Dark",BgA="#FF1C1D20",BgB="#FF151618",Side="#FF111214",Panel="#FF232428",Raised="#FF303237",Pop="#FF303237",Line="#FF464950",Ink="#FF0F1012",Text="#FFF1F2F4",Soft="#FFA9ADB6",Voice="#FF55D6AA",Voice2="#FF55AEDD",Good="#FF8BD66F",Glow1="#00000000",Glow2="#00000000"},
  new Theme{Id="forest",Name="Forest",BgA="#FF1A2C22",BgB="#FF0D1611",Side="#66080F0B",Panel="#B81E3228",Raised="#FF2C4537",Pop="#FF2C4537",Line="#FF42604F",Ink="#FF09110C",Text="#FFEFF6EE",Soft="#FFABC2AE",Voice="#FFE0CA70",Voice2="#FF82CF93",Good="#FF9BD67A",Glow1="#405FA870",Glow2="#30D9C36A"},
  new Theme{Id="ocean",Name="Ocean",BgA="#FF0D2D3A",BgB="#FF07151D",Side="#66051017",Panel="#B8103441",Raised="#FF1B4858",Pop="#FF1B4858",Line="#FF306678",Ink="#FF051118",Text="#FFE7F8FB",Soft="#FF98BFCA",Voice="#FF55E3D3",Voice2="#FF62B0FF",Good="#FF8BE0A0",Glow1="#402FC7C7",Glow2="#303D7BFF"},
  new Theme{Id="sakura",Name="Sakura",BgA="#FF3F2633",BgB="#FF1F131A",Side="#66170D12",Panel="#B8462C39",Raised="#FF5D3C4C",Pop="#FF5D3C4C",Line="#FF7B5565",Ink="#FF1A0F15",Text="#FFFFF1F5",Soft="#FFDDB8C5",Voice="#FFFFA3BF",Voice2="#FFFFCB93",Good="#FFB4D99A",Glow1="#48FF7FA5",Glow2="#30FFB070"},
  new Theme{Id="latte",Name="Latte",BgA="#FFF6EDE2",BgB="#FFE8DACA",Side="#70D3BFA9",Panel="#E8FFFCF7",Raised="#FFF1E5D7",Pop="#FFFFFAF3",Line="#FFD3BFA9",Ink="#FFDCCAB6",Text="#FF35251C",Soft="#FF745D4C",Voice="#FFB9541F",Voice2="#FF9E3C60",Good="#FF55802F",Glow1="#38F0A050",Glow2="#28E07A8A",OnVoice="#FFFFFFFF",Knob="#FFFFFFFF",Light=true},
  Make("wine","Wine","#3A1420","#FF7F8E","#F2B45A"),
  Make("rosegold","Rose gold","#33211F","#F3B2A0","#E9CB8F"),
  Make("espresso","Espresso","#2A1D14","#D9A776","#E8D2B0"),
  Make("sunset","Sunset","#3B1B2E","#FF9A56","#FF5F8F"),
  Make("grape","Grape","#26154A","#C08BFF","#FF8AD0"),
  Make("neon","Neon","#0E0A1C","#FF4FD8","#36E6FF"),
  Make("emerald","Emerald","#0C2B25","#4FE0A0","#E6C767"),
  Make("mono","Mono","#1B1B1B","#F2F2F2","#9A9A9A"),
  Make("lavender","Lavender","#EDE8F8","#6A45B8","#B03A78"),
  Make("vapor","Vaporwave","#33105A","#5CF0FF","#FF6EC7","#7A1E5C",1.8),
  Make("bloodmoon","Blood moon","#14080A","#FF4D3D","#FFC46B","#330A0E",2.2),
  new Theme{Id="stone",Name="Shanasheel",BgA="#FF4A2712",BgB="#FF26140A",Side="#5C1E0F07",Panel="#D24A2E1C",Raised="#FF65422B",Pop="#FF553622",Line="#FF84624A",Ink="#FF1D0F07",Text="#FFFCF2E2",Soft="#FFDCC8AB",Voice="#FFECBC78",Voice2="#FFE2805C",Good="#FFBFD08C",Glow1="#78A8541F",Glow2="#386FB0A2"},
  new Theme{Id="fig",Name="Fig",BgA="#FF301211",BgB="#FF181611",Side="#80120C09",Panel="#D8302B21",Raised="#FF4A3E32",Pop="#FF3D3429",Line="#FF645542",Ink="#FF110E0A",Text="#FFF3EADD",Soft="#FFC7B7A2",Voice="#FFCDB28D",Voice2="#FFC4695F",Good="#FFB3BD87",Glow1="#70602422",Glow2="#40856F57"},
  Make("volt","Volt","#101114","#D8FF3E","#8E7BFF","#1A1C22",1.3),
  new Theme{Id="hearth",Name="Ember",BgA="#FF2A1B15",BgB="#FF15100F",Side="#66100A08",Panel="#C42F211B",Raised="#FF402E27",Pop="#FF402E27",Line="#FF5C463C",Ink="#FF170F0D",Text="#FFF8ECE1",Soft="#FFC8AF9D",Voice="#FFF4A95E",Voice2="#FFE56E5C",Good="#FFA9C97E",Glow1="#5CE8783C",Glow2="#38B8466E"}};
 // The theme you mix yourself, from three colours.
 public static Theme Own=Make("own","Your colours","#1C2333","#7FC8FF","#FFB57A");
 static string H(Color c,int a=255){return "#"+a.ToString("X2")+c.R.ToString("X2")+c.G.ToString("X2")+c.B.ToString("X2");}
 public static Color Hsv(double h,double s,double v){h=(h%360+360)%360/60;int i=(int)h;double f=h-i,p=v*(1-s),q=v*(1-s*f),t=v*(1-s*(1-f));double r=i==0||i==5?v:i==1?q:i==4?t:p,g=i==1||i==2?v:i==0?t:i==3?q:p,b=i==3||i==4?v:i==2?t:i==5?q:p;return Color.FromRgb((byte)Math.Round(r*255),(byte)Math.Round(g*255),(byte)Math.Round(b*255));}
 public static double[] ToHsv(Color c){double r=c.R/255.0,g=c.G/255.0,b=c.B/255.0,m=Math.Max(r,Math.Max(g,b)),n=Math.Min(r,Math.Min(g,b)),d=m-n,h=d==0?0:m==r?60*((g-b)/d):m==g?60*((b-r)/d+2):60*((r-g)/d+4);return new[]{(h+360)%360,m==0?0:d/m,m};}
 public static double Lum(Color c){Func<byte,double> f=x=>{double z=x/255.0;return z<=.03928?z/12.92:Math.Pow((z+.055)/1.055,2.4);};return .2126*f(c.R)+.7152*f(c.G)+.0722*f(c.B);}
 public static double Contrast(Color a,Color b){double p=Lum(a),q=Lum(b);return (Math.Max(p,q)+.05)/(Math.Min(p,q)+.05);}
 static Color Mix(Color a,Color b,double k){return Color.FromRgb((byte)(a.R+(b.R-a.R)*k),(byte)(a.G+(b.G-a.G)*k),(byte)(a.B+(b.B-a.B)*k));}
 // Pushes a colour towards the ink until it can be read on the surface behind it.
 static Color Clear(Color c,Color on,Color to,double need){for(int i=0;i<40&&Contrast(c,on)<need;i++)c=Mix(c,to,.06);return c;}
 // Builds a whole theme from a background and two accents. Any choice stays readable: the background is kept properly dark or properly light, and text and accents move until they stand out.
 public static Theme Make(string id,string name,string bg,string main,string second,string low=null,double glow=1){var z=ToHsv(Rgb(bg));bool light=Lum(Rgb(bg))>.4;Color black=Color.FromRgb(16,12,12),white=Colors.White;Color a=light?Hsv(z[0],Math.Min(z[1],.16),Math.Max(z[2],.93)):Hsv(z[0],Math.Min(z[1],.85),Math.Max(.06,Math.Min(z[2],.3)));
  Color raised=light?Mix(a,black,.1):Mix(a,white,.12),pop=light?Mix(a,white,.6):raised,to=light?black:white,text=Mix(to,a,.06),soft=Clear(Mix(to,a,light?.38:.34),raised,to,4.9),v=Clear(Rgb(main),raised,to,light?4.2:4.6),v2=Clear(Rgb(second),raised,to,3.2),good=Clear(light?Rgb("#3F7F35"):Rgb("#9BD67A"),raised,to,3.6);
  return new Theme{Id=id,Name=name,Light=light,BgA=H(a),BgB=H(low!=null?Rgb(low):Mix(a,black,light?.07:.5)),Side=light?H(Mix(a,black,.16),0x70):H(Mix(a,black,.75),0x66),Panel=light?H(Mix(a,white,.75),0xE8):H(Mix(a,white,.05),0xC0),Raised=H(raised),Pop=H(pop),Line=H(light?Mix(a,black,.2):Mix(a,white,.26)),Ink=H(light?Mix(a,black,.15):Mix(a,black,.62)),Text=H(text),Soft=H(soft),Voice=H(v),Voice2=H(v2),Good=H(good),Glow1=H(v2,light?0x26:(int)(0x30*glow)),Glow2=H(v,light?0x20:(int)(0x26*glow)),OnVoice=H(Contrast(v,black)>=Contrast(v,white)?black:white),Knob=light?"#FFFFFFFF":"#FFFFF8F0"};}
 static Color Rgb(string c){return (Color)ColorConverter.ConvertFromString(c);}
 public static Theme Get(string id){return id=="own"?Own:All.FirstOrDefault(t=>t.Id==id)??All[0];}
 // Fills the colours into the window file. Every colour there is written as $Name$.
 // Alexandria, built into the app: one file for Latin letters and one for Arabic. Windows' own font fills in for Russian, Chinese and Japanese.
 public static readonly Uri Home=new Uri(System.IO.Packaging.PackUriHelper.UriSchemePack+"://application:,,,/"+System.Reflection.Assembly.GetExecutingAssembly().GetName().Name+";component/");
 public const string Names="./fonts/#Nabra Latin, ./fonts/#Nabra Arabic, Segoe UI Variable Text, Segoe UI";
 public static readonly FontFamily Face=new FontFamily(Home,Names);
 public string Fill(string x){x=x.Replace("$Font$",Names);/* a white knob on a near-white switch can't be seen */x=x.Replace("$KnobOn$",Contrast(Rgb(Voice),Rgb(Knob))<1.35?OnVoice:Knob);foreach(var f in GetType().GetFields().Where(f=>f.FieldType==typeof(string)&&!f.IsStatic))x=x.Replace("$"+f.Name+"$",(string)f.GetValue(this));return x;}
}
static class Ui{
 public static Brush B(string c){var b=(Brush)new BrushConverter().ConvertFromString(c);b.Freeze();return b;}
 public static Color C(string c){return (Color)ColorConverter.ConvertFromString(c);}
 // Channel colours are picked for dark themes, so the light one uses a deeper shade.
 public static Color Ch(string c){var x=C(c);/* the calm default theme softens channel colours towards its own tan */if(Now.Id=="stone"){Func<byte,double,byte> w=(v,t)=>(byte)(.74*v+.26*t);x=Color.FromRgb(w(x.R,226),w(x.G,160),w(x.B,92));}if(Now.Id=="carpet"){double g=.3*x.R+.59*x.G+.11*x.B;Func<byte,double,byte> f=(v,k)=>(byte)(.7*(g+(v-g)*.6)+.3*k);x=Color.FromRgb(f(x.R,190),f(x.G,214),f(x.B,224));}if(Now.Id=="fig"){double g=.3*x.R+.59*x.G+.11*x.B;Func<byte,double,byte> f=(v,t)=>(byte)(.62*(g+(v-g)*.62)+.38*t);x=Color.FromRgb(f(x.R,198),f(x.G,164),f(x.B,128));}return Now.Light?Color.FromRgb((byte)(x.R*.68),(byte)(x.G*.62),(byte)(x.B*.68)):x;}
 // The equalizer points keep their own colours, only leaned a little towards the theme.
 public static Color Dot(string s){var x=C(s);Func<byte,byte,byte> f=(a,b)=>(byte)(a*.8+b*.2);x=Color.FromRgb(f(x.R,VoiceC.R),f(x.G,VoiceC.G),f(x.B,VoiceC.B));return Now.Light?Color.FromRgb((byte)(x.R*.74),(byte)(x.G*.62),(byte)(x.B*.74)):x;}
 public static Brush A(Color c,double a){var b=new SolidColorBrush(Color.FromArgb((byte)(255*a),c.R,c.G,c.B));b.Freeze();return b;}
 public static Brush Voice,Voice2,Text,Soft,Line,Raised,Pop,Panel,Ink,Good,Knob,OnVoice,Bad=B("#F0C043"),Red=B("#E8604F"),Alarm=B("#C8372D");public static Color VoiceC,Voice2C,GoodC,SoftC;public static Theme Now;
 static Ui(){Use(Theme.All[0]);}
 public static void Use(Theme t){Now=t;Voice=B(t.Voice);Voice2=B(t.Voice2);Text=B(t.Text);Soft=B(t.Soft);Line=B(t.Line);Raised=B(t.Raised);Pop=B(t.Pop);Panel=B(t.Panel);Ink=B(t.Ink);Good=B(t.Good);Knob=B(t.Knob);OnVoice=B(t.OnVoice);Bad=B(t.Light?"#A86A00":"#F0C043");VoiceC=C(t.Voice);Voice2C=C(t.Voice2);GoodC=C(t.Good);SoftC=C(t.Soft);}
 static readonly Typeface tf=new Typeface(Theme.Face,FontStyles.Normal,FontWeights.Normal,FontStretches.Normal),num=new Typeface("Bahnschrift");
 public static FormattedText T(string s,double size,Brush b,bool n=false){return new FormattedText(s,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,n?num:tf,size,b,1.0);}
 // How loud something looks on screen, 0 to 1.
 public static double Loud(double peak){return Math.Max(0,Math.Min(1,(20*Math.Log10(peak+1e-6)+50)/50));}
}
// A number that glides to its goal instead of jumping: quick up, slow down.
public class Glide{public double V;public double Up=.05,Down=.28;public bool To(double goal,double dt){double d=goal-V;if(Math.Abs(d)<.0008){bool m=V!=goal;V=goal;return m;}V+=d*(1-Math.Exp(-dt/(d>0?Up:Down)));return true;}}
}
