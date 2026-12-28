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
 async Task Check(){
  await CheckRequests();entries.Clear();entries.Add(new Entry{Term="switch",Value="/swɪtʃ/\nn.|开关|A small control that turns something on or off.|Press the switch.\nv.|改用，切换|To change from one thing to another.|I switched to tea.\nv.|交换|To give each other something in return.|Can we switch seats?\nn.|转变|A change from one thing to another.|The switch was easy."});
  active=Extract("We decided to ","switch"," off the lights.");original="switch";string sample=entries[0].Value.Replace("n.|开关","@context:switch off|关掉|To turn a device off.\nn.|开关");stats.Remove("switch");entries[0].Frozen=true;stats["switch"]=new Profile{Count=3,Time=Now()};
  entries.Add(new Entry{Term="interest",Value="n.|兴趣|A wish to know more.|I have an interest in art.",Frozen=true});
  entries.Add(new Entry{Term="consistency",Value="n.|一致性|The quality of staying the same.|We need consistency.",Frozen=true});
  stats["interest"]=new Profile{Count=8,Level=1,Time=Now()-60000};
  stats["consistency"]=new Profile{Count=5,Level=2,Time=Now()-90000};
  entries.Add(new Entry{Term="give up",Frozen=true,Value="@phrase\n/ɡɪv ʌp/\nphr. v.|放弃|To stop trying.|Do not give up.\n@related\nquit|放弃\nthrow in the towel|认输\ncall it quits|就此打住"});
  entries.Add(new Entry{Term="He finally gave up smoking.",Frozen=true,Value="@sentence\n他终于戒烟了。\n@related\nHe finally quit smoking.|他终于戒烟了。\nHe stopped smoking for good.|他彻底戒烟了。\nHe broke the habit.|他戒掉了这个习惯。"});
  foreach(var x in entries)x.Key=x.Term;
  page="library";Sync();
  var previousScene=active;
  active=Extract("The ","nighttime"," hours you would spend outdoors.");
  Popup(new Point(50,50),"nighttime","");
  foreach(var tag in new[]{"@context:nighttime hours","@context:nighttime hours|在户外过夜的时段|The hours spent outside at night."}){
   answer="/ˈnaɪttaɪm/\n"+tag+"\nn.|夜间|The time when it is dark outside.|Owls hunt at nighttime.";
   Render();await Task.Delay(450);
   if(await card.CoreWebView2.ExecuteScriptAsync("document.querySelectorAll('ol li').length===1 && document.querySelector('.example').textContent.includes('Owls') && !!document.querySelector('.sense')")!="true")Environment.Exit(71);
   if(tag.Contains("|")&&await card.CoreWebView2.ExecuteScriptAsync("document.querySelector('.sense').textContent.includes('spent outside') && document.querySelector('ol').textContent.includes('dark outside')")!="true")Environment.Exit(72);
  }
  active=previousScene;original="switch";
  page="library";Sync();Popup(new Point(50,50),"switch","");answer=sample;Render();
  await Task.Delay(1800);
  foreach(var view in new[]{main,card}){
   string name=view==main?"home":"popup";
   using(var f=File.Create(name+".png"))await view.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,f);
   if(await view.CoreWebView2.ExecuteScriptAsync("!!document.querySelector('h1')")!="true")Environment.Exit(8);
   await view.CoreWebView2.ExecuteScriptAsync("document.querySelector('.tabs button:last-child').click()");
   await Task.Delay(120);
   if(await view.CoreWebView2.ExecuteScriptAsync("document.querySelectorAll('.gloss').length===2 && (document.querySelector('.popup') ? document.body.innerText.includes('关掉') : !document.body.innerText.includes('关掉')) && !document.body.innerText.includes('Press the switch')")!="true")Environment.Exit(7);
   using(var f=File.Create(name+"-zh.png"))await view.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,f);
  }
  await main.CoreWebView2.ExecuteScriptAsync("document.querySelectorAll('.filters button')[1].click()");
  await Task.Delay(200);
  if(await main.CoreWebView2.ExecuteScriptAsync("document.querySelectorAll('nav .openEntry').length===1")!="true")Environment.Exit(31);
  await main.CoreWebView2.ExecuteScriptAsync("document.querySelector('.filters button').click()");
  await Task.Delay(200);
  page="overview";Sync();await Task.Delay(240);
  if(await main.CoreWebView2.ExecuteScriptAsync("document.querySelectorAll('.dist').length===3")!="true")Environment.Exit(32);
  using(var f=File.Create("overview.png"))await main.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,f);
  page="library";opt.Sort="count";Sync();await Task.Delay(200);
  if(await main.CoreWebView2.ExecuteScriptAsync("document.querySelector('nav span').textContent==='interest' && document.querySelectorAll('nav .dot').length===3")!="true")Environment.Exit(21);
  foreach(string kind in new[]{"phrase","sentence"}){
   await main.CoreWebView2.ExecuteScriptAsync("document.querySelector('[data-kind="+kind+"]').click()");
   await Task.Delay(220);
   if(await main.CoreWebView2.ExecuteScriptAsync("document.querySelectorAll('.alternative').length===3")!="true")Environment.Exit(22);
   using(var f=File.Create(kind+".png"))await main.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,f);
  }
  opt.Immerse=true;opt.EnglishUI=true;opt.Pin=true;opt.Width=420;opt.Height=380;opt.Font=20;Fit();Sync();Render();await Task.Delay(280);
  if(await card.CoreWebView2.ExecuteScriptAsync("!document.querySelector('.tabs')&&document.body.innerText.includes('Pinned')")!="true")Environment.Exit(18);
  contextual=true;
  var expected=Extract("A small ","control"," that turns something on or off.");
  cache["en:word:"+Request("control",expected)]="/kənˈtrəʊl/\nn.|-|The power to direct something.|Take control.";
  await card.CoreWebView2.ExecuteScriptAsync("let target=document.querySelector('li').childNodes;let text=Array.from(target).find(t=>t.textContent.includes('control'));let n=text.textContent.indexOf('control');getSelection().setBaseAndExtent(text,n,text,n+7);lookup()");
  await Task.Delay(350);
  if(title!="control"||history.Count!=1||active==null||active.Text!=expected.Text||active.Start!=8||!answer.Contains("Take control"))Environment.Exit(19);
  await card.CoreWebView2.ExecuteScriptAsync("document.querySelector('header button').click()");await Task.Delay(200);
  if(title!="switch"||history.Count!=0)Environment.Exit(20);
  original="He finally gave up smoking.";active=null;title=original;answer="@sentence\n他终于戒烟了。";Render();await Task.Delay(200);
  if(await card.CoreWebView2.ExecuteScriptAsync("document.querySelector('.translation')?.textContent==='他终于戒烟了。' && !document.querySelector('.tabs,.scene,.related')")!="true")Environment.Exit(23);
  using(var f=File.Create("sentence-popup.png"))await card.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,f);
  const string pickTitle="(()=>{let t=document.querySelector('h1').firstChild;getSelection().setBaseAndExtent(t,11,t,18);lookup()})()";
  auto.Checked=false;
  await card.CoreWebView2.ExecuteScriptAsync(pickTitle);await Task.Delay(180);
  if(title!="He finally gave up smoking."||history.Count!=0)Environment.Exit(75);
  auto.Checked=true;
  var titleScene=Extract("He finally ","gave up"," smoking.");
  cache["en:multi:"+Request("gave up",titleScene)]="@phrase\n@context:|-|Stopped doing something.\nphr. v.|-|Stop doing something.|She gave up.";
  await card.CoreWebView2.ExecuteScriptAsync(pickTitle);await Task.Delay(350);
  if(active==null||active.Start!=11||active.Text!=titleScene.Text||history.Count!=1||!answer.Contains("Stopped doing"))Environment.Exit(76);
  await card.CoreWebView2.ExecuteScriptAsync("document.querySelector('header button').click()");await Task.Delay(180);
  if(title!="He finally gave up smoking."||history.Count!=0)Environment.Exit(77);
  Hide();Toggle();await Task.Delay(200);if(!full||home.FormBorderStyle!=FormBorderStyle.None)Environment.Exit(6);
  Toggle();home.Close();Home();if(!home.Visible)Environment.Exit(5);
  await main.CoreWebView2.ExecuteScriptAsync("window.voiceTest().then(x=>window.audioOK=x>0).catch(e=>window.audioOK=String(e));true");
  await Task.Delay(1800);
  string ok=await main.CoreWebView2.ExecuteScriptAsync("window.audioOK");
  File.WriteAllText("voice-test.txt",ok);
  if(ok!="true")Environment.Exit(17);
  opt.Immerse=false;opt.EnglishUI=false;usage=new Usage();
  for(int i=0;i<7;i++){
   long n=new long[]{620,1200,360,980,450,760,840}[i];
   usage.Days[DateTime.Today.AddDays(-i).ToString("yyyy-MM-dd")]=new Daily{Total=n,Input=n*3/4,Output=n-n*3/4,Calls=3,Queries=3,Hits=1,QueryTokens=n-200};
   usage.Total+=n;usage.Input+=n*3/4;usage.Output+=n-n*3/4;usage.Calls+=3;
  }
  Settings();await Task.Delay(500);
  if(await main.CoreWebView2.ExecuteScriptAsync("document.querySelectorAll('.slider input[type=range]').length===4")!="true")Environment.Exit(24);
  await main.CoreWebView2.ExecuteScriptAsync("let r=document.querySelector('.slider input');Object.getOwnPropertyDescriptor(HTMLInputElement.prototype,'value').set.call(r,480);r.dispatchEvent(new Event('input',{bubbles:true}))");
  await Task.Delay(180);
  if(await main.CoreWebView2.ExecuteScriptAsync("document.querySelector('.slider output').textContent.includes('480')")!="true")Environment.Exit(25);
  using(var f=File.Create("settings.png"))await main.CoreWebView2.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,f);
  if(await main.CoreWebView2.ExecuteScriptAsync("!!document.querySelector('form input')")!="true")Environment.Exit(4);
  var web=main.CoreWebView2;
  await web.ExecuteScriptAsync("document.querySelector('.usageLink').click();Promise.all([...document.fonts].map(f=>f.load())).then(()=>window.loadedFonts=true);true");
  await Task.Delay(1200);
  if(await web.ExecuteScriptAsync("window.loadedFonts===true && document.querySelectorAll('.plot button').length===7")!="true")Environment.Exit(26);
  using(var f=File.Create("dashboard.png"))await web.CapturePreviewAsync(CoreWebView2CapturePreviewImageFormat.Png,f);
  await web.ExecuteScriptAsync("document.querySelectorAll('.period button')[1].click()");await Task.Delay(220);
  if(await web.ExecuteScriptAsync("document.querySelectorAll('.plot button').length===30")!="true")Environment.Exit(27);
  await web.ExecuteScriptAsync("document.querySelector('.return').click()");await Task.Delay(160);
  if(await web.ExecuteScriptAsync("document.querySelector('.slider input').value==='480'")!="true")Environment.Exit(28);
  await web.ExecuteScriptAsync("let scopeSelect=document.querySelector('#selectionScope');scopeSelect.value='global';scopeSelect.dispatchEvent(new Event('change',{bubbles:true}))");
  await Task.Delay(150);
  key="offline";await web.ExecuteScriptAsync("document.querySelector('form').noValidate=true;document.querySelector('[name=clipboard]').click();document.querySelector('[name=englishUI]').click();document.querySelector('form').requestSubmit()");
  await Task.Delay(350);
  OptionsLoad();if(opt.Scope!="global"||opt.ExtendedCopy)Environment.Exit(65);if(page!="library"||opt.Clipboard||!opt.EnglishUI||opt.Width!=480)Environment.Exit(39);
  entries.Clear();stats.Clear();Reload();Sync();await Task.Delay(250);
  await web.ExecuteScriptAsync("document.querySelector('.page .tools>button').click()");
  await Task.Delay(200);
  await web.ExecuteScriptAsync("let note=document.querySelector('.editor textarea');Object.getOwnPropertyDescriptor(HTMLTextAreaElement.prototype,'value').set.call(note,'offline note');note.dispatchEvent(new Event('input',{bubbles:true}))");
  await Task.Delay(100);
  await web.ExecuteScriptAsync("document.querySelector('.editor .primary').click()");await Task.Delay(300);
  Reload();if(entries[0].Note!="offline note")Environment.Exit(40);
  await web.ExecuteScriptAsync("document.querySelector('nav .trash').click()");await Task.Delay(200);
  await web.ExecuteScriptAsync("document.querySelector('dialog .keep').click()");await Task.Delay(200);
  if(entries.Count!=1)Environment.Exit(41);
  await web.ExecuteScriptAsync("document.querySelector('.removeEntry').click()");await Task.Delay(200);
  await web.ExecuteScriptAsync("document.querySelector('dialog .erase').click()");await Task.Delay(300);
  Reload();if(entries.Count!=0||db.Run("SELECT id FROM profiles").Count!=0)Environment.Exit(42);
  const string definition="Something that gives a person or group an advantage.";
  entries.Add(new Entry{Key="interest",Term="interest",Value="n.|利益|"+definition+"|Protect their interests.",Frozen=true});
  contextual=true;opt.Immerse=true;opt.TranslateSentences=true;page="library";Sync();await Task.Delay(300);
  var firstWord=Extract("","Something",definition.Substring(9));
  cache["en:word:"+Request("Something",firstWord)]="@word\n@context:|-|A thing that benefits someone.\npron.|-|An unnamed thing.|Something changed.";
  await web.ExecuteScriptAsync("(()=>{let text=[...document.querySelector('li').childNodes].find(n=>n.nodeType===3&&n.data.startsWith('Something'));getSelection().setBaseAndExtent(text,0,text,9);text.parentElement.dispatchEvent(new MouseEvent('mouseup',{bubbles:true}))})()");
  await Task.Delay(420);
  if(active==null||active.Start!=0||active.Text!=definition||title!="Something"||history.Count!=0)Environment.Exit(73);
  if(await card.CoreWebView2.ExecuteScriptAsync("document.querySelector('mark')?.textContent==='Something'&&document.querySelector('.sense')?.textContent.includes('benefits')&&!!document.querySelector('ol li')")!="true")Environment.Exit(74);
  tray.Dispose();Environment.Exit(0);
 }
 bool KindTest(){
  string[] sentences={"I give up","He finally gave up smoking after ten years.","Don't give up!","We will never give up"};
  foreach(string term in sentences)if(Route(term)!="sentence"||Kind(term,Normalize("译文",Route(term)))!="sentence")return false;
  return Route("give up")=="multi"&&Route("give")=="word"&&Kind("give up",Normalize("@phrase\nv.|放弃|Stop trying.|I gave up.","multi"))=="phrase"
    &&Kind("John gave up",Normalize("@sentence\n约翰放弃了。","multi"))=="sentence"
    &&!Instructions("sentence",false,true).Contains("@related")&&Instructions("phrase",true,false).Contains("@related");
 }
}
