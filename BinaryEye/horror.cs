using System;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class Eye {
 bool afterCurse;
 double dropAt=-100,whisperAt=15;
 int whisperIndex;
 readonly string[] whispers={T("Seni görüyorum. Yalnız değilsin!","I see you. You are not alone!"),T("Ben kırpınca öteki göz açılıyor.","When I blink, the other eye opens."),T("Ekran kararınca sıra bana geliyor.","When the screen goes dark, it's my turn."),T("O sıfırların biri az önce kıpırdadı.","One of those zeros just moved."),T("İmlecin durdu. Gölgesi hâlâ yürüyor.","Your cursor stopped. Its shadow is still moving."),
 T("Sıfırlar yer değiştiriyor. Deseni bul.","The zeros are changing places. Find the pattern."),
 T("Bu tur sessiz olacak. Hazır mısın?","This round will be silent. Ready?"),
 T("Karanlıkta bir hata kodu yanıp sönüyor.","An error code blinks in the dark."),
 T("Sistem: beklenmeyen bir sinyal algılandı.","System: unexpected signal detected.")};
 void Whisper(double t){
  if(!brain.Checked||t<whisperAt||dir!=0||t<until||next-t<5)return;
  if(Angry())React(T("SİNYAL KESİLDİ. Bir sonraki sınava hazırlan.","SIGNAL LOST. Prepare for the next trial."),Tone.Shout);
  else if(mood==4)Say(T("Bir tur daha. Bu defa ritmi yakala.","One more round. Find the rhythm this time."),4);
  else Say(whispers[whisperIndex++%whispers.Length],4);
  whisperAt=t+Math.Max(20,38-skill*3)+random.Next(12);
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
