using System;
partial class Eye {
 int streak,laughIndex,shoutIndex,lastSecond;
 double reactionStart,nextTaunt,nextShout;
 enum Tone { Plain, Laugh, Shout }
 Tone tone;
 readonly string[] laughs={T("Ha ha! İmleç bile senden hızlı.","Ha ha! Even the cursor is faster."),T("Heh… O hamleyi kedi de yapar.","Heh… Even the cat can do that move."),T("Ha ha! Yönler de mi karıştı?","Ha ha! Mixed up your directions?"),T("Heh heh… Dokuz saniye yetmedi mi?","Heh heh… Nine seconds weren't enough?")};
 readonly string[] shouts={T("HASSİKTİR! YİNE Mİ?!","DAMN IT! AGAIN?!"),T("LANET OLSUN! TEKRAR!","DAMN IT! AGAIN!"),T("SİKTİR! HATA YAP ARTIK!","COME ON! MAKE A MISTAKE ALREADY!")};
 void React(string text,Tone kind){
  Say(text,3.4);tone=kind;reactionStart=clock.Elapsed.TotalSeconds;
 }
 void Success(){
  misses=0;
  if(brain.Checked)LearnTrial(true);
  if(!brain.Checked){Say(T("Tamamlandı.","Completed."),2);return;}
  double t=clock.Elapsed.TotalSeconds;
  streak=Math.Min(2,streak+1);
  if((streak==2||tease)&&t>=nextShout){
   nextShout=t+Math.Max(50,90-skill*6);streak=0;Feel(2);
   Curse();return;
  }
  SaveBrain();
  Say(Angry()?T("Hıh. Bir açık bulacağım.","Hmph. I'll find a weakness."):tease?T("Numaramı çözdün.","You figured out my trick."):T("Hatasız. Şimdilik.","Flawless. For now."),2.6);
 }
 void Miss(){
  if(!brain.Checked){Say(T("Süre doldu.","Time is up."),2);return;}
  LearnTrial(false);streak=0;misses=Math.Min(99999,misses+1);
  double t=clock.Elapsed.TotalSeconds;
  if(misses%2==1&&t>=nextTaunt){
   nextTaunt=t+Math.Max(22,42-skill*3);Feel(4);
   React(laughs[laughIndex++%laughs.Length],Tone.Laugh);
  }else{
   SaveBrain();Say(misses%2==0?T("Süre doldu. Baştan.","Time is up. Start over."):T("Geç kaldın. Sıradaki tur.","Too late. Next round."),2.6);
  }
 }
 float ReactionOffset(double t){
  double s=t-reactionStart;
  if(t>=until||s<0||s>1.25)return 0;
  if(tone==Tone.Laugh)return (float)(-8*Math.Abs(Math.Sin(s*9))*Math.Max(0,1-s/1.25));
  return tone==Tone.Shout?(float)(5*Math.Sin(54*s)*Math.Max(0,1-s*2)):0;
 }
 float DisciplineLid(){
  double t=clock.Elapsed.TotalSeconds;
  float lid=1;
  if(brain!=null&&brain.Checked){
   if(dir!=0)lid-=.24f*Ease((t-deadline+3)/3);
   if(t<until&&tone==Tone.Laugh)lid-=(float)(.23*Math.Abs(Math.Sin((t-reactionStart)*9)));
   if(t<until&&tone==Tone.Shout)lid+=.48f*(1-Ease((t-reactionStart)/.75));
  }
  return lid;
 }
 void ResetReactions(){afterCurse=false;dropAt=-100;whisperAt=clock.Elapsed.TotalSeconds+15;streak=0;nextShout=nextTaunt=0;tone=Tone.Plain;}
}

