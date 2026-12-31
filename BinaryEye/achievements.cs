using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
partial class Eye {
 bool videoAchievement,skinAchievement;
 Button achievementsButton;
 string AchievementPath {get{return Path.Combine(Path.GetDirectoryName(statePath),"achievements-v1.txt");}}
 void SetupAchievements(){
  try{
   if(File.Exists(AchievementPath)){
    foreach(string entry in File.ReadAllLines(AchievementPath)){
     if(entry=="video")videoAchievement=true;
     if(entry=="skin")skinAchievement=true;
    }
   }
  }catch(IOException){}catch(UnauthorizedAccessException){}
  achievementsButton=Btn(T("Başarılar","Achievements"),16,314,delegate{ShowAchievements();});
  achievementsButton.Top=628;UpdateAchievementCount();
 }
 void UpdateAchievementCount(){
  if(achievementsButton!=null)achievementsButton.Text=T("Başarılar   ","Achievements   ")+((videoAchievement?1:0)+(skinAchievement?1:0))+" / 2";
 }
 bool UnlockAchievement(string key){
  if(key!="video"&&key!="skin")return false;
  if(key=="video"?videoAchievement:skinAchievement)return false;
  bool video=videoAchievement||key=="video",skin=skinAchievement||key=="skin";
  string path=AchievementPath,tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   File.WriteAllText(tmp,(video?"video\r\n":"")+(skin?"skin\r\n":""));
   if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
  }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
  finally{try{File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}}
  videoAchievement=video;skinAchievement=skin;UpdateAchievementCount();
  if(tray!=null)tray.ShowBalloonTip(4000,T("Başarım açıldı!","Achievement unlocked!"),key=="video"?"İ was machine.":"New Skin!",ToolTipIcon.Info);
  return true;
 }
 void ShowAchievements(){
  using(var f=new Form{Text=T("Binary Eye V1.6 • Başarılar","Binary Eye V1.6 • Achievements"),StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(440,258),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,BackColor=bg,ForeColor=Color.White,Font=Font}){
   f.Controls.Add(new Label{Text=T("BAŞARILAR   ","ACHIEVEMENTS   ")+((videoAchievement?1:0)+(skinAchievement?1:0))+" / 2",ForeColor=ink,Font=new Font("Segoe UI",15,FontStyle.Bold),Bounds=new Rectangle(18,16,404,38)});
   AchievementRow(f,63,"İ was machine.",T("Üç göz tıklamasından sonra videoyu başlat.","Start the video after three eye clicks."),videoAchievement);
   AchievementRow(f,152,"New Skin!",T("Göz görünümünü değiştir.","Change the eye skin."),skinAchievement);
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
