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
 static bool Supported(int pid){
  try{using(var proc=Process.GetProcessById(pid)){
   string name=proc.ProcessName;
   return name.Equals("Codex",StringComparison.OrdinalIgnoreCase) ||
    (name.Equals("ChatGPT",StringComparison.OrdinalIgnoreCase) && proc.MainModule.FileName.IndexOf(@"\OpenAI.Codex_",StringComparison.OrdinalIgnoreCase)>=0);
  }}catch{return false;}
 }
 static string Selection(IntPtr h,Point p,Point startPoint,int max,bool enabled,out Scene scene){
  scene=null;
  try{
   var root=AutomationElement.FromHandle(h); if(root==null)return null;
   string fallback="";var el=AutomationElement.FromPoint(new System.Windows.Point(p.X,p.Y));
   for(int i=0;i<24 && el!=null;i++){
    if(el.Current.IsPassword)return null;
    object obj;
    if(el.TryGetCurrentPattern(TextPattern.Pattern,out obj)){
     var ranges=((TextPattern)obj).GetSelection();
     if(ranges.Length==1){
      string text=ranges[0].GetText(max+1);
      if(text.Length>max)return new string('x',max+1);
      var boxes=ranges[0].GetBoundingRectangles();
      Func<Point,bool> near=q=>boxes.Any(box=>box.Top-14<=q.Y && box.Bottom+14>=q.Y && box.Left-15<=q.X && box.Right+15>=q.X);
      if(!String.IsNullOrWhiteSpace(text)&&near(p)&&near(startPoint)){
       fallback=text;
       if(enabled&&!Complete(text.Trim())&&English(text.Trim()))scene=Context(ranges[0],text);
       if(el.Current.ControlType==ControlType.Document)return text;
      }
     }
    }
    if(el.Equals(root))break;
    el=TreeWalker.ControlViewWalker.GetParent(el);
   }
   return fallback;
  }catch{}
  return "";
 }
 [DllImport("user32")] static extern uint GetClipboardSequenceNumber();
 [DllImport("user32")] static extern IntPtr GetClipboardOwner();
 async Task<string> ReadByCopy(IntPtr window,int pid,int id){
  try{
   uint before=GetClipboardSequenceNumber();
   var old=Clipboard.GetDataObject();
   var saved=new DataObject();
   if(old!=null)foreach(string fmt in old.GetFormats(false)){
    if(fmt!=DataFormats.UnicodeText && fmt!=DataFormats.Text && fmt!=DataFormats.Html &&
       fmt!=DataFormats.Rtf && fmt!=DataFormats.Bitmap && fmt!=DataFormats.FileDrop &&
       fmt!="PNG" && fmt!="CSV")continue;
    object data=old.GetData(fmt,false);
    if(data!=null)saved.SetData(fmt,false,data);
   }
   bool empty=old==null||old.GetFormats(false).Length==0;
   if(!empty && saved.GetFormats(false).Length==0)return "";
   if(id!=ticket||window!=GetForegroundWindow()||GetClipboardSequenceNumber()!=before||down||!auto.Checked)return "";
   foreach(int k in new[]{16,17,18,91,92})if(GetAsyncKeyState(k)<0)return "";
   SendKeys.SendWait("^c");
   for(int i=0;i<24;i++){
    await Task.Delay(20);
    uint after=GetClipboardSequenceNumber();
    if(after==before)continue;
    int owner;GetWindowThreadProcessId(GetClipboardOwner(),out owner);
    if(owner!=pid && !Supported(owner))return "";
    string text=Clipboard.GetText();
    if(after!=GetClipboardSequenceNumber())return "";
    if(empty)Clipboard.Clear();else Clipboard.SetDataObject(saved,true,5,20);
    return text;
   }
  }catch{}
  return "";
 }
 async void Tick(object sender,EventArgs args){
  bool held=GetAsyncKeyState(1)<0;
  if(held==down)return;
  down=held;Point p=Cursor.Position;
  if(held){
   gesture++;start=p;source=GetForegroundWindow();
   if(!opt.Pin&&(!Bounds.Contains(p)||!Visible)){Hide();ticket++;history.Clear();}
   return;
  }
  if(!auto.Checked||source!=GetForegroundWindow()||Math.Abs(p.X-start.X)+Math.Abs(p.Y-start.Y)<6)return;
  int pid;GetWindowThreadProcessId(source,out pid);
  if(!Supported(pid))return;
  int turn=gesture;int id=ticket;IntPtr h=source;Point first=start;
  await Task.Delay(130);
  await capture.WaitAsync();
  try{
   if(turn!=gesture||id!=ticket||h!=GetForegroundWindow())return;
   Scene scene=null;string s=await Task.Run(()=>Selection(h,p,first,limit,contextual,out scene));
   if(turn!=gesture||id!=ticket||h!=GetForegroundWindow()||!auto.Checked)return;
   if(s==null||down)return;
   if(opt.Clipboard&&String.IsNullOrWhiteSpace(s))s=await ReadByCopy(h,pid,id);
   if(turn!=gesture||id!=ticket||h!=GetForegroundWindow()||down||!auto.Checked)return;
   if(String.IsNullOrWhiteSpace(s)){Popup(p,"未读取到文字","请在正文中重新拖选。");return;}
   else {history.Clear();Lookup(s,p,scene);}
  }finally{capture.Release();}
 }
}
