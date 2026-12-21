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
 void Push(WebView2 view,object value){
  if(view.CoreWebView2!=null&&!view.IsDisposed)view.CoreWebView2.PostWebMessageAsJson(json.Serialize(value));
 }
 void Sync(){
  Push(main,new {opt,usage,page,entries=entries.Select(x=>new {x.Key,x.Term,x.Note,x.Value,x.Frozen,kind=Kind(x.Term,x.Value),saving=pending.Contains(x.Key),profile=Find(x.Key)}).ToArray(),contextual,limit,enabled=auto.Checked,configured=key.Length>0,full});
 }
 void Render(){
  Push(card,new {opt,back=history.Count>0,page="card",title,status,answer,kind=Kind(original,answer),scene=answer.Length==0?null:active,saving=pending.Contains(ActiveId()),count=Find(ActiveId()).Count,saved=Saved(ActiveId())});
 }
 void Home(){
  if(!opt.Pin)Hide();if(home.WindowState==FormWindowState.Minimized)home.WindowState=FormWindowState.Normal;
  home.Show();home.Activate();Sync();
 }
 void Settings(){page="settings";Home();}
 void Toggle(){
  if(!full)previous=home.WindowState;
  home.WindowState=FormWindowState.Normal;
  full=!full;home.FormBorderStyle=full?FormBorderStyle.None:FormBorderStyle.Sizable;
  home.WindowState=full?FormWindowState.Maximized:previous;Sync();
 }
 async Task Attach(WebView2 view,CoreWebView2Environment env){
  await view.EnsureCoreWebView2Async(env);
  var core=view.CoreWebView2;
  core.SetVirtualHostNameToFolderMapping("wordlens.local",Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"ui"),CoreWebView2HostResourceAccessKind.Deny);
  core.Settings.AreDefaultContextMenusEnabled=false;core.Settings.IsStatusBarEnabled=false;core.Settings.AreDevToolsEnabled=false;
  core.Settings.IsPasswordAutosaveEnabled=false;core.Settings.IsZoomControlEnabled=false;
  core.NavigationStarting+=(o,e)=>{e.Cancel=e.Uri!="https://wordlens.local/index.html";};
  core.NewWindowRequested+=(o,e)=>e.Handled=true;
  core.WebMessageReceived+=(o,e)=>{
   if(e.Source!="https://wordlens.local/index.html")return;
   try{
    dynamic msg=json.DeserializeObject(e.WebMessageAsJson);
    string action=msg["action"];Features(view,action,msg);
    if(action=="ready"){if(view==main)Sync();else Render();return;}
    if(action=="speak"){
     if(view==card)Speak(Spoken(original,answer));
     else{Entry x=entries[(int)msg["index"]];Speak(Spoken(x.Term,x.Value));}
    }
    if(view==card){
     if(action=="close"){StopFlight();ticket++;Hide();history.Clear();}
     if(action=="library"){page="library";Home();}
     if(action=="save"&&answer.Length>0&&!Saved(ActiveId())&&(string)msg["term"]==title)Freeze(Canonical(original,Kind(original,answer),answer),Kind(original,answer));
     return;
    }
    if(action=="full")Toggle();
    if(action=="library"||action=="settings"||action=="overview"){page=action;Sync();}
    if(action=="pause")auto.Checked=!auto.Checked;
    if(action=="apply"){
     contextual=(bool)msg["contextual"];File.WriteAllText(preferences,(contextual?"context ":""));
     string token=((string)msg["token"]).Trim();
     if(token.Length>0){File.WriteAllText(secret,Protect(token,true));key=token;}
     limit=Math.Max(10,Math.Min(2000,(int)msg["limit"]));
     File.WriteAllText(secret+".limit",limit.ToString());page="library";Sync();
    }
   }catch(ApplicationException err){MessageBox.Show(err.Message);}catch{MessageBox.Show("未能完成操作，请检查设置和本地文件权限。");}
  };
  core.Navigate("https://wordlens.local/index.html");
 }
}
