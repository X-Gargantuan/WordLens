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
 static string[] Parts(string s){return s.Split(new[]{"|||"},2,StringSplitOptions.None).Select(v=>v.Trim().Replace("\r\n","\n").Replace("\n","\r\n")).ToArray();}
 static string Spoken(string src,string result){
  result=Body(result).Split(new[]{"\n@related\n"},StringSplitOptions.None)[0];
  return src.Count(ch=>ch>='一'&&ch<='鿿')>0 && Parts(result).Length==1 && result.Any(ch=>ch>='A'&&ch<='z')?result:src;
 }
 SpeechSynthesizer voice;
 void Speak(string s){
  try{
   if(voice==null)voice=new SpeechSynthesizer();
   voice.SpeakAsyncCancelAll();
   var lang=s.Any(ch=>ch>='一'&&ch<='鿿')?"zh":"en";
   var v=voice.GetInstalledVoices().FirstOrDefault(a=>a.Enabled&&a.VoiceInfo.Culture.TwoLetterISOLanguageName==lang);
   if(v==null)throw new Exception();
   voice.SelectVoice(v.VoiceInfo.Name);voice.Rate=-1;voice.SpeakAsync(s);
  }catch{MessageBox.Show("请检查 Windows 语音包和音频设备。");}
 }
}
