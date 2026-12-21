using System;
using System.Threading;
using System.Threading.Tasks;
using System.Drawing;
partial class WordLens {
 Func<string,CancellationToken,Task<string>> fixture;
 async Task CheckRequests(){
  int calls=0;bool cancelled=false;
  fixture=async (word,token)=>{
   calls++;await Task.Delay(word=="slow"?180:50);
   if(token.IsCancellationRequested)cancelled=true;
   return "n.|测试|"+word+"|Test.";
  };
  var p=new Point(100,100);
  Commit("same","@word\nfixed");
  Lookup("same",p,null);Lookup("same",p,null);Lookup("same",p,null);
  await Task.Delay(170);
  if(calls!=1||Find("word:same").Count!=2)Environment.Exit(33);
  Lookup("same",p,null);
  if(calls!=1||Find("word:same").Count!=3)Environment.Exit(34);
  Lookup("slow",p,null);Lookup("fast",p,null);await Task.Delay(320);
  if(!cancelled||!answer.Contains("fast"))Environment.Exit(35);
  Lookup(new string('a',130),p,null);await Task.Delay(160);
  if(calls!=4)Environment.Exit(36);
  Lookup(new string('a',limit+1),p,null);
  if(calls!=4||status.Length==0)Environment.Exit(37);
  fixture=null;cache.Clear();Hide();stats.Clear();
 }
}
