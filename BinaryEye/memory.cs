using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
partial class Eye {
 readonly string statePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BinaryEye","brain-v1.txt");
 bool saveFailed;string lastData;
 double savedAt;
 void ShowMood(){
  string s=brain.Checked?names[mood]:T("Kapalı","Off");
  if(Angry()){
   int rem=(int)Math.Ceiling(calm-clock.Elapsed.TotalSeconds);
   s+="  "+(rem/60)+":"+(rem%60).ToString("00");
  }
  if(saveFailed)s=T("Kayıt hatası","Save error");
  if(feeling.Text!=s)feeling.Text=s;
  feeling.ForeColor=ink;
 }
 void InitBrain(){
  try{
   if(File.Exists(statePath)&&new FileInfo(statePath).Length<=100){
    string[] fields=File.ReadAllText(statePath).Trim().Split('|');
    int n,secs,m,r,petCount=0;
    if((fields.Length==5||(fields.Length==6&&int.TryParse(fields[5],out petCount)&&petCount>=0&&petCount<=999999))&&fields[0]=="1"&&int.TryParse(fields[1],out n)&&n>=0&&n<=4&&
       int.TryParse(fields[2],out secs)&&secs>=0&&secs<=(n==2?180:12)&&
       int.TryParse(fields[3],out m)&&m>=0&&m<=99999&&int.TryParse(fields[4],out r)&&r>=0&&r<=99999){
     brain.Checked=true;mood=secs>0?n:0;calm=clock.Elapsed.TotalSeconds+secs;misses=m;regular=r;pets=petCount;
    }
   }
  }catch(IOException){saveFailed=true;}catch(UnauthorizedAccessException){saveFailed=true;}
  LoadSkill();
  brain.CheckedChanged+=delegate{
   skill=0;skillProgress=0;SaveSkill();
   pets=misses=turns=regular=vx=mood=0;calm=cool=prevTime=0;tease=false;ResetReactions();
   dir=0;until=0;next=clock.Elapsed.TotalSeconds+5;SaveBrain();ShowMood();
  };
  ShowMood();if(brain.Checked)SaveBrain();
 }
 void SaveBrain(){
  if(brain==null)return;
  savedAt=clock.Elapsed.TotalSeconds;
  int rem=(int)Math.Ceiling(Math.Max(0,calm-savedAt));
  string data=brain.Checked?"1|"+(rem>0?mood:0)+"|"+rem+"|"+Math.Min(99999,misses)+"|"+regular+"|"+pets:"0|0|0|0|0|0";
  try{
   if(data==lastData&&!saveFailed&&File.Exists(statePath))return;if(brain.Checked||File.Exists(statePath)){
    Directory.CreateDirectory(Path.GetDirectoryName(statePath));
    string tmp=statePath+".new";
    File.WriteAllText(tmp,data,Encoding.ASCII);
    if(File.Exists(statePath))File.Replace(tmp,statePath,null);else File.Move(tmp,statePath);
   }
   saveFailed=false;lastData=data;
  }catch(IOException){saveFailed=true;}catch(UnauthorizedAccessException){saveFailed=true;}
  ShowMood();
 }
 void BrainTick(){
  if(!brain.Checked||paused)return;
  double now=clock.Elapsed.TotalSeconds;
  if(mood!=0&&now>=calm)Feel(0);
  if(now-savedAt>=5)SaveBrain();
  ShowMood();
 }
}


