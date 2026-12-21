using System;
using System.IO;
using System.Linq;
partial class WordLens{
 static bool headless;
 static void Isolate(){
  folder=Path.Combine(Path.GetTempPath(),"WordLens-"+Guid.NewGuid());
  secret=Path.Combine(folder,"key.bin");book=Path.Combine(folder,"生词本.txt");
 }
 static int Tests(string[] args){
   var scopeTest=new Options();
   if(!Allowed(scopeTest,"Codex",true)||Allowed(scopeTest,"chrome",false))return 61;
   scopeTest.Scope="global";scopeTest.BlockedApps="WeChat.exe， OUTLOOK";
   if(!Allowed(scopeTest,"chrome",false)||Allowed(scopeTest,"outlook",false)||Allowed(scopeTest,"WordLens",false))return 62;
   scopeTest.Scope="custom";
   if(Allowed(scopeTest,"Codex",true))return 63;
   scopeTest.AllowedApps="chrome.exe, msedge; ChatGPT";
   if(!Allowed(scopeTest,"Chrome",false)||Allowed(scopeTest,"chrome2",false)||!Allowed(scopeTest,"chatgpt",false))return 64;
  headless=true;Isolate();
  bool copy=args.Contains("--verify-copy");
  if(copy){
   var source=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"WordLens-OpenSource");
   Directory.CreateDirectory(folder);
   foreach(var name in new[]{"tokens.json","collection.jsonl","生词本.txt"}){
    string path=Path.Combine(source,name);if(File.Exists(path))File.Copy(path,Path.Combine(folder,name));
   }
   foreach(string sub in new[]{"counts","queries"}){
    var path=Path.Combine(source,sub);if(!Directory.Exists(path))continue;
    Directory.CreateDirectory(Path.Combine(folder,sub));
    foreach(var f in Directory.GetFiles(path,"*.json"))File.Copy(f,Path.Combine(folder,sub,Path.GetFileName(f)));
   }
  }
  var t=new WordLens();
  try{
   if(!copy){
    File.WriteAllText(t.library,t.json.Serialize(new Entry{Term="learn",Value="old",Initial=2}));
    File.WriteAllText(t.metrics,"{\"Total\":42,\"Calls\":1}");
   }
   t.OpenData();
   if(t.db.Run("PRAGMA integrity_check").Single()!="ok")return 12;
   int n=t.entries.Count;
   long total=t.usage.Total;
   t.db.Dispose();t.OpenData();
   if(n!=t.entries.Count||total!=t.usage.Total)return 13;
   if(copy)return 0;
   if(Canonical("worked","word","@lemma:work")!="work"||Key("Give  up","phrase")!=Key("give up","phrase"))return 21;
   if(n!=1||total!=42||!t.KindTest()||!PromptTests())return 14;
   if(Key("US","word")==Key("us","word")||Key("Apple","word")==Key("apple","word")||Key("give  up","phrase")!=Key("give up","phrase")||Route("U.S.")!="word"||Route("Mr. Smith")=="sentence")return 15;
   t.Commit("work","@word\nexample");string id="word:work";
   t.Record(id);var p=t.Find(id);p.Level=2;t.UpdateProfile(id,p);
   t.Commit("work","@word\nrevised",t.entries[0],"note");t.Reload();
   if(t.Find(id).Count!=2||t.Find(id).Level!=2||t.entries[0].Note!="note")return 16;
   try{t.db.Transaction(delegate{t.db.Run("DELETE FROM entries");throw new InvalidOperationException();});}catch(InvalidOperationException){}
   t.Reload();if(!t.Saved(id))return 17;
   t.Commit("work","@phrase\nnew",t.entries.First(x=>x.Key==id),"keep");t.Reload();
   if(t.Saved(id)||t.Find("phrase:work").Count!=2||t.Find("phrase:work").Level!=2||t.entries.First(x=>x.Key=="phrase:work").Note!="keep")return 20;
   t.RemoveWord("phrase:work");t.Commit("work","@word\nnew");t.Reload();
   if(t.Find(id).Count!=1||t.Find(id).Level!=0||t.entries[0].Note!=null&&t.entries[0].Note!="")return 18;
   t.Hit(true);t.Reload();if(t.Today().Hits!=1)return 19;
   return 0;
  }catch(Exception ex){File.WriteAllText("test-error.log",ex.ToString());return 90;}
  finally{if(t.db!=null)t.db.Dispose();t.tray.Dispose();if(copy&&Path.GetDirectoryName(folder)==Path.GetTempPath().TrimEnd('\\')&&Path.GetFileName(folder).StartsWith("WordLens-"))Directory.Delete(folder,true);}
 }
}


