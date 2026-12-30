using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using P=System.IntPtr;
partial class Eye {
 static Color bg=Color.FromArgb(18,8,11),ink=Color.FromArgb(255,107,112);
 static readonly string consentPath=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BinaryEye","consent-v1.txt");
 static bool Accepted(string path){
  try{return System.IO.File.ReadAllText(path)=="accepted-v1";}catch{return false;}
 }
 static bool SaveConsent(string path){
  try{System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));System.IO.File.WriteAllText(path,"accepted-v1");return Accepted(path);}catch{return false;}
 }
 static void ForgetConsent(){
  try{System.IO.File.Delete(consentPath);MessageBox.Show("Sonraki açılışta yeniden onay istenecek.","Binary Eye");}
  catch{MessageBox.Show("Onay kaydı silinemedi.","Binary Eye");}
 }
 static bool Consent(){
  if(Accepted(consentPath))return true;
  using(var f=new Form{Text="Binary Eye   /   V1",BackColor=bg,ForeColor=Color.White,Font=new Font("Segoe UI",10),StartPosition=FormStartPosition.CenterScreen,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,ClientSize=new Size(488,312),Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath)}){
   var title=new Label{Text="BINARY EYE",Font=new Font("Segoe UI",18,FontStyle.Bold),ForeColor=ink,Bounds=new Rectangle(24,18,420,44)};
   var label=new Label{Text="Bu uygulama sizin hareketlerinize göre davranıyor. Kabul ediyor musunuz? Kabul yazarsanız onayınız bu bilgisayarda hatırlanır.",Bounds=new Rectangle(26,71,432,62)};
   var desc=new Label{Text="Beyin izni açıkken duygu ve sayaçlar yerel kaydedilir. Hareketler ve görüşmeler kaydedilmez. Güncelle düğmesi yeni sürümü indirir ve uygulamayı yeniden başlatır.",ForeColor=Color.LightGray,Bounds=new Rectangle(26,133,440,70)};
   var input=new TextBox{Bounds=new Rectangle(28,205,432,30),MaxLength=24};
   var ok=new Button{Text="Devam et",Enabled=false,BackColor=ink,ForeColor=bg,FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(322,251,138,38),DialogResult=DialogResult.OK};
   var cancel=new Button{Text="Çıkış",FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(28,251,110,38),DialogResult=DialogResult.Cancel};
   input.TextChanged+=delegate{ok.Enabled=input.Text.Trim()=="Kabul";};
   f.Controls.AddRange(new Control[]{title,label,desc,input,ok,cancel});f.AcceptButton=ok;f.CancelButton=cancel;f.ActiveControl=input;
   if(f.ShowDialog()!=DialogResult.OK||input.Text.Trim()!="Kabul")return false;
   if(!SaveConsent(consentPath))MessageBox.Show("Onay kaydedilemedi. Sonraki açılışta tekrar sorulacak.","Binary Eye");
   return true;
  }
 }
 CheckBox brain,permit;
 int mood,misses,turns;
 double calm,prevTime,cool;
 Point previous;
 int vx;
 Label feeling,notice;
 string[] names={"Sakin","Mutlu","Sinirli","Üzgün","Tripte"};
 float Lid(){int mood=Expression();return DisciplineLid()*(mood==1?.91f:mood==2?.59f:mood==3?.74f:mood==4?.52f:1f);}
 Color Accent(){return ink;}
 bool Angry(){return brain.Checked&&mood==2&&clock.Elapsed.TotalSeconds<calm;}
 void Feel(int n){
  if(n!=0&&!brain.Checked)return;
  double now=clock.Elapsed.TotalSeconds;
  if(Angry()&&n!=2){SaveBrain();return;}
  double seconds=n==2?(Angry()?Math.Min(180,Math.Max(90,calm-now+30)):90):(n==0?0:12);
  mood=n;calm=now+seconds;
  ShowMood();SaveBrain();
 }
 void Think(Point p,double t){
  if(!brain.Checked)return;
  if(t>=calm&&mood!=0)Feel(0);
  if(t-prevTime<.09)return;
  if(t-prevTime>1){turns=0;vx=0;}
  int dx=p.X-previous.X;previous=p;prevTime=t;
  if(Math.Abs(dx)>bounds.Width*.045){
   if(Math.Sign(dx)!=vx)turns++;
   vx=Math.Sign(dx);
  }else turns=Math.Max(0,turns-1);
  if(turns>=4&&t>cool&&t>until&&dir==0){
   turns=0;cool=t+30;Feel(2);Say("SAVRULMA. KONTROLÜ KORU!",3);
  }
 }
 void Setup(){
  brain=new CheckBox{Text="Beyin izni   •   Otomatik kaydet",Bounds=new Rectangle(16,479,322,30),ForeColor=ink};
  feeling=new Label{Bounds=new Rectangle(340,485,164,24),TextAlign=ContentAlignment.TopRight};
  InitBrain();
  permit=new CheckBox{Text="Aktif pencereyi kapatmak için ara sıra izin iste",Bounds=new Rectangle(16,514,490,28),ForeColor=ink};
  notice=new Label{Bounds=new Rectangle(18,549,321,68),ForeColor=Color.LightGray};
  permit.CheckedChanged+=delegate{ResetAsk();};
  ResetAsk();Controls.AddRange(new Control[]{brain,feeling,permit,notice});
  guard=new Timer{Interval=250};guard.Tick+=Guard;guard.Start();
 }
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(P h,out uint pid);
 [DllImport("user32.dll")]static extern bool PostMessage(P h,uint msg,P w,P l);
 [DllImport("user32.dll")]static extern bool IsWindowEnabled(P h);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetWindowText(P h,System.Text.StringBuilder text,int n);
 class Target {
  public P handle;
  public uint pid;
  public string title;
 }
 Target selected,waiting;
 double left,timeout;
 Timer guard;
 Form warning;
 Label countdown;
 readonly int ownPid=Process.GetCurrentProcess().Id;
 string TitleOf(P h){
  var title=new System.Text.StringBuilder(512);
  GetWindowText(h,title,title.Capacity);return title.ToString();
 }
 Target Active(P h){
  if(h==Z||!IsWindowVisible(h)||!IsWindowEnabled(h)||GetWindow(h,4)!=Z||(GetWindowLong(h,-20)&128)!=0||Class(h)=="#32770")return null;
  uint pid;GetWindowThreadProcessId(h,out pid);
  if(pid==0||pid==ownPid)return null;
  string title=TitleOf(h);if(title.Length==0)return null;
  try{
   using(var proc=Process.GetProcessById((int)pid)){
    string name=proc.ProcessName.ToLowerInvariant();
    if(Array.IndexOf(new[]{"explorer","dwm","winlogon","taskmgr","shellexperiencehost","securityhealthsystray","systemsettings","startmenuexperiencehost","searchhost","applicationframehost","lockapp","sihost","runtimebroker","consent"},name)>=0)return null;
   }
  }catch{return null;}
  return new Target{handle=h,pid=pid,title=title};
 }
 bool Valid(Target a){
  if(a==null||!IsWindow(a.handle)||!IsWindowVisible(a.handle)||!IsWindowEnabled(a.handle))return false;
  uint pid;GetWindowThreadProcessId(a.handle,out pid);
  return pid==a.pid&&TitleOf(a.handle)==a.title;
 }
 void Dismiss(){
  selected=null;
  if(warning!=null){var f=warning;warning=null;f.Dispose();}
 }
 void ResetAsk(){
  Dismiss();left=random.Next(180,481);
  notice.Text=permit.Checked?"3–8 dakikada bir sorar. Yalnızca “Evet, kapat” seçilirse kapatma isteği gönderir.":"Kapatma soruları kapalı. Her pencere için ayrıca onay gerekir.";
 }
 void Approve(){
  var a=selected;
  if(warning==null||!permit.Checked||paused||quit||DateTime.UtcNow>=askEnd||!Valid(a)){ResetAsk();return;}
  P fg=GetForegroundWindow();
  if(fg!=warning.Handle&&fg!=a.handle){ResetAsk();return;}
  if(!PostMessage(a.handle,16,Z,Z)){ResetAsk();notice.Text="Kapatma isteği gönderilemedi.";return;}
  waiting=a;waiting.title=null;timeout=clock.Elapsed.TotalSeconds+30;ResetAsk();
  notice.Text="Pencerenin kapanması bekleniyor.";
 }
 DateTime askEnd;
 void Warn(Target a){
  selected=a;askEnd=DateTime.UtcNow.AddSeconds(15);
  warning=new Form{TopMost=true,StartPosition=FormStartPosition.CenterScreen,Text="Binary Eye  •  Bu pencereyi kapatayım mı?",BackColor=bg,ForeColor=Color.White,Font=Font,ClientSize=new Size(460,198),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false};
  countdown=new Label{Text="15 saniye içinde onaylamazsan açık kalacak.",Bounds=new Rectangle(18,92,426,40),ForeColor=ink};
  var label=new Label{Text=a.title,UseMnemonic=false,AutoEllipsis=true,Bounds=new Rectangle(18,15,423,70)};
  var cancel=new Button{Text="Hayır",FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(18,139,204,42),TabIndex=0};
  var yes=new Button{Text="Evet, kapat",FlatStyle=FlatStyle.Flat,Bounds=new Rectangle(236,139,204,42),TabIndex=1};
  cancel.Click+=delegate{ResetAsk();};yes.Click+=delegate{Approve();};
  warning.Controls.AddRange(new Control[]{countdown,label,cancel,yes});warning.CancelButton=cancel;warning.ActiveControl=cancel;
  warning.FormClosed+=delegate{warning=null;selected=null;left=random.Next(180,481);};
  warning.Show();
 }
 void Guard(object o,EventArgs e){
  if(quit)return;BrainTick();
  double t=clock.Elapsed.TotalSeconds;
  if(waiting!=null){
   if(!IsWindow(waiting.handle)){
    waiting=null;dir=0;next=t+18;
    string msg="sana odaklanmak için kapattım :)";
    Say(msg,6);notice.Text=msg;
    if(!Visible&&!watcher.Visible)tray.ShowBalloonTip(5000,"Binary Eye",msg,ToolTipIcon.Info);
   }else if(t>timeout){waiting=null;notice.Text="Pencere açık kaldı.";}
   return;
  }
  if(!permit.Checked||paused){if(warning!=null)ResetAsk();return;}
  P fg=GetForegroundWindow();
  if(warning==null){
   if((left-=.25)>0)return;
   Target a=Active(fg);
   if(a==null||GetForegroundWindow()!=fg){left=5;return;}
   Warn(a);return;
  }
  if(!Valid(selected)||(fg!=selected.handle&&fg!=warning.Handle)){ResetAsk();return;}
  double rem=(askEnd-DateTime.UtcNow).TotalSeconds;
  if(rem<=0){ResetAsk();return;}
  countdown.Text=Math.Ceiling(rem)+" saniye içinde onaylamazsan açık kalacak.";
 }
}









