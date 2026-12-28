using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

partial class WordLens {
 class Options{
  public int Width=460,Height=450,Font=17;
  public bool Pin=false,Immerse=false,Clipboard=true,EnglishUI=false;public bool TranslateSentences=true;public int Format=0;
  public string Scope="codex",AllowedApps="",BlockedApps="";
  public bool ExtendedCopy=false;
  public string Sort="recent";
  public int X=int.MinValue,Y=int.MinValue;
 }
 class Daily{
  public long Input,Output,Total,Calls,Queries,QueryTokens,Hits;
 }
 class Usage{
  public Dictionary<string,Daily> Days=new Dictionary<string,Daily>();
  public long Input,Output,Total,Calls;
 }
 Options opt=new Options();
 Usage usage=new Usage();
 string pref=Path.Combine(folder,"reader.json"),metrics=Path.Combine(folder,"tokens.json");
 float dpi=1;
 Stack<Action> history=new Stack<Action>();
 static long Now(){return (DateTime.UtcNow.Ticks-621355968000000000L)/10000;}
 static void Atomic(string file,string text){
  Directory.CreateDirectory(Path.GetDirectoryName(file));
  File.WriteAllText(file+".tmp",text,Encoding.UTF8);
  if(File.Exists(file))File.Replace(file+".tmp",file,null);else File.Move(file+".tmp",file);
 }
 void OptionsLoad(){
  if(File.Exists(pref))opt=json.Deserialize<Options>(File.ReadAllText(pref));
  if(opt.Format==0){opt.EnglishUI=opt.Immerse;opt.Format=1;}
 }
 Daily Today(){
  string date=DateTime.Now.ToString("yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture);
  if(!usage.Days.ContainsKey(date))usage.Days[date]=new Daily();
  return usage.Days[date];
 }
 void SaveMetrics(){SaveUsage();if(page=="settings")Sync();}
 void Hit(bool persist){
  var day=Today();day.Hits++;day.Queries++;
  if(persist&&!testing)SaveMetrics();
 }
 void CountTokens(string response,bool persist,bool dictionary=false){
  var data=json.Deserialize<Dictionary<string,object>>(response);
  if(!data.ContainsKey("usage"))return;
  dynamic u=data["usage"];if(u==null)return;
  usage.Input+=(long)u["prompt_tokens"];usage.Output+=(long)u["completion_tokens"];
  usage.Total+=(long)u["total_tokens"];usage.Calls++;
  var day=Today();
  day.Input+=(long)u["prompt_tokens"];day.Output+=(long)u["completion_tokens"];
  day.Total+=(long)u["total_tokens"];day.Calls++;
  if(!dictionary){day.Queries++;day.QueryTokens+=(long)u["total_tokens"];}
  if(persist)SaveMetrics();
 }
 void Fit(){
  var area=Screen.FromPoint(Cursor.Position).WorkingArea;
  ClientSize=new Size(Math.Min(area.Width,(int)(dpi*opt.Width)),Math.Min(area.Height,(int)(dpi*opt.Height)));
  if(opt.Pin&&opt.X!=int.MinValue)Position(new Point(opt.X,opt.Y));
 }
 void Position(Point p){
  var a=Screen.FromPoint(p).WorkingArea;
  Location=new Point(Math.Max(a.Left,Math.Min(a.Right-Width,p.X)),Math.Max(a.Top,Math.Min(a.Bottom-Height,p.Y)));
 }
 void Store(){Atomic(pref,json.Serialize(opt));Fit();Sync();Render();}
 void Features(WebView2 view,string action,dynamic msg){
  if(action=="pin"){opt.Pin=!opt.Pin;opt.X=Left;opt.Y=Top;Store();}
  if(action=="move"&&view==card){
   Position(new Point(Left+(int)((double)msg["dx"]*dpi),Top+(int)((double)msg["dy"]*dpi)));
   if(opt.Pin){opt.X=Left;opt.Y=Top;Atomic(pref,json.Serialize(opt));}
  }
  if(action=="back"&&history.Count>0){StopFlight();ticket++;history.Pop()();Render();}
  if(action=="lookup"){
   string word=((string)msg["word"]).Trim();
   var data=(IDictionary<string,object>)msg;
   object selection;
   if(word.Length==0||(!auto.Checked&&data.TryGetValue("selection",out selection)&&true.Equals(selection)))return;
   if(view==card&&answer.Length>0){
    string t=title,s=original,a=answer;Scene c=active;
    history.Push(delegate{title=t;original=s;answer=a;active=c;status="";});
   }else if(view!=card)history.Clear();
   Scene nested=null;
    object rawContext,rawStart;
    if(contextual&&data.TryGetValue("context",out rawContext)&&data.TryGetValue("start",out rawStart)&&rawStart is int){
     string text=rawContext as string;
     int offset=(int)rawStart;
     if(text!=null&&text.Length<=300&&offset>=0&&offset<=text.Length-word.Length&&text.Substring(offset,word.Length)==word)
      nested=new Scene{Text=text,Start=offset,Word=word};
    }
    Lookup(word,Cursor.Position,nested);
  }
  EditAction(action,msg);
  if(action=="sort"){opt.Sort=(string)msg["order"];Store();}
  if(action=="apply"){
   gesture++;
   string scope=(string)msg["scope"];
   opt.Scope=scope=="global"||scope=="custom"?scope:"codex";
   opt.AllowedApps=(string)msg["allowedApps"];
   opt.BlockedApps=(string)msg["blockedApps"];
   opt.ExtendedCopy=(bool)msg["extendedCopy"];
   opt.Clipboard=(bool)msg["clipboard"];opt.EnglishUI=(bool)msg["englishUI"];opt.TranslateSentences=(bool)msg["translateSentences"];
   opt.Width=Math.Min(760,Math.Max(380,(int)msg["width"]));
   opt.Height=Math.Min(850,Math.Max(320,(int)msg["height"]));
   opt.Font=Math.Min(26,Math.Max(13,(int)msg["font"]));
   if(!opt.Pin&&(bool)msg["pin"]){opt.X=int.MinValue;opt.Y=int.MinValue;}
   opt.Pin=(bool)msg["pin"];
   if(opt.Immerse!=(bool)msg["immerse"]){history.Clear();Hide();ticket++;answer="";}
   opt.Immerse=(bool)msg["immerse"];opt.Format=1;Store();
  }
 }
}
