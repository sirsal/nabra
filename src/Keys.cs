using System;using System.Collections.Generic;using System.Linq;using System.Runtime.InteropServices;using System.Threading;using System.Windows.Input;
namespace Nabra{
public class Bind{public string Preset="";public List<int> Keys=new List<int>();public bool Toggle;}
// Watches the keys that switch your voice. It only asks Windows whether those keys are down right now: it never sees what you type, and the key still reaches your game.
public class HotKeys{
 [DllImport("user32.dll")]static extern short GetAsyncKeyState(int vk);
 public Func<int,bool> Down=vk=>(GetAsyncKeyState(vk)&0x8000)!=0;public volatile Bind Active;public Action<Bind> Changed;volatile Bind[] binds=new Bind[0];volatile bool stop,paused;Thread t;Bind latched;readonly HashSet<Bind> was=new HashSet<Bind>();int left;
 // The voice stays on this long after letting go, so the last word isn't cut in half.
 public const int Tail=220,Step=12;public bool Paused{set{paused=value;}}
 public void Set(IEnumerable<Bind> b){binds=b.Where(x=>x.Keys.Count>0&&x.Preset!="").OrderByDescending(x=>x.Keys.Count).ToArray();}
 public void Start(){if(t!=null)return;t=new Thread(()=>{while(!stop){if(binds.Length==0&&Active==null){Thread.Sleep(150);continue;}try{Look(Step);}catch{}Thread.Sleep(Step);}});t.IsBackground=true;t.Start();}public void Stop(){stop=true;}
 public void Look(int ms){var all=binds;if(latched!=null&&!all.Contains(latched))latched=null;Bind held=null;foreach(var b in all){bool d=!paused&&b.Keys.All(Down);bool before=was.Contains(b);if(d)was.Add(b);else was.Remove(b);if(b.Toggle){if(d&&!before)latched=latched==b?null:b;}else if(d&&held==null)held=b;}
  var want=held??latched;if(want!=null)left=Tail;else if(Active!=null&&!Active.Toggle&&all.Contains(Active)&&left>0){left-=ms;return;}if(want!=Active){Active=want;var c=Changed;if(c!=null)c(want);}}
 // Every key that can be chosen: not the two main mouse buttons, not Escape, and left/right versions instead of the plain Ctrl, Shift and Alt.
 public static readonly int[] Usable=Enumerable.Range(4,251).Where(v=>v!=7&&v!=0x10&&v!=0x11&&v!=0x12&&v!=0x1B&&v!=0xFF&&!(v>=0x0A&&v<=0x0B)&&!(v>=0x15&&v<=0x1A)&&!(v>=0x1C&&v<=0x1F)&&v<0xE0).ToArray();
 public static string Name(int v){if(v==4)return "Mouse 3";if(v==5)return "Mouse 4";if(v==6)return "Mouse 5";string s=KeyInterop.KeyFromVirtualKey(v).ToString();if(v>=0x30&&v<=0x39)return ((char)v).ToString();if(s.StartsWith("NumPad"))return "Num "+s.Substring(6);switch(v){case 0x0D:return "Enter";case 0x08:return "Backspace";case 0x14:return "Caps Lock";case 0x21:return "Page Up";case 0x22:return "Page Down";case 0xC0:return "`";case 0xBD:return "-";case 0xBB:return "=";case 0xDB:return "[";case 0xDD:return "]";case 0xDC:return "\\";case 0xBA:return ";";case 0xDE:return "'";case 0xBC:return ",";case 0xBE:return ".";case 0xBF:return "/";case 0x5B:return "Left Win";case 0x5C:return "Right Win";}
  return s=="None"?"Key "+v:s.StartsWith("Left")&&s.Length>4||s.StartsWith("Right")&&s.Length>5?s.Replace("Left","Left ").Replace("Right","Right "):s;}
 public static string Text(Bind b){return string.Join(" + ",b.Keys.Select(Name));}
}
}
