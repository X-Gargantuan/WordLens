using System;
using System.Linq;
partial class WordLens {
 static bool PromptTests(){
  foreach(bool en in new[]{true,false})foreach(bool literal in new[]{true,false}){
   foreach(var k in new[]{"sentence","phrase","word","multi","zh"}){
    string p=Instructions(k,false,en,literal);
    if(p.Contains("@related")||!Payload("test",false,en,k,literal).Contains("deepseek-flash"))return false;
    if(k=="sentence"||k=="multi"){
     if(p.Contains("用更简单的英文")==literal)return false;
    }
    if(k=="word"||k=="phrase"||k=="multi"){
     if(p.Contains("第二列只填 -")!=en)return false;
     var row=p.Split('\n').First(x=>x.StartsWith("格式示例"));
     if(row.Split('|').Length!=4)return false;
    }
   }
   foreach(var k in new[]{"sentence","phrase","word"}){
    var p=Instructions(k,true,en,literal);
    if(p.Contains("@related")!=(k!="word")||p!=Instructions(k,true,false,true))return false;
   }
  }
  return Canonical("figured","word","/test/\n@context:figure out\nphr. v.|弄懂|To understand something.|I figured it out.\n@lemma:figure")=="figure";
 }
}
