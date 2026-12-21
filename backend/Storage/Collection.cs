using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
partial class WordLens{
 static string Clean(string term){
  string s=Regex.Replace(term.Trim(),@"\s+"," ").Replace('’','\'');
  if(Regex.IsMatch(s,@"^(?:[A-Za-z]\.){2,}$")||Regex.IsMatch(s,@"(?i)^(mr|mrs|dr|ms|prof|etc)\.$"))return s;
  string t=s.Trim('“','”','"','，',',','。',';',':','；','：').Trim();
  return t.Length==0?s:t;
 }
 static string Key(string term,string type){
  string s=Clean(term);
  if(type!="sentence"&&!Regex.IsMatch(s,@"^(?:[A-Za-z]\.){2,}$"))s=s.TrimEnd('.','?','!');
  if(type=="phrase" && !Regex.IsMatch(s,@"\b[A-Z]{2,}\b|\s[A-Z]"))s=s.ToLowerInvariant();
  return type+":"+s;
 }
 static string Canonical(string term,string kind,string value){
  if(kind=="word"&&Regex.IsMatch(term,@"^[a-zA-Z'’-]+$")&&!Regex.IsMatch(term,"^[A-Z]{2,}$")){
   var m=Regex.Match(value,@"(?m)^@lemma:([a-zA-Z'’-]+)\s*$");
   if(m.Success){
    string root=m.Groups[1].Value;
    return root;
   }
  }
  return Clean(term);
 }
 string ActiveId(){string kind=Kind(original,answer);return Key(Canonical(original,kind,answer),kind);}
 Profile Find(string id){Profile p;return stats.TryGetValue(id,out p)?p:new Profile();}
 bool Saved(string id){return entries.Any(x=>x.Key==id);}
 void Record(string id){
  if(!Saved(id))return;
  var p=Find(id);
  UpdateProfile(id,new Profile{Count=p.Count+1,Time=Now(),Level=p.Level});
 }
 void Commit(string word,string value,Entry old=null,string note=null){
  if(String.IsNullOrWhiteSpace(value)||value.Contains("@context")||value.Contains("（输出已截断）"))throw new FormatException();
  string id=Key(word,Kind(word,value));
  if((old==null||old.Key!=id)&&Saved(id))throw new ApplicationException("目标分类已有同名词条，已保留原记录。");
  var p=old==null?new Profile{Count=1,Time=Now()}:Find(old.Key);
  var item=new Entry{Key=id,Term=word,Value=value,Frozen=true,Initial=p.Count,SavedAt=p.Time,Note=note??(old==null?"":old.Note)};
  db.Transaction(delegate{
   if(old!=null)db.Run("DELETE FROM entries WHERE id=?",old.Key);
   WriteEntry(item,p);
  });
  if(old==null)entries.Insert(0,item);else{entries[entries.IndexOf(old)]=item;stats.Remove(old.Key);}
  stats[id]=p;
 }
 void RemoveWord(string id){
  if(!Saved(id)||pending.Contains(id))return;
  db.Transaction(()=>db.Run("DELETE FROM entries WHERE id=?",id));
  entries.RemoveAll(e=>e.Key==id);stats.Remove(id);cache.Clear();history.Clear();
  if(ActiveId()==id)StopFlight();
  if(ActiveId()==id){ticket++;Hide();answer=original=title=status="";active=null;}
 }
 void EditAction(string action,dynamic msg){
  if(action=="classify"&&answer.Length>0){
   string kind=msg["kind"];
   if(Valid(kind))Lookup(original,Cursor.Position,null,kind);
  }
  if(action=="remove"){RemoveWord((string)msg["id"]);Sync();Render();}
  if(action!="level"&&action!="edit"&&action!="regenerate"&&action!="freeze")return;
  string id=msg["id"];var old=entries.FirstOrDefault(x=>x.Key==id);
  if(old==null||pending.Contains(id))return;
  if(action=="level"){
   var p=Find(id);UpdateProfile(id,new Profile{Level=Math.Max(0,Math.Min(2,(int)msg["level"])),Count=p.Count,Time=p.Time});
  }else if(action=="freeze")Freeze(old.Term,Kind(old.Term,old.Value),old);
  else{
   string kind=msg["kind"],note=msg["note"];if(!Valid(kind))return;
   if(Key(old.Term,kind)!=old.Key&&Saved(Key(old.Term,kind)))throw new ApplicationException("目标分类已有同名词条。");
   if(action=="regenerate")Freeze(old.Term,kind,old,note);
   else{
    string body=((string)msg["value"]).Trim();
    if(body.Length==0)throw new ApplicationException("释义不能为空");
    Commit(old.Term,"@"+kind+"\n"+body,old,note);
   }
  }
  Sync();Render();
 }
 static bool Valid(string k){return k=="word"||k=="phrase"||k=="sentence";}
 CancellationTokenSource flight;
 string flightKey;
 int generation;
 void StopFlight(){
  generation++;
  if(flight!=null){flight.Cancel();flight=null;flightKey=null;}
 }
}

