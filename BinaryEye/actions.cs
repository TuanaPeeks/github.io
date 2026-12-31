using System;using System.Drawing;using System.Windows.Forms;using System.Runtime.InteropServices;using P=System.IntPtr;using System.IO;

using System.Drawing.Drawing2D;

using Interlocked=System.Threading.Interlocked;
partial class Eye {
 [DllImport("user32.dll")]static extern bool GetCursorPos(out Point pt);
 [DllImport("user32.dll")]static extern short GetAsyncKeyState(int key);
 [DllImport("user32.dll")]static extern P WindowFromPoint(Point p);
 [DllImport("user32.dll")]static extern P GetAncestor(P h,int f);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetClassName(P h,System.Text.StringBuilder s,int n);
 [DllImport("kernel32.dll")]static extern P CreateWaitableTimerEx(P attr,string name,uint flags,uint access);
 [DllImport("kernel32.dll")]static extern bool SetWaitableTimer(P h,ref long start,int ms,P cb,P arg,bool wake);
 [DllImport("kernel32.dll")]static extern uint WaitForSingleObject(P h,uint ms);
 [DllImport("kernel32.dll")]static extern bool CloseHandle(P h);
 volatile bool quit,suspend;
 int queued,samples;
 long lastPos;
 double hurt=-100,next=5,until,deadline;
 int dir,startY;
 
