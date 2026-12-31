using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
partial class Eye {
 static readonly string languagePath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BinaryEye","language-v1.txt");
 static bool english=ReadLanguage();
 static bool ReadLanguage(){try{return File.ReadAllText(languagePath).Trim()=="en";}catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}}
 static string T(string tr,string en){return english?en:tr;}
 static bool SaveLanguage(bool en){
  string tmp=languagePath+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{
   Directory.CreateDirectory(Path.GetDirectoryName(languagePath));
   File.WriteAllText(tmp,en?"en":"tr");
   if(File.Exists(languagePath))File.Replace(tmp,languagePath,null);else File.Move(tmp,languagePath);
   return true;
  }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
  finally{try{File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}}
 }
 void SetupLanguage(){
  var button=Btn(T("Dil / Language","Language / Dil"),342,162,delegate{ShowLanguage();});
  button.Top=628;
 }
 void ShowLanguage(){
  using(var f=new Form{Text=T("Dil","Language"),StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(360,200),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,BackColor=bg,ForeColor=Color.White,Font=Font}){
   var title=new Label{Text="Dil / Language",ForeColor=ink,Font=new Font("Segoe UI",15,FontStyle.Bold),Bounds=new Rectangle(18,14,324,32)};
   var tr=new RadioButton{Text="Türkçe",Checked=!english,Bounds=new Rectangle(22,57,145,32)};
   var en=new RadioButton{Text="English",Checked=english,Bounds=new Rectangle(185,57,150,32)};
   var note=new Label{Text=T("Dil, uygulama yeniden açılınca değişir.","The language changes the next time the app opens."),Bounds=new Rectangle(18,97,324,47),ForeColor=Color.LightGray};
   var save=new Button{Text=T("Kaydet","Save"),DialogResult=DialogResult.OK,Bounds=new Rectangle(174,151,166,36),BackColor=Color.FromArgb(62,24,30),FlatStyle=FlatStyle.Flat};
   var cancel=new Button{Text=T("Vazgeç","Cancel"),DialogResult=DialogResult.Cancel,Bounds=new Rectangle(18,151,145,36),BackColor=Color.FromArgb(62,24,30),FlatStyle=FlatStyle.Flat};
   f.Controls.AddRange(new Control[]{title,tr,en,note,save,cancel});f.AcceptButton=save;f.CancelButton=cancel;
   if(f.ShowDialog(this)==DialogResult.OK){
    if(SaveLanguage(en.Checked))MessageBox.Show(T("Dil kaydedildi. Değişiklik için uygulamayı kapatıp yeniden aç.","Language saved. Close and reopen the app to apply."),"Binary Eye");
    else MessageBox.Show(T("Dil kaydedilemedi.","Could not save language."),"Binary Eye");
   }
  }
 }
}
