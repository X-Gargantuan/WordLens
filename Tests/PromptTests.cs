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
  var reply="{\"kind\":\"word\",\"contextEn\":\"A flow of water.\",\"contextZh\":\"水流\",\"senses\":[[\"n.\",\"流动\",\"A steady movement.\",\"The current was strong.\"]]}";
  if(SceneResult(reply,false)!="@word\n@context:|水流|A flow of water.\nn.|流动|A steady movement.|The current was strong.")return false;
  if(SceneResult(reply,true)!="@word\n@context:|-|A flow of water.\nn.|-|A steady movement.|The current was strong.")return false;
  if(SceneResult("{\"kind\":\"sentence\",\"translation\":\"我放弃了。\"}",false)!="@sentence\n我放弃了。")return false;
  const string one="{\"selection\":\"art\",\"before\":\"The \",\"after\":\" exhibit starts here.\"}";
  const string manager="{\"kind\":\"word\",\"contextEn\":\"A team leader.\",\"senses\":[[\"n.\",\"A person in charge.\",\"Call the manager.\"],[\"n.\",\"-\",\"An agent.\",\"Meet my manager.\"]]}";
  var result=SceneResult(manager,true);
  if(!result.Contains("n.|-|A person in charge.|Call the manager.")||!result.Contains("n.|-|An agent.|Meet my manager."))return false;
  if(!SceneResult(manager.Replace("word","phrase"),true).StartsWith("@phrase"))return false;
  try{SceneResult(manager.Replace("A person in charge.","-").Replace("An agent.",""),true);return false;}catch(FormatException){}
  if(FocusScene(one)!=one)return false;
  if(!FocusScene("{\"selection\":\"book\",\"before\":\"Book a room and read a \",\"after\":\".\"}").Contains("[…] a room and read a 【book】."))return false;
  if(!FocusScene("{\"selection\":\"book\",\"before\":\"Please \",\"after\":\" a room and read a book.\"}").Contains("Please 【book】 a room and read a […]."))return false;
  if(!FocusScene("{\"selection\":\"pick up\",\"before\":\"Pick up speed and \",\"after\":\" milk, then pick up Tom.\"}").Contains("[…] speed and 【pick up】 milk, then […] Tom."))return false;
  return Canonical("figured","word","/test/\n@context:figure out\nphr. v.|弄懂|To understand something.|I figured it out.\n@lemma:figure")=="figure";
 }
}
