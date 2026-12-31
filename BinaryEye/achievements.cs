using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
partial class Eye {
 bool videoAchievement,skinAchievement,robotAchievement;
 Button achievementsButton;
 string AchievementPath {get{return Path.Combine(Path.GetDirectoryName(statePath),"achievements-v1.txt");}}
 void SetupAchievements(){
  try{
   if(File.Exists(AchievementPath)){
    foreach(string entry in File.ReadAllLines(AchievementPath)){
     if(entry=="video")videoAchievement=true;
     if(entry=="skin")skinAchievement=true;
     if(entry=="robot")robotAchievement=true;
    }
   }
  }catch(IOException){}catch(UnauthorizedAccessException){}
  achievementsButton=Btn(T("Başarılar","Achievements"),16,314,delegate{ShowAchievements();});
  achievementsButton.Top=628;UpdateAchievementCount();
 }
 void UpdateAchievementCount(){
  if(achievementsButton!=null)achievementsButton.Text=T("Başarılar   ","Achievements   ")+((videoAchievement?1:0)+(skinAchievement?1:0)+(robotAchievement?1:0))+" / 3";
 }
 bool UnlockAchievement(string key){
  if(key!="video"&&key!="skin"&&key!="robot")return false;
  if(key=="video"?videoAchievement:key=="skin"?skinAchievement:robotAchievement)return false;
  bool video=videoAchievement||key=="video",skin=skinAchievement||key=="skin",robot=robotAchievement||key=="robot";
  string path=AchievementPath,tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   File.WriteAllText(tmp,(video?"video\r\n":"")+(skin?"skin\r\n":"")+(robot?"robot\r\n":""));
   if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
  }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
  finally{try{File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}}
  videoAchievement=video;skinAchievement=skin;robotAchievement=robot;UpdateAchievementCount();
  if(tray!=null)tray.ShowBalloonTip(4000,T("Başarım açıldı!","Achievement unlocked!"),key=="video"?"İ was machine.":key=="skin"?"New Skin!":"Robot",ToolTipIcon.Info);
  return true;
 }
 void ShowAchievements(){
  using(var f=new Form{Text=T("Binary Eye V1.5 • Başarılar","Binary Eye V1.5 • Achievements"),StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(440,397),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,BackColor=bg,ForeColor=Color.White,Font=Font}){
   f.Controls.Add(new Label{Text=T("BAŞARILAR   ","ACHIEVEMENTS   ")+((videoAchievement?1:0)+(skinAchievement?1:0)+(robotAchievement?1:0))+" / 3",ForeColor=ink,Font=new Font("Segoe UI",15,FontStyle.Bold),Bounds=new Rectangle(18,16,404,38)});
   AchievementRow(f,63,"İ was machine.",T("Üç göz tıklamasından sonra videoyu başlat.","Start the video after three eye clicks."),videoAchievement);
   AchievementRow(f,152,"New Skin!",T("Göz görünümünü değiştir.","Change the eye skin."),skinAchievement);
   AchievementRow(f,241,"Robot",T("Göz bebeğine tıkla ve Robot videosunu başlat.","Click the pupil to open the Robot video on YouTube."),robotAchievement);
   var play=new Button{Text=T("Robot videosunu dene","Open Robot video on YouTube"),Bounds=new Rectangle(18,330,404,42),BackColor=Color.FromArgb(62,24,30),ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
   play.Click+=delegate{f.Close();QueueRobot();};f.Controls.Add(play);
   f.ShowDialog(this);
  }
 }
 void AchievementRow(Form f,int y,string title,string description,bool unlocked){
  var row=new Panel{Bounds=new Rectangle(18,y,404,81),BackColor=Color.FromArgb(37,17,22)};
  row.Controls.Add(new Label{Text=title,ForeColor=unlocked?Color.FromArgb(130,239,160):Color.LightGray,Font=new Font("Segoe UI",12,FontStyle.Bold),Bounds=new Rectangle(12,8,250,26)});
  row.Controls.Add(new Label{Text=unlocked?T("AÇILDI","UNLOCKED"):T("KİLİTLİ","LOCKED"),ForeColor=unlocked?Color.LightGreen:Color.Silver,TextAlign=ContentAlignment.MiddleRight,Bounds=new Rectangle(279,8,112,26)});
  row.Controls.Add(new Label{Text=description,ForeColor=Color.LightGray,Bounds=new Rectangle(12,40,380,34)});
  f.Controls.Add(row);
 }
}
