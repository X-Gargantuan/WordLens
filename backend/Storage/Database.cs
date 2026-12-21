using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
partial class WordLens {
 sealed class Database:IDisposable {
  IntPtr db;
  [DllImport("winsqlite3.dll",CharSet=CharSet.Unicode,ExactSpelling=true)] static extern int sqlite3_open16(string file,out IntPtr db);
  [DllImport("winsqlite3.dll")] static extern int sqlite3_close(IntPtr db);
  [DllImport("winsqlite3.dll",CharSet=CharSet.Unicode,ExactSpelling=true)] static extern int sqlite3_prepare16_v2(IntPtr db,string sql,int bytes,out IntPtr st,IntPtr tail);
  [DllImport("winsqlite3.dll",CharSet=CharSet.Unicode,ExactSpelling=true)] static extern int sqlite3_bind_text16(IntPtr st,int i,string value,int len,IntPtr copy);
  [DllImport("winsqlite3.dll")] static extern int sqlite3_step(IntPtr st);
  [DllImport("winsqlite3.dll")] static extern IntPtr sqlite3_column_text16(IntPtr st,int col);
  [DllImport("winsqlite3.dll")] static extern int sqlite3_finalize(IntPtr st);
  [DllImport("winsqlite3.dll")] static extern IntPtr sqlite3_errmsg16(IntPtr db);
  void Check(int result){if(result!=0)throw new IOException(Marshal.PtrToStringUni(sqlite3_errmsg16(db)));}
  public Database(string path){
   Check(sqlite3_open16(path,out db));
   Run("PRAGMA busy_timeout=4000");Run("PRAGMA foreign_keys=ON");Run("PRAGMA secure_delete=ON");
   Run("CREATE TABLE IF NOT EXISTS entries(id TEXT PRIMARY KEY,data TEXT NOT NULL)");
   Run("CREATE TABLE IF NOT EXISTS profiles(id TEXT PRIMARY KEY REFERENCES entries(id) ON DELETE CASCADE,data TEXT NOT NULL)");
   Run("CREATE TABLE IF NOT EXISTS metadata(id TEXT PRIMARY KEY,data TEXT NOT NULL)");
  }
  public List<string> Run(string sql,params string[] args){
   IntPtr st;Check(sqlite3_prepare16_v2(db,sql,-1,out st,IntPtr.Zero));
   var result=new List<string>();
   try{
    for(int i=0;i<args.Length;i++)Check(sqlite3_bind_text16(st,i+1,args[i],-1,new IntPtr(-1)));
    int rc;while((rc=sqlite3_step(st))==100)result.Add(Marshal.PtrToStringUni(sqlite3_column_text16(st,0)));
    if(rc!=101)Check(rc);
    return result;
   }finally{sqlite3_finalize(st);}
  }
  public void Transaction(Action body){
   Run("BEGIN IMMEDIATE");try{body();Run("COMMIT");}catch{Run("ROLLBACK");throw;}
  }
  public void Dispose(){if(db!=IntPtr.Zero){sqlite3_close(db);db=IntPtr.Zero;}}
 }
 Database db;
 void SaveUsage(){db.Run("INSERT OR REPLACE INTO metadata VALUES('usage',?)",json.Serialize(usage));}
 void WriteEntry(Entry e,Profile p){
  db.Run("INSERT INTO entries VALUES(?,?)",e.Key,json.Serialize(e));
  db.Run("INSERT INTO profiles VALUES(?,?)",e.Key,json.Serialize(p));
 }
 void UpdateProfile(string id,Profile p){
  db.Run("UPDATE profiles SET data=? WHERE id=?",json.Serialize(p),id);stats[id]=p;
 }
 void Reload(){
  entries=db.Run("SELECT data FROM entries ORDER BY rowid DESC").Select(x=>json.Deserialize<Entry>(x)).ToList();
  stats.Clear();
  foreach(var x in entries)stats[x.Key]=json.Deserialize<Profile>(db.Run("SELECT data FROM profiles WHERE id=?",x.Key).Single());
  usage=json.Deserialize<Usage>(db.Run("SELECT data FROM metadata WHERE id='usage'").Single());
 }
 void OpenData(){
  db=new Database(Path.Combine(folder,"wordlens.sqlite"));
  if(db.Run("SELECT data FROM metadata WHERE id='version'").Count==0){
   string backup=Path.Combine(folder,"backups","legacy-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
   Directory.CreateDirectory(backup);
   foreach(string file in new[]{library,book,pref,metrics,preferences,secret+".limit"})if(File.Exists(file))File.Copy(file,Path.Combine(backup,Path.GetFileName(file)));
   foreach(string sub in new[]{"counts","queries"}){
    string path=Path.Combine(folder,sub);if(!Directory.Exists(path))continue;
    Directory.CreateDirectory(Path.Combine(backup,sub));
    foreach(var file in Directory.GetFiles(path,"*.json"))File.Copy(file,Path.Combine(backup,sub,Path.GetFileName(file)));
   }
   LoadEntries();
   if(File.Exists(metrics))usage=json.Deserialize<Usage>(File.ReadAllText(metrics));
   var seen=new HashSet<string>();var prior=new HashSet<string>();
   db.Transaction(delegate{
    foreach(var x in entries.GroupBy(y=>Key(y.Term,Kind(y.Term,y.Value))).Select(g=>g.First()).Reverse()){
     string old=Legacy(x.Term);
     bool ownsProfile=prior.Add(old);
     x.Key=Key(x.Term,Kind(x.Term,x.Value));
     if(!seen.Add(x.Key))throw new InvalidDataException("Duplicate identity");
     var p=new Profile{Count=x.Initial,Time=x.SavedAt};
     string file=CountPath(x.Term);
     if(!File.Exists(file)&&!x.Frozen)file=StatsPath(x.Term);
     if(ownsProfile&&File.Exists(file)){
      p=json.Deserialize<Profile>(File.ReadAllText(file));
      if(p.Time==0)p.Time=(File.GetLastWriteTimeUtc(file).Ticks-621355968000000000L)/10000;
     }
     WriteEntry(x,p);
    }
    SaveUsage();
    if(db.Run("SELECT count(*) FROM entries").Single()!=seen.Count.ToString()||db.Run("PRAGMA foreign_key_check").Count!=0)throw new IOException("迁移校验失败");
    db.Run("INSERT INTO metadata VALUES('version','1')");
   });
  }
  Reload();
 }
}

