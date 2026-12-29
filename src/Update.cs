using System;using System.IO;using System.IO.Compression;using System.Linq;using System.Net;using System.Security.Cryptography;using System.Text;using System.Text.RegularExpressions;
namespace Nabra{
// Looks on Nabra's own website for a newer version. This is the only time Nabra goes online: it asks for one small file and sends nothing about you.
static class Update{
 const string Site="https://nabra-audio.pages.dev/";const int Most=80<<20;
 public class News{public Version V;public string Sha;public long Size;}
 public static Version Mine{get{var v=System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;return new Version(v.Major,v.Minor,v.Build);}}
 // Nothing is trusted: a strange answer counts as no answer.
 public static News Read(string json){if(json==null||json.Length>4000)return null;var v=Regex.Match(json,"\"version\": ?\"(\\d{1,3}\\.\\d{1,3}\\.\\d{1,3})\"");var h=Regex.Match(json,"\"sha256\": ?\"([0-9a-f]{64})\"");var n=Regex.Match(json,"\"size\": ?(\\d{1,9})\\b");if(!v.Success||!h.Success||!n.Success)return null;long z=long.Parse(n.Groups[1].Value);return z<1||z>Most?null:new News{V=new Version(v.Groups[1].Value),Sha=h.Groups[1].Value,Size=z};}
 public static bool Newer(News n){return n!=null&&n.V>Mine;}
 static HttpWebRequest Ask(string path){ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;var r=(HttpWebRequest)WebRequest.Create(Site+path);r.UserAgent="Nabra";r.AllowAutoRedirect=false;r.Timeout=r.ReadWriteTimeout=20000;return r;}
 static byte[] Get(string path,long most,Action<long> at){using(var a=(HttpWebResponse)Ask(path).GetResponse()){if(a.StatusCode!=HttpStatusCode.OK)throw new IOException("status");using(var s=a.GetResponseStream())using(var m=new MemoryStream()){var b=new byte[65536];int n;while((n=s.Read(b,0,b.Length))>0){m.Write(b,0,n);if(m.Length>most)throw new IOException("size");if(at!=null)at(m.Length);}return m.ToArray();}}}
 public static News Look(){return Read(Encoding.UTF8.GetString(Get("dl/info.json",4000,null)));}
 public static bool Same(byte[] b,News n){using(var h=SHA256.Create())return b.LongLength==n.Size&&string.Concat(h.ComputeHash(b).Select(x=>x.ToString("x2")))==n.Sha;}
 // Downloads the installer, checks its fingerprint and unpacks it into a fresh folder. Returns the file to run.
 public static string Fetch(News n,Action<int> percent){var b=Get("download/NabraSetup.zip",n.Size,x=>percent((int)(x*100/n.Size)));if(!Same(b,n))throw new IOException("fingerprint");
  string d=Path.Combine(Path.GetTempPath(),"Nabra-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(d);string f=Path.Combine(d,"NabraSetup.exe");using(var z=new ZipArchive(new MemoryStream(b)))using(var s=z.GetEntry("NabraSetup.exe").Open())using(var o=File.Create(f))s.CopyTo(o);return f;}
}}
