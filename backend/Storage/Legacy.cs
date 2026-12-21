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
 void LoadEntries(){
  if(File.Exists(book))foreach(var block in File.ReadAllText(book).Split(new[]{"────────────"},StringSplitOptions.RemoveEmptyEntries)){
   var lines=block.Trim().Replace("\r","").Split(new[]{'\n'},3);
   if(lines.Length==3)entries.Add(new Entry{Term=lines[1],Value=lines[2]});
  }
  if(File.Exists(library))foreach(var line in File.ReadLines(library)){
   if(!String.IsNullOrWhiteSpace(line)){var item=json.Deserialize<Entry>(line);if(item==null||item.Term==null||item.Value==null)throw new InvalidDataException("旧词库格式无效");entries.Add(item);}
  }
  entries.Reverse();
 }
 string StatsPath(string word){
  using(var sha=System.Security.Cryptography.SHA256.Create())
   return Path.Combine(folder,"queries",BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(Legacy(word)))).Replace("-","")+".json");
 }
 string CountPath(string word){return StatsPath(word).Replace(Path.DirectorySeparatorChar+"queries"+Path.DirectorySeparatorChar,Path.DirectorySeparatorChar+"counts"+Path.DirectorySeparatorChar);}
}