 string caption="";
  System.Collections.Generic.Queue<double> hits=new System.Collections.Generic.Queue<double>(); string Class(P h){var s=new System.Text.StringBuilder(128);GetClassName(h,s,128);return s.ToString();}
 bool Desktop(Point p){
  if(!bounds.Contains(p))return false;
  P h=WindowFromPoint(p);
  if(wall!=null&&h==wall.Handle)return true;
  string c=Class(GetAncestor(h,2));return c=="Progman"||c=="WorkerW";
 }
 Point Latest(){
  long z=Interlocked.Read(ref lastPos);return new Point((int)z,(int)(z>>32));
 }
 void Poll(){
  P wait=CreateWaitableTimerEx(Z,null,2,0x100002);
  long due=-10000;
  bool ok=wait!=Z&&SetWaitableTimer(wait,ref due,1,Z,Z,false);
  bool down=false;
  try{
   while(!quit){
    if(suspend){System.Threading.Thread.Sleep(55);down=GetAsyncKeyState(1)<0;continue;}
    if(ok){if(WaitForSingleObject(wait,8)>0)System.Threading.Thread.Sleep(1);}else System.Threading.Thread.Sleep(1);
    Point p;if(GetCursorPos(out p)){
    samples++;
    bool press=GetAsyncKeyState(1)<0,click=press&&!down;down=press;
    long z=((long)p.Y<<32)|(uint)p.X;
    Interlocked.Exchange(ref lastPos,z);
    if(click){
     Point at=p;BeginInvoke((Action)delegate{if(!paused&&Desktop(at))Hit(at);});
    }
    }
    if(clock.ElapsedTicks>=Interlocked.Read(ref nextFrame)&&Interlocked.Exchange(ref queued,1)==0)
     {BeginInvoke((Action)delegate{try{if(!paused&&!suspend)Tick(null,EventArgs.Empty);}finally{Interlocked.Exchange(ref queued,0);}});}
   }
  }catch(InvalidOperationException){}finally{if(wait!=Z)CloseHandle(wait);}
 }
 void Say(string text,double duration){tone=Tone.Plain;caption=text;until=clock.Elapsed.TotalSeconds+duration;} void Ask(int sign){
  double t=clock.Elapsed.TotalSeconds;startY=Latest().Y;
  dir=sign;int seconds=TaskSeconds();deadline=t+seconds;next=t+Math.Max(24,36-skill*2);lastSecond=seconds;
  tease=brain.Checked&&regular>=5 && random.Next(10)==0;regular=tease?0:Math.Min(99999,regular+1);if(brain.Checked)SaveBrain();string direction=dir<0?T("YUKARI","UP"):T("AŞAĞI","DOWN"); Say((tease?T("Bir sonraki sınav: ","Next trial: "):T("Fare ","Mouse "))+direction+"  /  "+seconds+T(" saniye"," seconds"),seconds);
 }
 void ActionAt(Point p,double t){
  if(t>=movieDue){QueueVideo();return;}Think(p,t);CatTick(t);Whisper(t);if(dir!=0){
   if(t>deadline){dir=0;caption="";Miss();}
   else if((p.Y-startY)*dir>=bounds.Height*.12){
    dir=0;Success();
   }
   else if(brain.Checked&&deadline-t<=3){
    int n=Math.Max(1,(int)Math.Ceiling(deadline-t));
    if(n!=lastSecond){lastSecond=n;caption=(dir<0?T("YUKARI","UP"):T("AŞAĞI","DOWN"))+"   /   0"+n;}
   }
  }else if(t>=next&&(watcher.Visible||Desktop(p)||(Visible&&image.RectangleToScreen(image.ClientRectangle).Contains(p))))
   Ask(p.Y>bounds.Top+bounds.Height/2?-1:1);

 }
 void Hit(Point p,bool preview=false,bool? miniPupil=null){
  double t=clock.Elapsed.TotalSeconds;
  if(paused||videoOpen)return;if(OnCat(p,t)){Pet(t,true);return;}if(t-dropAt<3.6)return;
  double scale=Math.Min(bounds.Width*.373,bounds.Height*.683);
  double u=(p.X-bounds.Left-bounds.Width*.5)/scale-x*.026;
  double v=(p.Y-bounds.Top-bounds.Height*.5)/scale-y*.022-u*.024;
  if(Math.Abs(u)>1||v<-.455*(1-u*u)||v>.36*(1-u*u))return;
  // Match the rendered iris center (including the alternate skin).
  double gazeX=x,gazeY=y;
  if(mood==4)gazeX=-gazeX;
  double love=Cuddle(t);gazeX+=(.94-gazeX)*love;gazeY+=(.60-gazeY)*love;
  double a=(p.X-bounds.Left-bounds.Width*.5)/scale-gazeX*.506;
  double b=(p.Y-bounds.Top-bounds.Height*.5)/scale-gazeY*(gojo?.192:.229)+(gojo?.04:0);
  bool pupil=miniPupil??(a*a+b*b<.15*.15);
  hurt=t;dir=0;next=t+24;
  if(pupil&&typeof(Eye).Assembly.GetManifestResourceInfo("RobotClip")!=null){
   hits.Clear();QueueRobot();return;
  }
  if(afterCurse&&brain.Checked){
   if(hits.Count>=2&&t-hits.Peek()<=8)movieDue=t+3.6;afterCurse=false;dropAt=t;hits.Clear();calm=t;mood=0;Feel(3);
   Say(T("Gözümü bozucaksın aptal insan seni!","You're going to break my eye, you foolish human!"),3.6);return;
  }
  while(hits.Count>0&&t-hits.Peek()>8)hits.Dequeue();
  hits.Enqueue(t);Feel(hits.Count>=2?2:3);
  if(hits.Count>=3){
   hits.Clear();QueueVideo();return;
  }else if(hits.Count==2&&brain.Checked&&t>=nextShout){nextShout=t+90;Curse();}
  else Say(hits.Count==1?T("Ah! Acıtıyor!","Ow! That hurts!"):T("ELİNİ ÇEK!","HANDS OFF!"),1.8);
  Render(t);if(wall!=null)wall.Draw();image.Invalidate();
 }
 void PreviewHit(object s,MouseEventArgs e){
  if(e.Button!=MouseButtons.Left)return;
  Point q=MapPreview(e.Location);Hit(new Point(bounds.Left+q.X,bounds.Top+q.Y),true); } Point MapPreview(Point e){ double k=Math.Min(image.Width/(double)frame.Width,image.Height/(double)frame.Height);
  return new Point((int)((e.X-image.Width*.5)/k+frame.Width*.5),(int)((e.Y-image.Height*.5)/k+frame.Height*.5));
 }
 static float Ease(double f){f=Sat(f);return (float)(f*f*(3-2*f));}
 void Effects(double t){
  
  if(t>=until&&t-dropAt>=3.6)return;
  using(Graphics g=Graphics.FromImage(frame)){
   g.SmoothingMode=SmoothingMode.AntiAlias;
   float w=frame.Width,h=frame.Height,k=Math.Min(w/1920,h/1080);
   if(t-dropAt<3.6){float s=Math.Min(w*.373f,h*.683f);Drop(g,t,w*.5f+s*.23f,h*.5f+s*.31f*Lid()*Ease((t-hurt-.52)*5),s/730f);}

   if(t<until&&Verse().Length==0){
    using(var font=new Font("Segoe UI",Math.Max(12,38*k),FontStyle.Bold,GraphicsUnit.Pixel)){
     var size=g.MeasureString(caption,font);float left=(w-size.Width)/2,top=h*.87f+ReactionOffset(t)*k;
     using(var dark=new SolidBrush(Color.FromArgb(19,5,8)))g.FillRectangle(dark,left-24*k,top-10*k,size.Width+48*k,size.Height+20*k);
     g.DrawString(caption,font,tone==Tone.Shout?Brushes.White:t-hurt<2?Brushes.Salmon:Brushes.LightCoral,left,top);
    }
   }
  }
 }
}

















