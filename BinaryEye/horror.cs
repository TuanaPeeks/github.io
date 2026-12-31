using System;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class Eye {
 bool afterCurse;
 double dropAt=-100,whisperAt=15;
 int whisperIndex;
 readonly string[] whispers={
 T("BINARY EYE // Protokol s\u0131f\u0131r. Test ba\u015fl\u0131yor.","BINARY EYE // Protocol zero. Test begins."),
 T("Bir s\u0131f\u0131r kayboldu. Ne \u015fahane bir ar\u0131za.","A zero vanished. What a splendid malfunction."),
 T("Karanl\u0131k mod: aktif. Sistem pek ne\u015feli de\u011fil.","Dark mode: active. The system is not amused."),
 T("Hata kodu 0101: s\u0131radaki tur bekleniyor.","Error code 0101: awaiting the next round."),
 T("\u0130mle\xe7 hareketi alg\u0131land\u0131. Sim\xfclasyon devam ediyor.","Cursor motion detected. Simulation continues."),
 T("Kronometreyle yar\u0131\u015fmak... ilgin\xe7 bir se\xe7im.","Racing the stopwatch... an interesting choice."),
 T("Sistem sakin. \u015eimdilik.","System calm. For now."),
 T("Protokol sessiz. Bir sonraki test haz\u0131rlan\u0131yor.","Protocol silent. Preparing the next test."),
 T("01 // Sinyal karars\u0131z. Desen yeniden \xe7iziliyor.","01 // Signal unstable. Redrawing the pattern.")};
 void Whisper(double t){
  if(!brain.Checked||t<whisperAt||dir!=0||t<until||next-t<5)return;
  if(Angry())React(T("SİNYAL KESİLDİ. Bir sonraki sınava hazırlan.","SIGNAL LOST. Prepare for the next trial."),Tone.Shout);
  else if(mood==4)Say(T("Bir tur daha. Bu defa ritmi yakala.","One more round. Find the rhythm this time."),4);
  else Say(whispers[whisperIndex++%whispers.Length],4);
  whisperAt=t+Math.Max(16,27-skill*2)+random.Next(8);
 }
 void Curse(){
  afterCurse=true;
  React(shouts[shoutIndex++%shouts.Length],Tone.Shout);
 }
 void Drop(Graphics g,double t,float px,float py,float k){
  double age=t-dropAt;
  if(age<0||age>=3.6)return;
  float length=k*(6+118*Ease(age/2.45));
  int alpha=(int)(248*(1-Ease((age-2.5)/1.1)));
  float unit=Math.Max(.78f,k*1.16f);
  float step=unit*8;
  int rows=(int)(length/step);
  using(var crimson=new SolidBrush(Color.FromArgb(alpha,255,16,38)))
  using(var scarlet=new SolidBrush(Color.FromArgb(alpha,196,0,15))){
   for(int row=0;row<=rows;row++){
    float y=py+length-(rows-row)*step;
    float x=px+3*k*(float)Math.Sin((y-py)*.057);
    int width=row==rows&&k>.25f?1:0;
    for(int col=-width;col<=width;col++){
     int digit=(row+col+(int)(age*6))&1;
     for(int j=0;j<7;j++)for(int i=0;i<5;i++)
      if((digits[digit,j]&(16>>i))!=0)
       g.FillRectangle(col==0?crimson:scarlet,x+(col*6+i-2)*unit,y+j*unit,unit+.1f,unit+.1f);
    }
   }
  }
 }
}
