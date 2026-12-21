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

partial class WordLens : Form {
 [DllImport("user32")] static extern short GetAsyncKeyState(int key);
 [DllImport("user32")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32")] static extern uint GetWindowThreadProcessId(IntPtr h,out int pid);

 [DllImport("user32")] static extern bool SetProcessDPIAware();
 static string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WordLens-OpenSource");
 static string secret=Path.Combine(folder,"key.bin"),book=Path.Combine(folder,"生词本.txt");
 static HttpClient http=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false}){Timeout=TimeSpan.FromSeconds(20)};
 Dictionary<string,string> cache=new Dictionary<string,string>();
 string key=Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY")??"",original="",answer="";
 NotifyIcon tray=new NotifyIcon();
 Point start;
 IntPtr source;
 bool down;int gesture;readonly System.Threading.SemaphoreSlim capture=new System.Threading.SemaphoreSlim(1,1);
 int ticket;
 int limit=500;
 Timer timer=new Timer{Interval=16};
 ToolStripMenuItem auto=new ToolStripMenuItem("Codex 中选中文字后立即翻译"){Checked=true,CheckOnClick=true};
 class Entry{ public string Key,Note; public long SavedAt{get;set;} public bool Frozen{get;set;} public int Initial{get;set;}
  public string Term{get;set;} public string Value{get;set;}
  public override string ToString(){return Term;}
 }
 List<Entry> entries=new List<Entry>();
 string library=Path.Combine(folder,"collection.jsonl");

 WebView2 main=new WebView2(),card=new WebView2();
 Form home=new Form();
 string page="library",status="",title="";
 bool full,testing;
 FormWindowState previous;
 JavaScriptSerializer json=new JavaScriptSerializer{MaxJsonLength=int.MaxValue};
 async void Design(){
  try{
   OptionsLoad();contextual=!File.Exists(preferences)||File.ReadAllText(preferences).Contains("context");OpenData();
   BackColor=home.BackColor=Color.FromArgb(250,249,245);
   TopMost=true;ShowInTaskbar=false;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
   float scale;using(var g=CreateGraphics())scale=g.DpiX/96f;
   dpi=scale;Fit();
   home.Text="WordLens";home.StartPosition=FormStartPosition.CenterScreen;
   var a=Screen.PrimaryScreen.WorkingArea;
   home.MinimumSize=new Size(720,500);
   home.Size=new Size(Math.Min((int)(1140*scale),a.Width-40),Math.Min((int)(760*scale),a.Height-40));
   home.FormClosing+=(o,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;home.Hide();}};
   card.Dock=main.Dock=DockStyle.Fill;Controls.Add(card);home.Controls.Add(main);
   auto.CheckedChanged+=delegate{Sync();};
   if(key=="")page="settings";
   var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(folder,"WebView"));
   await Attach(main,env);await Attach(card,env);
   if(testing){opt=new Options();Fit();await Check();}
   else timer.Start();
  }catch(Exception ex){if(testing)Environment.Exit(9);MessageBox.Show(ex.Message);Application.Exit();}
 }
 static string Protect(string s,bool save){
  return save?Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(s),null,DataProtectionScope.CurrentUser)):
   Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(s),null,DataProtectionScope.CurrentUser));
 }
 void Popup(Point p,string title,string text){
  this.title=title;status=text;answer="";Render();
  var a=Screen.FromPoint(p).WorkingArea;
  if(opt.Pin&&opt.X!=int.MinValue)Position(new Point(opt.X,opt.Y));else if(history.Count==0)Location=new Point(Math.Max(a.Left,Math.Min(a.Right-Width,p.X+12)),Math.Max(a.Top,p.Y+Height+18>a.Bottom?p.Y-Height-10:p.Y+18));
  if(opt.Pin&&opt.X==int.MinValue){opt.X=Left;opt.Y=Top;Atomic(pref,json.Serialize(opt));}Show();
 }
 protected override bool ShowWithoutActivation{get{return true;}}
 int viewer;
 WordLens(){
  Directory.CreateDirectory(folder);
  try{if(File.Exists(secret))key=Protect(File.ReadAllText(secret),false);
   if(File.Exists(secret+".limit"))limit=Math.Min(2000,Math.Max(10,int.Parse(File.ReadAllText(secret+".limit"))));}catch{}
  if(!headless)Design();
  var menu=new ContextMenuStrip();menu.Items.Add(auto);
  menu.Items.Add("设置",null,delegate{Settings();});
  menu.Items.Add("我的收藏",null,delegate{Home();});
  menu.Items.Add("退出",null,delegate{tray.Dispose();Application.Exit();});
  var icons=typeof(WordLens).Assembly;
  home.Icon=Icon=new System.Drawing.Icon(icons.GetManifestResourceStream("WordLens.ico"),SystemInformation.IconSize);
  tray.Icon=new System.Drawing.Icon(icons.GetManifestResourceStream("WordLens.ico"),SystemInformation.SmallIconSize);tray.Text="WordLens · 划词翻译";tray.ContextMenuStrip=menu;tray.Visible=true;
  tray.DoubleClick+=delegate{Home();};
  var windowHandle=Handle;
  timer.Tick+=Tick;
 }
 [STAThread] static int Main(string[] args){

  if(args.Length>0&&args[0]=="--test"){
   string x="一\"\nabc";
   return Protect(Protect(x,true),false)==x && Payload(x).Contains("deepseek-flash") && Parse(@"{""choices"":[{""finish_reason"":""stop"",""message"":{""content"":""你好""}}]}")=="你好"?0:1;
  }
  if(args.Contains("--unit")||args.Contains("--verify-copy"))return Tests(args);
  if(args.Contains("--preview")){SetProcessDPIAware();Application.EnableVisualStyles();Isolate();var t=new WordLens();t.testing=true;t.Home();Application.Run();return 0;}
  bool first;
  using(var mutex=new System.Threading.Mutex(true,"Local\\WordLensOpenSource",out first)){
   if(!first){MessageBox.Show("WordLens 正在运行，请双击托盘图标打开收藏。");return 0;}
   SetProcessDPIAware();Application.EnableVisualStyles();
   ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
   var app=new WordLens();
   app.Home();
   Application.Run();GC.KeepAlive(app);
  }
  return 0;
 }
}
