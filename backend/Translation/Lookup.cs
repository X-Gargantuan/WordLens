using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Linq;
using System.Speech.Synthesis;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Drawing;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;
using System.Windows.Automation;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Automation.Text;

partial class WordLens {
 async void Lookup(string s,Point p,Scene scene,string forced=null){
  s=Clean(s);
  // Keep offsets aligned when cleaning quotes, punctuation or extra spaces.
  if(scene!=null&&scene.Word!=s){
   string text=scene.Text;
   int start=scene.Start,end=start+scene.Word.Length;
   scene=new Scene{Word=s,Start=start,Text=text.Substring(0,start)+s+text.Substring(end)};
  }
  string type=forced??Route(s);
  if(type!="word"&&type!="multi")scene=null;
  string request=Request(s,scene);
  string cacheId=(opt.Immerse?"en:":"bi:")+(opt.TranslateSentences?"":"simple:")+type+":"+request;
  viewer=++ticket;
  if(flight!=null&&flightKey==cacheId){
   original=s;active=scene;Popup(p,s,"正在翻译…");return;
  }
  StopFlight();
  if(s.Length==0||s.Length>limit){Popup(p,"选区长度无效","请选中 1 至 "+limit+" 个字符。未发送。");return;}
  if(key==""&&!testing){Settings();return;}
  original=s;active=scene;
  Popup(p,s,"正在翻译…");
  int version=generation;
  var token=new System.Threading.CancellationTokenSource();
  flight=token;flightKey=cacheId;
  try{
   string value;
   if(!cache.TryGetValue(cacheId,out value)){
    if(testing&&fixture==null)throw new InvalidOperationException();
    value=Normalize(fixture!=null?await fixture(request,token.Token):await Translate(request,key,false,type,token.Token),type);
    if(version!=generation)return;
    if(forced=="word")value="@word\n"+Body(value);
    if(String.IsNullOrWhiteSpace(Body(value)))throw new FormatException();
    if(cache.Count>=200)cache.Clear();
    cache[cacheId]=value;
   }else{try{Hit(true);}catch{tray.ShowBalloonTip(2000,"WordLens","统计保存失败",ToolTipIcon.Warning);}}
   if(viewer!=ticket||version!=generation)return;
   answer=value;status="";
   if(Kind(s,value)=="sentence")active=null;
   try{var id=ActiveId();if(Saved(id)){Record(id);Sync();}}catch{tray.ShowBalloonTip(2000,"WordLens","计数保存失败",ToolTipIcon.Warning);}
   Render();
  }catch(Exception e){
   if(viewer==ticket&&version==generation){status=e is ApplicationException?e.Message:e is FormatException||e is ArgumentException?"模型返回的释义格式不完整，请重新划词。":e is OperationCanceledException?"翻译请求超时，请重试。":"翻译失败，请检查网络或稍后重试。";Render();}
  }finally{
   if(flight==token){flight=null;flightKey=null;}
   token.Dispose();
  }
 }
 async void Freeze(string word,string kind,Entry old=null,string note=null){
  string id=old==null?Key(word,kind):old.Key;
  if(key==""){Settings();return;}
  if(!pending.Add(id))return;
  try{
   Render();Sync();
   string result=(await Translate(word,key,true,kind)).Replace("\r","").Trim();
   if(kind!="word"){
    var pieces=result.Split(new[]{"\n@related\n"},StringSplitOptions.None);
    if(pieces.Length!=2||pieces[0].Trim().Length==0||pieces[1].Split('\n').Count(x=>x.Split('|').Length==2)<2||result.Contains("（输出已截断）"))throw new FormatException();
    if(kind=="phrase"&&!HasHan(word)&&!pieces[0].Split('\n').Any(x=>x.Split('|').Length==4))throw new FormatException();
   }
   result="@"+kind+"\n"+result;
   if(kind=="word"&&English(word)&&!word.Contains(" ")&&!result.Split('\n').Any(line=>line.Split('|').Length==4))throw new FormatException();
   Commit(word,result,old,note);
  }catch(Exception ex){
   System.Windows.Forms.MessageBox.Show("词典释义未保存，请重试。"+(ex is ApplicationException?ex.Message:""),"WordLens");
  }finally{pending.Remove(id);Render();Sync();}
 }
}
