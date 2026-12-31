using System;
partial class Eye {
 int streak,laughIndex,shoutIndex,lastSecond;
 double reactionStart,nextTaunt,nextShout;
 enum Tone { Plain, Laugh, Shout }
 Tone tone;
 readonly string[] laughs={T("Ha ha! Sistem bu hamleyi reddetti.","Ha ha! The system rejected that move."),T("Heh... Plan \xe7\xf6kt\xfc. Yeni tur.","Heh... Plan failed. Next round."),T("Hahaha! Kronometre galip geldi.","Hahaha! The stopwatch wins."),T("Ne dramatik bir zaman a\u015f\u0131m\u0131!","What a dramatic timeout!"),T("Bu tur hata kodlar\u0131 kutlama yap\u0131yor.","The error codes are celebrating this round."),T("Muhte\u015fem... bir sistem ar\u0131zas\u0131.","Magnificent... a system failure.")};
 readonly string[] shouts={T("HATA! D\u0130Z\u0130Y\u0130 YEN\u0130DEN BA\u015eLAT!","ERROR! RESTART THE SEQUENCE!"),T("PROTOKOL REDDED\u0130LD\u0130. YEN\u0130 TUR!","PROTOCOL REJECTED. NEXT ROUND!"),T("BEKLENMEYEN SONU\xc7! KAYIT KAPATILDI.","UNEXPECTED RESULT! LOG CLOSED.")};
 readonly string[] wins={T("Hatas\u0131z. Ne kadar s\u0131k\u0131c\u0131.","Flawless. How boring."),T("Protokol ge\xe7ildi. Bir sonraki test daha zor.","Protocol passed. The next test will be harder."),T("Hah. Bu tur sistem kaybetti.","Hah. The system lost this round."),T("Sonu\xe7: kabul edildi. Alk\u0131\u015f yok.","Result: accepted. No applause.")};
 int winIndex;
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
   nextShout=t+Math.Max(35,65-skill*4);streak=0;Feel(2);
   Curse();return;
  }
  SaveBrain();
  Say(wins[winIndex++%wins.Length],3);
 }
 void Miss(){
  if(!brain.Checked){Say(T("Süre doldu.","Time is up."),2);return;}
  LearnTrial(false);streak=0;misses=Math.Min(99999,misses+1);
  double t=clock.Elapsed.TotalSeconds;
  if(t>=nextTaunt){
   nextTaunt=t+Math.Max(18,30-skill*2);Feel(4);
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

