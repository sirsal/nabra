using System;using System.Collections.Generic;using System.Linq;using System.Windows;using System.Windows.Controls;using System.Windows.Media;using System.Windows.Shapes;
namespace Nabra{
// One icon and one colour per preset, in the mixer's own style: a thin single line and nothing else.
// A single character comes from the Windows icon font; the rest are drawn on its 20 x 20 grid with its line weight.
static class Marks{
 const string Coral="#F28C6A",Honey="#F2B45A",Sage="#A8CB7A",Sea="#5CCBB0",Sky="#69AEEB",Peri="#9A93F0",Lilac="#D88BE0",Rose="#F07F9E";
 static readonly Dictionary<string,string[]> all=new Dictionary<string,string[]>{
  {"Streamer",new[]{Lilac,"\uE714"}},{"Natural",new[]{Sage,"\uE8BE"}},{"Airport",new[]{Sky,"\uE709"}},{"E-boy",new[]{Peri,"M10 6.200C8.600 3.200 3 3.400 3 7.700C3 11.300 7 14 10 16.700C13 14 17 11.300 17 7.700C17 3.400 11.400 3.200 10 6.200z M10 6.200L8.600 8.800L11.300 10.500L9.700 13.200"}},{"Robot",new[]{Sea,"\uE99A"}},{"Backwards",new[]{Peri,"\uE7A7"}},
  {"Midnight",new[]{Peri,"M16.800 12.300A7.300 7.300 0 1 1 8.200 2.800A5.900 5.900 0 0 0 16.800 12.300z M14.200 2.500v4 M12.200 4.500h4 M17.800 7.600v1.600 M17 8.400h1.600"}},
  {"First light",new[]{Honey,"M1.800 14.500h16.400 M5.300 14.500a4.700 4.700 0 0 1 9.400 0 M10 4v2.700 M3.900 7.400l1.800 1.700 M16.100 7.400l-1.800 1.700 M4.800 17.500h10.400"}},
  {"Crispy",new[]{Honey,"M11.500 2L4.500 11.300h5L8.500 18L15.500 8.700h-5z"}},
  {"Silk",new[]{Rose,"M1.800 6C4.500 2.800 7.300 2.800 10 6S15.500 9.200 18.200 6 M1.800 10C4.500 6.800 7.300 6.800 10 10S15.500 13.200 18.200 10 M1.800 14C4.500 10.800 7.300 10.800 10 14S15.500 17.200 18.200 14"}},
  {"Creator",new[]{Honey,"M10 2.200a5.600 5.600 0 1 0 0 11.200a5.600 5.600 0 1 0 0-11.200z M10 5.200a2.600 2.600 0 1 0 0 5.200a2.600 2.600 0 1 0 0-5.200z M10 13.400v4.100 M6.300 17.500h7.400"}},
  {"Pearl",new[]{Sea,"M2.300 9C3 5 6 2.300 10 2.300S17 5 17.700 9 M10 6.300a3 3 0 1 0 0 6a3 3 0 1 0 0-6z M2 11.200C3 15.200 6 17.800 10 17.800S17 15.200 18 11.200 M6.400 14.800l-1 1.600 M10 15.300v2.500 M13.600 14.800l1 1.600"}},
  {"Cardamom",new[]{Coral,"M6 2.500h8C14 5.500 12.300 6.500 12.300 8.600C12.300 10.700 14.300 11.300 14.300 13.700C14.300 15.100 13.400 15.700 12.400 15.700H7.600C6.600 15.700 5.700 15.100 5.700 13.700C5.700 11.300 7.700 10.700 7.700 8.600C7.700 6.500 6 5.500 6 2.500z M6.600 5h6.800 M3.500 18h13"}},
  {"Oasis",new[]{Sage,"M10.300 18C9.800 14 10 11 11 7.800 M11 7.800C9 4.800 5.800 4.300 3 6.300 M11 7.800C7.800 7.200 5.300 8.800 4.500 11.800 M11 7.800C11 4.800 13 2.600 16.200 2.800 M11 7.800C13.500 5.800 16.600 6.600 18 9.200 M11 7.800C13.600 8.300 15.300 10.300 15.300 13 M4.500 18h11.500"}},
  {"Demon",new[]{Coral,"M5.300 6.300C3.600 5.300 3 3.600 3.300 1.800C4.300 3.300 5.700 4 7.400 4.300 M14.700 6.300C16.400 5.300 17 3.600 16.700 1.800C15.700 3.300 14.300 4 12.600 4.300 M10 3.900c3.700 0 6 2.600 6 6.200c0 3.200-2.300 5.600-6 8.100c-3.700-2.500-6-4.900-6-8.100c0-3.600 2.300-6.200 6-6.200z M6.600 9l2.300 1.100 M13.400 9l-2.300 1.100 M7.600 13.200c1.500 1 3.300 1 4.800 0"}},
  {"Velvet",new[]{Rose,"M10 1.800c2.800 0 4.500 1.800 4.500 4.300v4c0 2-1.700 3.400-4.500 3.400S5.500 12.100 5.500 10.100v-4c0-2.500 1.700-4.300 4.500-4.300z M5.500 7.700h9 M7.750 4.500v3.200 M10 4v3.700 M12.250 4.500v3.200 M10 7.700v3.500 M10 13.500v2.200 M6 18.200c.300-1.600 1.800-2.500 4-2.500s3.700.900 4 2.500z"}},
  {"Podcast",new[]{Honey,"M3.200 11.500V9a6.800 6.800 0 0 1 13.600 0v2.500 M3.200 11h.600a1.100 1.100 0 0 1 1.100 1.100v2.800a1.100 1.100 0 0 1-1.100 1.100h-.500a1.500 1.500 0 0 1-1.500-1.500v-2.100a1.400 1.400 0 0 1 1.400-1.400z M16.800 11h-.600a1.100 1.100 0 0 0-1.100 1.100v2.800a1.100 1.100 0 0 0 1.100 1.100h.500a1.500 1.500 0 0 0 1.500-1.500v-2.100a1.400 1.400 0 0 0-1.400-1.400z M8.300 7.700a1.700 1.700 0 0 1 3.400 0v3.600a1.700 1.700 0 0 1-3.400 0z M6.900 11.600a3.100 3.100 0 0 0 6.200 0 M10 14.700v3.300 M8.200 18.200h3.600"}},
  {"Broadcast",new[]{Honey,"M7.700 4.300a2.300 2.300 0 0 1 4.600 0v5.400a2.300 2.300 0 0 1-4.600 0z M7.700 7h4.600 M10 12v6 M6.800 18.200h6.400 M5.300 4.200a5 5 0 0 0 0 5.600 M14.700 4.200a5 5 0 0 1 0 5.600 M2.800 2.300a8.600 8.600 0 0 0 0 9.400 M17.200 2.300a8.600 8.600 0 0 1 0 9.400"}},
  {"Cozy",new[]{Coral,"M2.500 8.500h11.500v4.700a4.500 4.500 0 0 1-4.500 4.500H7a4.500 4.500 0 0 1-4.500-4.500z M14 9.700h1a2.600 2.600 0 0 1 0 5.200h-1.300 M5.200 6c-1-1.400 1-2.200 0-3.700 M8.250 6c-1-1.400 1-2.200 0-3.700 M11.300 6c-1-1.400 1-2.200 0-3.700"}},
  {"Clear",new[]{Sky,"M5.800 3h8.400L18.300 8L10 17.500L1.700 8z M1.700 8h16.600 M10 3L6.700 8L10 17.500L13.300 8z"}},
  {"Storytelling",new[]{Lilac,"M10 5.500C8.500 4 5.500 3.500 2 4v11.500c3.500-.500 6.500 0 8 1.500c1.500-1.500 4.500-2 8-1.500V4c-3.500-.500-6.500 0-8 1.500z M10 5.500V17"}},
  {"Singer",new[]{Rose,"M13 2a4.700 4.700 0 1 0 0 9.400a4.700 4.700 0 1 0 0-9.400z M9.700 3.400l6.600 6.600 M8.600 8.300L2.500 15.700a1.250 1.250 0 0 0 1.800 1.800L11.700 11.400"}},
  {"Bad internet",new[]{Honey,"M1.800 8C6.500 3.800 13.500 3.800 18.200 8 M4.600 11C7.800 8.200 12.200 8.200 15.400 11 M7.500 13.900c1.500-1.200 3.500-1.200 5 0 M10 16.300a.250 .250 0 1 0 0 .500a.250 .250 0 1 0 0-.500z M3 2.500l14 15"}}};
 public static bool Has(string n){return n!=null&&all.ContainsKey(n);}
 public static FrameworkElement Draw(string n,double size,bool lit){var a=all[n];var b=lit?Ui.OnVoice:Ui.A(Ui.Ch(a[0]),.92);
  if(a[1].Length==1)return new TextBlock{Text=a[1],FontFamily=new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"),FontSize=size,Foreground=b,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
  var c=new Canvas{Width=20,Height=20};c.Children.Add(new Path{Data=Geometry.Parse(a[1]),Stroke=b,StrokeThickness=1.12,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,StrokeLineJoin=PenLineJoin.Round});
  return new Viewbox{Width=size*1.17,Height=size*1.17,Child=c,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};}
}}
