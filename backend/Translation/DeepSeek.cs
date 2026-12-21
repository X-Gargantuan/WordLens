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
 static string Payload(string s,bool dictionary=false,bool english=false,string type="word",bool literal=true){
  return new JavaScriptSerializer().Serialize(new {model="deepseek-flash",thinking=new {type="disabled"},max_tokens=dictionary?2400:650,
   messages=new[]{new {role="system",content=Instructions(type,dictionary,english,literal)},
   new {role="user",content=s}}});
 }
 static string Parse(string json){
  dynamic data=new JavaScriptSerializer().DeserializeObject(json);
  var c=data["choices"][0];
  if(c["finish_reason"]=="length")return c["message"]["content"]+"（输出已截断）";
  return ((string)c["message"]["content"]).Trim();
 }
 async Task<string> Translate(string s,string token,bool dictionary=false,string type="word",System.Threading.CancellationToken cancel=default(System.Threading.CancellationToken)){
  using(var req=new HttpRequestMessage(HttpMethod.Post,"https://api.deepseek.com/chat/completions")){
   req.Headers.Authorization=new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",token);
   req.Content=new StringContent(Payload(s,dictionary,opt.Immerse,type,opt.TranslateSentences),Encoding.UTF8,"application/json");
   using(var res=await http.SendAsync(req,cancel)){
    int code=(int)res.StatusCode;
    if(!res.IsSuccessStatusCode)throw new ApplicationException(code==401?"密钥无效，请从托盘打开收藏。":code==402?"DeepSeek 余额不足。":code==429?"请求过于频繁，请稍后再试。":"服务返回 HTTP "+code);
    string raw=await res.Content.ReadAsStringAsync();try{CountTokens(raw,true,dictionary);}catch{tray.ShowBalloonTip(2000,"WordLens","Token 统计保存失败",ToolTipIcon.Warning);}return Parse(raw);
   }
  }
 }
}

