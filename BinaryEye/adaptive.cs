using System;
using System.IO;
partial class Eye {
 int skill,skillProgress;
 string SkillPath {get{return Path.Combine(Path.GetDirectoryName(statePath),"brain-skill-v1.txt");}}
 int TaskSeconds(){return brain.Checked?Math.Max(6,Math.Min(12,12-skill)):9;}
 void LoadSkill(){
  if(!brain.Checked)return;
  try{
   string[] values=File.ReadAllText(SkillPath).Trim().Split('|');int a,b;
   if(values.Length==2&&int.TryParse(values[0],out a)&&int.TryParse(values[1],out b)&&a>=0&&a<=6&&b>=0&&b<=2){skill=a;skillProgress=b;}
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void SaveSkill(){
  string path=SkillPath,tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   File.WriteAllText(tmp,brain.Checked?skill+"|"+skillProgress:"0|0");
   if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
  }catch(IOException){}catch(UnauthorizedAccessException){}
  finally{try{File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}}
 }
 void LearnTrial(bool success){
  if(!brain.Checked)return;
  if(success){
   if(++skillProgress>=3){skill=Math.Min(6,skill+1);skillProgress=0;}
  }else{skill=Math.Max(0,skill-1);skillProgress=0;}
  SaveSkill();
 }
}
