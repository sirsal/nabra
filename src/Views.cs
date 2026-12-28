using System;using System.Collections.Generic;using System.Linq;using System.Windows;using System.Windows.Controls;using System.Windows.Input;using System.Windows.Media;
namespace Nabra{
// Volume slider with the live sound moving inside it. Keyboard and screen readers see a normal slider.
public class Lane:Slider{
 public Color Tint=Ui.VoiceC;public bool Meter=true,Bare;public double Rest=-1;readonly Glide lv=new Glide(),grow=new Glide{Up=.05,Down=.09};bool down;Brush dim,full;
 public Lane(){Template=null;Height=26;Maximum=1;SmallChange=.02;LargeChange=.1;Cursor=Cursors.Hand;Focusable=true;IsEnabledChanged+=(a,b)=>InvalidateVisual();}
 public void Paint(Color c){Tint=c;dim=null;InvalidateVisual();}
 public void Step(double level,double dt){bool a=Meter&&lv.To(level,dt),b=grow.To(down?1:IsMouseOver||IsKeyboardFocused?.55:0,dt);if(a||b)InvalidateVisual();}
 void At(MouseEventArgs e){double w=ActualWidth-22;if(w>0)Value=Minimum+(Maximum-Minimum)*Math.Max(0,Math.Min(1,(e.GetPosition(this).X-11)/w));}
 protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e){Focus();down=true;CaptureMouse();At(e);e.Handled=true;}
 protected override void OnMouseMove(MouseEventArgs e){if(down)At(e);}
 protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e){if(!down)return;down=false;ReleaseMouseCapture();e.Handled=true;}
 protected override void OnLostMouseCapture(MouseEventArgs e){down=false;}
 protected override void OnValueChanged(double a,double b){base.OnValueChanged(a,b);InvalidateVisual();}
 protected override HitTestResult HitTestCore(PointHitTestParameters p){return new PointHitTestResult(this,p.HitPoint);}
 protected override void OnRender(DrawingContext d){double w=ActualWidth,m=ActualHeight/2;if(w<30)return;if(dim==null){dim=Ui.A(Tint,.34);full=Ui.A(Tint,1);}double k=(Value-Minimum)/(Maximum-Minimum),x=11+k*(w-22);if(!IsEnabled)d.PushOpacity(.35);
  d.DrawRoundedRectangle(Ui.Ink,null,new Rect(2,m-3,w-4,6),2,2);double z=Rest<0?2:11+(Rest-Minimum)/(Maximum-Minimum)*(w-22);if(!Bare)d.DrawRoundedRectangle(Meter?dim:full,null,new Rect(Math.Min(z,x),m-3,Math.Abs(x-z),6),2,2);
  if(Meter&&lv.V>.01)d.DrawRoundedRectangle(full,null,new Rect(2,m-3,Math.Max(6,(x-2)*lv.V),6),2,2);if(Bare)return;if(grow.V>.02){double q=3*grow.V;d.DrawRoundedRectangle(dim,null,new Rect(x-11-q,m-8-q,22+2*q,16+2*q),4+q,4+q);}d.DrawRoundedRectangle(Ui.Knob,Ui.Now.Light?new Pen(full,1.5):null,new Rect(x-11,m-8,22,16),3,3);d.DrawRectangle(full,null,new Rect(x-1,m-4,2,8));if(!IsEnabled)d.Pop();}
}
// One glowing sound thread from A to B. It trembles with the sound that runs through it.
public class Wire{public string Key,From,To;public Point A,B;public Color C;public Func<double> Level;public Action Cut;public string Tip;public bool Gone,Hot,Loose;public readonly Glide L=new Glide(),Show=new Glide{Up=.16,Down=.08};public double Seed;Pen[] p;public void Repaint(){p=null;}
 public Pen[] Pens(){if(p==null){p=new[]{Mk(11,.10),Mk(5,.24),Mk(1.9,1),Mk(1.2,.5)};}return p;}Pen Mk(double w,double a){var q=new Pen(Ui.A(C,Ui.Now.Light?Math.Min(1,a*1.3):a),w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Bevel};q.Freeze();return q;}
 public Point At(double u,double t,int strand){double e=u*u*(3-2*u),x=A.X+(B.X-A.X)*u,y=A.Y+(B.Y-A.Y)*e,env=Math.Sin(Math.PI*u),len=Math.Max(.35,Math.Min(1.5,Math.Abs(B.X-A.X)/150)),amp=(1+L.V*12*Math.Min(1,len))*env;return new Point(x,y+amp*Math.Sin(u*8*len-t*(3.1+strand*.8)+Seed+strand*2.1)*(.62+.38*Math.Sin(u*13*len-t*3.7+Seed*2+strand)));}
 public double Far(Point m){double b=1e9;if(m.X<Math.Min(A.X,B.X)-4||m.X>Math.Max(A.X,B.X)+4)return b;for(int i=0;i<=20;i++){double u=i/20.0,e=u*u*(3-2*u),dx=A.X+(B.X-A.X)*u-m.X,dy=A.Y+(B.Y-A.Y)*e-m.Y;b=Math.Min(b,dx*dx*.25+dy*dy);}return Math.Sqrt(b);}}
