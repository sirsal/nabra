using System;using System.Collections.Generic;using System.IO;using System.Linq;using System.Reflection;
namespace Nabra{
// Texts live in lang.txt: English, then one column per language in the order of Codes. Only the chosen column is kept in memory.
static class Lang{
 public static readonly string[] Codes={"en","ar","de","ru","zh","ja"},Names={"English","العربية","Deutsch","Русский","简体中文","日本語"},Tags={"en-US","ar-SA","de-DE","ru-RU","zh-CN","ja-JP"};
 public static string Code="en";public static readonly HashSet<string> Missing=new HashSet<string>();static Dictionary<string,string> d;
 public static bool Ar{get{return Code=="ar";}}public static int Index{get{return Array.IndexOf(Codes,Code);}}
 public static void Set(string code){Code=Codes.Contains(code)?code:"en";d=null;int n=Index;if(n==0)return;var m=new Dictionary<string,string>();using(var r=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("lang.txt"))){string l;while((l=r.ReadLine())!=null){var c=l.Split('\t');if(c.Length>n)m[c[0]]=c[n];}}d=m;}
 public static string T(string s,params object[] a){string r=s;if(d!=null&&!string.IsNullOrWhiteSpace(s)&&s[0]!='\uEC32'&&!d.TryGetValue(s,out r)){r=s;Missing.Add(Code+": "+s);}return a.Length==0?r:string.Format(r,a);}
}}
