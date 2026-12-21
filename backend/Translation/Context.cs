using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Automation.Text;

partial class WordLens {
 class Scene {
  public string Text{get;set;}
  public int Start{get;set;}
  public string Word{get;set;}
  public string Value{get;set;}
  public int Hits{get;set;}
 }
 class Profile {
  public int Level{get;set;} public long Time{get;set;} public int Count{get;set;}
 }
 Scene active;
 bool contextual=true;
 string preferences=Path.Combine(folder,"context.cfg");
 Dictionary<string,Profile> stats=new Dictionary<string,Profile>();
 static bool English(string s){return s.Length<=90 && Regex.IsMatch(s,@"^[A-Za-z]+(?:['’ -][A-Za-z]+){0,9}$");}
 static string Legacy(string s){return English(s)?s.ToLowerInvariant():s;}
 static Scene Extract(string left,string raw,string right){
  string word=raw.Trim();
  if(!English(word))return null;
  left+=raw.Substring(0,raw.Length-raw.TrimStart().Length);
  right=raw.Substring(raw.TrimEnd().Length)+right;
  left=Regex.Split(left,@"[\r\n。？！]|(?<=[.!?])\s+").Last().TrimStart();
  var end=Regex.Match(right,@"[\r\n]|[。？！]|[.!?](?=\s|$)");
  if(end.Success)right=right.Substring(0,end.Index+1);
  right=right.TrimEnd();
  int budget=300-word.Length;
  int before=Math.Min(left.Length,Math.Max(budget/2,budget-right.Length));
  left=left.Substring(left.Length-before);
  right=right.Substring(0,Math.Min(right.Length,budget-before));
  if(left.Length+right.Length==0)return null;
  return new Scene{Word=word,Text=left+word+right,Start=left.Length};
 }
 static Scene Context(TextPatternRange range,string raw){
  try{
   var whole=range.Clone();
   whole.MoveEndpointByUnit(TextPatternRangeEndpoint.Start,TextUnit.Character,-300);
   whole.MoveEndpointByUnit(TextPatternRangeEndpoint.End,TextUnit.Character,300);
   var left=whole.Clone();var right=whole.Clone();
   left.MoveEndpointByRange(TextPatternRangeEndpoint.End,range,TextPatternRangeEndpoint.Start);
   right.MoveEndpointByRange(TextPatternRangeEndpoint.Start,range,TextPatternRangeEndpoint.End);
   string l=left.GetText(1000),r=right.GetText(1000);
   if(l+raw+r==whole.GetText(2200))return Extract(l,raw,r);
  }catch{}
  return null;
 }
 string Request(string word,Scene scene){
  return scene==null?word:json.Serialize(new {selection=word,before=scene.Text.Substring(0,scene.Start),after=scene.Text.Substring(scene.Start+word.Length)});
 }
 HashSet<string> pending=new HashSet<string>();

}