public class Wires:FrameworkElement{
 public readonly List<Wire> All=new List<Wire>();public bool Still;double t;public Action<Wire> Hover;Wire hot;
 public void Step(double dt){t+=dt;foreach(var w in All){w.L.To(w.Level==null?0:w.Level(),dt);w.Show.To(w.Gone?0:1,dt);}All.RemoveAll(w=>w.Gone&&w.Show.V<.02);Paint();}
 protected override HitTestResult HitTestCore(PointHitTestParameters p){return new PointHitTestResult(this,p.HitPoint);}
 protected override void OnMouseMove(MouseEventArgs e){var m=e.GetPosition(this);var n=All.Where(w=>w.Cut!=null&&!w.Gone).OrderBy(w=>w.Far(m)).FirstOrDefault();if(n!=null&&n.Far(m)>9)n=null;Set(n);}
 protected override void OnMouseLeave(MouseEventArgs e){Set(null);}void Set(Wire n){if(n==hot)return;hot=n;Cursor=n==null?null:Cursors.Hand;foreach(var w in All)w.Hot=w==n;if(Hover!=null)Hover(n);}
 protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e){var h=hot;if(h!=null&&!h.Gone){Set(null);h.Cut();}}
 // One layer per gap between the columns, so only those strips are redrawn and not the whole page.
 readonly DrawingVisual[] layers={new DrawingVisual(),new DrawingVisual(),new DrawingVisual(),new DrawingVisual()};readonly bool[] full=new bool[4];
 public Wires(){foreach(var l in layers){AddVisualChild(l);AddLogicalChild(l);}}protected override int VisualChildrenCount{get{return 4;}}protected override Visual GetVisualChild(int i){return layers[i];}
 static int Gap(Wire w){if(w.Loose||w.From==null)return 3;char c=w.From[0];return c=='c'?1:c=='m'?2:0;}
 void Paint(){for(int i=0;i<4;i++){bool any=All.Any(w=>Gap(w)==i);if(!any&&!full[i])continue;full[i]=any;using(var d=layers[i].RenderOpen())Draw(d,All.Where(w=>Gap(w)==i));}}
 void Draw(DrawingContext d,IEnumerable<Wire> list){foreach(var w in list.OrderBy(w=>w.L.V)){var p=w.Pens();int strands=!Still&&w.L.V>.06?3:1;double clock=Still?0:t;if(hot!=null&&w!=hot)d.PushOpacity(.35);
   for(int s=strands-1;s>=0;s--){var g=new StreamGeometry();using(var c=g.Open()){int n=Math.Max(2,(int)(30*w.Show.V));c.BeginFigure(w.At(0,clock,s),false,false);for(int i=1;i<=n;i++)c.LineTo(w.At(i*w.Show.V/n,clock,s),true,false);}g.Freeze();if(s==0){d.DrawGeometry(null,p[0],g);d.DrawGeometry(null,p[1],g);d.DrawGeometry(null,p[2],g);}else d.DrawGeometry(null,p[3],g);}
   if(!Still&&w.L.V>.05)for(int i=0;i<2;i++){double u=(t*.32+i*.5+w.Seed*.13)%1;if(u<w.Show.V){var q=w.At(u,clock,0);d.DrawEllipse(p[1].Brush,null,q,5,5);d.DrawEllipse(Ui.Knob,null,q,1.9,1.9);}}
   if(w.Show.V>.96||w.Loose){d.DrawEllipse(p[2].Brush,null,w.A,3.6,3.6);d.DrawEllipse(p[2].Brush,null,w.B,3.6,3.6);}if(hot!=null&&w!=hot)d.Pop();}}
}
// The threads at the top of the mixer: one per channel, always gently moving, louder when the channel is.
public class Ribbon:FrameworkElement{
 public class Thread{public Color C;public Func<double> Level;public readonly Glide L=new Glide{Down=.4};public Pen[] P;}
 public readonly List<Thread> All=new List<Thread>();public bool Still;double t;
 public void Add(Color c,Func<double> l){Func<double,double,Pen> m=(w,a)=>{var g=new LinearGradientBrush{StartPoint=new Point(0,0),EndPoint=new Point(1,0)};g.GradientStops.Add(new GradientStop(Color.FromArgb(0,c.R,c.G,c.B),0));foreach(double o in new[]{.14,.86})g.GradientStops.Add(new GradientStop(Color.FromArgb((byte)(255*a),c.R,c.G,c.B),o));g.GradientStops.Add(new GradientStop(Color.FromArgb(0,c.R,c.G,c.B),1));var p=new Pen(g,w){LineJoin=PenLineJoin.Bevel};p.Freeze();return p;};All.Add(new Thread{C=c,Level=l,P=new[]{m(8,.20),m(2,.95)}});}
 public void Step(double dt){if(!Still)t+=dt;bool ch=!Still;foreach(var x in All)ch|=x.L.To(x.Level(),dt);if(ch)InvalidateVisual();}
 protected override void OnRender(DrawingContext d){double w=ActualWidth,h=ActualHeight;if(w<60)return;d.PushClip(new RectangleGeometry(new Rect(0,0,w,h)));for(int k=0;k<All.Count;k++){var x=All[k];double mid=h/2+(k-(All.Count-1)/2.0)*Math.Min(7,h/(All.Count+3.0)),amp=2.2+x.L.V*(h/2-10),sd=k*1.7;var g=new StreamGeometry();
   using(var c=g.Open())for(int i=0;i<=56;i++){double u=i/56.0,env=Math.Pow(Math.Sin(Math.PI*u),1.4),y=mid+amp*env*Math.Sin(u*(11+k*1.7)-t*(1.5+k*.23)+sd)*(.6+.4*Math.Sin(u*27-t*2.7+sd*2));var p=new Point(u*w,y);if(i==0)c.BeginFigure(p,false,false);else c.LineTo(p,true,false);}g.Freeze();foreach(var q in x.P)d.DrawGeometry(null,q,g);}d.Pop();}
}
// Your voice as one line that rolls by. With the mic off it rests in the shape of a spoken word.
public class Scope:FrameworkElement{
 const int N=120;readonly double[] b=new double[N];int at;double hold,t;public bool On;readonly Glide g=new Glide{Up=.02,Down=.10},live=new Glide{Up=.25,Down=.25};
 public void Step(double o,double dt){bool ch=live.To(On?1:0,dt);if(!On&&!ch)return;t+=dt;g.To(o,dt);hold+=dt;while(hold>=1/40.0){hold-=1/40.0;at=(at+1)%N;b[at]=g.V;}InvalidateVisual();}
 protected override void OnRender(DrawingContext d){double w=ActualWidth,h=ActualHeight;if(w<40)return;var s=new StreamGeometry();using(var c=s.Open())for(int i=0;i<=(int)(w/2);i++){double u=i*2/w,k=(1-u)*(N-3)+hold*40;int n=(int)k;double l=b[(at-n+2*N)%N];l+=(b[(at-n-1+2*N)%N]-l)*(k-n);double z=(u-.53)/.13,word=.10+.12*Math.Exp(-Math.Pow((u-.22)/.12,2))+.75*Math.Exp(-z*z)+.16*Math.Exp(-Math.Pow((u-.8)/.09,2)),edge=Math.Min(1,Math.Min(u,1-u)*9),a=(word*(1-live.V)+Math.Max(.03,l)*live.V)*edge;var p=new Point(i*2,h/2-a*(h/2-3)*Math.Sin(u*92-t*7*live.V));if(i==0)c.BeginFigure(p,false,false);else c.LineTo(p,true,true);}s.Freeze();d.DrawGeometry(null,new Pen(Ui.Good,2.2){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round},s);}
}
// Ten coloured points on one curve. The first one cuts the low rumble, the other nine lift or lower their part of the voice.
public class EqView:FrameworkElement{
 public Preset P;public float[] Spectrum;public Action Changed;public Action<string> Info;public bool On;readonly double[] sp=new double[256];int drag=-1,hot=-1;readonly Biquad[] q=Enumerable.Range(0,Preset.Bands).Select(i=>new Biquad()).ToArray();readonly Biquad hp=new Biquad();
 static readonly string[] tints={"#9A6BFF","#5B78FF","#FF5FB4","#FF5A55","#FF8A4C","#FFB03A","#B6E82E","#1FD3A0","#2FE0E0","#3FA9FF"};const double Lo=16,Hi=22000,Left=50,Top=6,Under=26,Most=14;
 // Three layers, so the moving sound does not redraw the grid, the labels and the curve every time.
 readonly DrawingVisual moving=new DrawingVisual(),curve=new DrawingVisual();double wait;protected override int VisualChildrenCount{get{return 2;}}protected override Visual GetVisualChild(int i){return i==0?moving:curve;}
 public EqView(){AddVisualChild(moving);AddVisualChild(curve);Cursor=Cursors.Hand;ClipToBounds=true;FlowDirection=FlowDirection.LeftToRight;}
 public void Step(double dt){if(Spectrum==null||!On){if(shown){shown=false;moving.RenderOpen().Close();}return;}/* 25 times a second is plenty for this. */wait+=dt;if(wait<.036)return;dt=wait;wait=0;double k=1-Math.Exp(-dt/.09);for(int i=0;i<256;i++)sp[i]+=(Spectrum[i]-sp[i])*k;Sound();}bool shown;
 double Wide{get{return Math.Max(1,ActualWidth-Left);}}double High{get{return Math.Max(1,ActualHeight-Top-Under);}}
 double X(double f){return Left+Math.Log(f/Lo)/Math.Log(Hi/Lo)*Wide;}double F(double x){return Lo*Math.Pow(Hi/Lo,(x-Left)/Wide);}double Y(double db){return Top+High*(.5-db/Most/2);}double Db(double y){return (.5-(y-Top)/High)*2*Most;}
 // Point 0 is the low cut: it sits where the cut has taken 12 dB away, half its own frequency.
 bool Cut{get{return P.LowCut>=25;}}Point Spot(int i){return i==0?Cut?new Point(X(Math.Max(Lo*1.12,P.LowCut/2)),Y(-12)):new Point(X(Lo*1.12),Y(0)):new Point(X(P.Freq[i-1]),Y(P.Eq[i-1]));}
 int Near(Point m){int b=-1;double bd=700;for(int i=0;i<tints.Length;i++){var p=Spot(i);double dx=p.X-m.X,dy=p.Y-m.Y,k=dx*dx+dy*dy;if(k<bd){bd=k;b=i;}}return b;}
 static string Part(double f){return f<150?"Low":f<500?"Body":f<2000?"Mid":f<6000?"Presence":"Air";}static string Hz(double f){return f>=1000?(f/1000).ToString("0.0")+" kHz":f.ToString("0")+" Hz";}
 void Tell(){if(Info==null)return;int i=drag>=0?drag:hot;Info(i<0?"":i==0?Lang.T("Cut low rumble")+"  \u200E"+(Cut?Hz(P.LowCut):Lang.T("Off")):Lang.T(Part(P.Freq[i-1]))+"  \u200E"+Hz(P.Freq[i-1])+"  "+P.Eq[i-1].ToString("+0.0;-0.0;0")+" dB");}
 public void Pull(int i,Point m){if(i==0){double f=F(m.X)*2;P.LowCut=f<36?20:(float)Math.Min(400,f);}else{int k=i-1;double lo=k==0?45:P.Freq[k-1]*1.06,hi=k==Preset.Bands-1?16000:P.Freq[k+1]/1.06;P.Freq[k]=(float)Math.Max(lo,Math.Min(hi,F(m.X)));P.Eq[k]=(float)Math.Max(-12,Math.Min(12,Math.Round(Db(m.Y)*2)/2));}Changed();}
 protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e){drag=Near(e.GetPosition(this));if(drag<0)return;if(e.ClickCount==2){if(drag==0)P.LowCut=20;else P.Eq[drag-1]=0;drag=-1;Changed();}else CaptureMouse();Tell();InvalidateVisual();}
 protected override void OnMouseMove(MouseEventArgs e){var m=e.GetPosition(this);if(drag>=0)Pull(drag,m);else{int was=hot;hot=Near(m);if(hot==was)return;}Tell();InvalidateVisual();}
 protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e){drag=-1;ReleaseMouseCapture();}protected override void OnLostMouseCapture(MouseEventArgs e){drag=-1;}protected override void OnMouseLeave(MouseEventArgs e){hot=-1;Tell();InvalidateVisual();}
 protected override void OnRender(DrawingContext d){double w=ActualWidth;if(w<120||P==null)return;var r=new Rect(Left,Top,Wide,High);d.DrawRoundedRectangle(Ui.Ink,null,r,4,4);var thin=new Pen(Ui.Line,1);
  d.PushOpacity(.2);foreach(double dec in new[]{10.0,100,1000,10000})for(int k=1;k<10;k++){double f=dec*k;if(f>Lo*1.05&&f<Hi)d.DrawLine(thin,new Point(X(f),Top),new Point(X(f),Top+High));}foreach(int db in new[]{-12,-6,6,12})d.DrawLine(thin,new Point(Left,Y(db)),new Point(w,Y(db)));d.Pop();d.PushOpacity(.5);d.DrawLine(thin,new Point(Left,Y(0)),new Point(w,Y(0)));d.Pop();
  foreach(int db in new[]{-12,-6,0,6,12}){var t=Ui.T(db.ToString("+0;-0;0")+" dB",11,Ui.Soft);d.DrawText(t,new Point(Left-8-t.Width,Y(db)-t.Height/2));}foreach(double f in new double[]{20,50,100,200,500,1000,2000,5000,10000,20000}){var t=Ui.T(f>=1000?f/1000+"kHz":f+"Hz",11,Ui.Soft);d.DrawText(t,new Point(Math.Min(w-t.Width,X(f)-t.Width/2),Top+High+7));}
  Curve();}
 void Sound(){double w=ActualWidth;shown=true;using(var d=moving.RenderOpen()){if(w<120)return;var s=new StreamGeometry();using(var c=s.Open()){c.BeginFigure(new Point(Left,Top+High),true,true);for(double x=Left;x<=w;x+=5){double k=F(x)/93.75;int i=(int)Math.Min(254,k);double a=sp[i]+(sp[i+1]-sp[i])*Math.Min(1,k-i),db=20*Math.Log10(a+1e-7);c.LineTo(new Point(x,Top+High-Math.Max(0,Math.Min(1,(db+85)/75))*High*.9),false,true);}c.LineTo(new Point(w,Top+High),false,false);}s.Freeze();d.DrawGeometry(Ui.A(Ui.Voice2C,.2),null,s);}}
 void Curve(){double w=ActualWidth;using(var d=curve.RenderOpen()){d.PushClip(new RectangleGeometry(new Rect(Left,Top,Wide,High),4,4));Biquad.SetEq(q,P);hp.HighPass(Math.Max(20,P.LowCut),.707);var g=new StreamGeometry();using(var c=g.Open())for(double x=Left;x<=w;x+=3){double f=F(x),db=Cut?hp.Db(f):0;foreach(var b in q)db+=b.Db(f);var p=new Point(x,Math.Max(Top-5,Math.Min(Top+High+5,Y(db))));if(x==Left)c.BeginFigure(p,false,false);else c.LineTo(p,true,true);}d.DrawGeometry(null,new Pen(Ui.Text,1.6){LineJoin=PenLineJoin.Round},g);d.Pop();
  for(int i=0;i<tints.Length;i++){var p=Spot(i);bool h=i==drag||drag<0&&i==hot;var c=Ui.Dot(tints[i]);if(h)d.DrawEllipse(Ui.A(c,.3),null,p,12,12);d.DrawEllipse(Ui.A(c,1),null,p,h?7:5.5,h?7:5.5);}}}
}
// The Nabra mark and the small theme pictures share the same three threads.
public class Mark:FrameworkElement{
 // The logo: the Arabic letter ن (the first letter of نبرة) whose dot has become a microphone.
 static readonly Geometry Nun=Frozen("M21,41 C17,66 31,82 50,82 S83,66 79,41"),Cap=Frozen("M50,17 A11.5,11.5 0 0 1 61.5,28.5 V50.5 A11.5,11.5 0 0 1 38.5,50.5 V28.5 A11.5,11.5 0 0 1 50,17 Z");static Geometry Frozen(string s){var g=Geometry.Parse(s);g.Freeze();return g;}
 void Icon(DrawingContext d){double k=ActualWidth/100;var g=new LinearGradientBrush(new GradientStopCollection{new GradientStop(Color.FromRgb(0x3F,0x8C,0x99),0),new GradientStop(Color.FromRgb(0x17,0x56,0x6A),.5),new GradientStop(Color.FromRgb(0x0A,0x2B,0x38),1)},new Point(0,0),new Point(1,1));var ink=new SolidColorBrush(Color.FromRgb(0xFF,0xF4,0xE8));d.PushTransform(new ScaleTransform(k,ActualHeight/100));d.DrawRoundedRectangle(g,null,new Rect(0,0,100,100),24,24);d.DrawGeometry(null,new Pen(ink,10.5){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round},Nun);d.DrawGeometry(ink,null,Cap);d.Pop();}
 public Theme T;public bool Tile;protected override void OnRender(DrawingContext d){if(Tile){Icon(d);return;}var t=T??Ui.Now;double w=ActualWidth,h=ActualHeight;double r=Tile?w*.24:10;var bg=new LinearGradientBrush(Ui.C(t.BgA),Ui.C(t.BgB),60);d.PushClip(new RectangleGeometry(new Rect(0,0,w,h),r,r));if(t.Glass)d.DrawRectangle(new LinearGradientBrush(Color.FromRgb(0x8F,0x7B,0xC4),Color.FromRgb(0xD8,0x93,0x86),35),null,new Rect(0,0,w,h));d.DrawRectangle(bg,null,new Rect(0,0,w,h));d.DrawEllipse(new RadialGradientBrush(Ui.C(t.Glow1),Colors.Transparent),null,new Point(w*.15,h),w*.7,h*1.1);
  if(!Tile){d.DrawRoundedRectangle(Ui.B(t.Panel),null,new Rect(w*.26,h*.14,w*.66,h*.72),5,5);d.DrawRoundedRectangle(Ui.B(t.Soft),null,new Rect(w*.06,h*.18,w*.12,3),1.5,1.5);d.DrawRoundedRectangle(Ui.B(t.Voice),null,new Rect(w*.06,h*.32,w*.12,3),1.5,1.5);}
  var cs=new[]{t.Voice2,t.Good,t.Voice};for(int k=0;k<3;k++){double x0=Tile?w*.14:w*.31,x1=Tile?w*.86:w*.87,m=h*(.5+(k-1)*(Tile?.13:.15)),am=h*(Tile?.13:.09);var g=new StreamGeometry();using(var c=g.Open())for(int i=0;i<=40;i++){double u=i/40.0;var p=new Point(x0+(x1-x0)*u,m+am*Math.Sin(Math.PI*u)*Math.Sin(u*9+k*1.5));if(i==0)c.BeginFigure(p,false,false);else c.LineTo(p,true,true);}var pen=new Pen(Ui.B(cs[k]),Tile?w*.062:2.4){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};d.DrawGeometry(null,pen,g);}d.Pop();}
}
}
