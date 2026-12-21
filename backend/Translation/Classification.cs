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
 static bool HasHan(string s){return Regex.IsMatch(s,@"[\u4e00-\u9fff]");}
 static bool Complete(string s){
  if(Regex.IsMatch(s,@"^(?:[A-Za-z]\.){2,}$")||Regex.IsMatch(s,@"(?i)^(?:Mr|Dr|Prof|Mrs|Ms)\.(?:\s+\w+)?$"))return false;
  if(Regex.IsMatch(s,@"^[A-Za-z'-]+(?: +[A-Za-z'-]+){1,5}\.$"))return false;
  if(Regex.IsMatch(s,@"^[A-Za-z-]+\.$"))return false;
  return Regex.IsMatch(s,@"[。！？!?]|[.](?:\s|$)|[\r\n]") ||
   Regex.IsMatch(s,@"(?i)^\s*['“‘]*(?:i|we|you|they|she|he|it)(?:['’]\w+)?\s+\S") ||
   Regex.IsMatch(s,@"(?i)^(?:don't|do not|never|please|let's|did you|will you|can you|could you)\s+");
 }
 static string Kind(string term,string value){
  if(value.StartsWith("@sentence\n"))return "sentence";
  if(value.StartsWith("@phrase\n"))return "phrase";
  if(value.StartsWith("@word\n"))return "word";
  if(Complete(term))return "sentence";
  if(HasHan(term))return term.Length>7?"sentence":term.Length>3?"phrase":"word";
  if(!Regex.IsMatch(term,@"\s"))return "word";
  return value.Contains("|")?"phrase":"sentence";
 }
 static string Body(string value){return Regex.Replace(value,@"^@(sentence|word|phrase)\r?\n","");}
 static string Route(string term){
  if(Complete(term))return "sentence";
  if(HasHan(term))return "zh";
  return Regex.IsMatch(term,@"\s")?"multi":"word";
 }
 static string Normalize(string raw,string type){
  string value=raw.Replace("\r","").Trim();
  if(type=="phrase")return "@phrase\n"+Body(value);
  if(type=="sentence")return "@sentence\n"+Body(value);
  if(type=="multi"&&!value.StartsWith("@"))return (value.Contains("|")?"@phrase\n":"@sentence\n")+value;
  return value;
 }
}
