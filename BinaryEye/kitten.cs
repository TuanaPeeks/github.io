using System;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class Eye {
 double petTime=-100,nextNuzzle=1.2;
 int pets;
 bool showCat=true;
 System.Windows.Forms.CheckBox catToggle;
 string CatPath(){return System.IO.Path.Combine(System.IO.Path.GetDirectoryName(statePath),"cat-visible.txt");}
 void LoadCat(){
  try{if(System.IO.File.Exists(CatPath()))showCat=System.IO.File.ReadAllText(CatPath()).Trim()!="0";}
  catch(System.IO.IOException){}catch(UnauthorizedAccessException){}
 }
 void CatOptions(){
  catToggle=new System.Windows.Forms.CheckBox{Text=T("Kediyi göster","Show cat"),Checked=showCat,Bounds=new Rectangle(151,402,144,36),ForeColor=ink};
  var hint=new System.Windows.Forms.Label{Text=T("Sevmek için kediye tıkla.","Click the cat to pet it."),Visible=showCat,Bounds=new Rectangle(298,410,219,28),ForeColor=Color.LightGray};
  Controls.Add(catToggle);
  catToggle.CheckedChanged+=delegate{
   showCat=catToggle.Checked;hint.Visible=showCat;
   petTime=-100;nextNuzzle=clock.Elapsed.TotalSeconds+1.2;
   if(caption==T("Mırıl mırıl…","Purr purr…")){caption="";until=0;}
   Render(clock.Elapsed.TotalSeconds);image.Invalidate();
   if(wall!=null)wall.Draw();watcher.Invalidate();
   try{
    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(statePath));
    System.IO.File.WriteAllText(CatPath(),showCat?"1":"0");
   }catch(Exception ex){
    if(!(ex is System.IO.IOException||ex is UnauthorizedAccessException))throw;
    hint.Text=T("Tercih kaydedilemedi.","Could not save preference.");hint.Visible=true;
   }
  };
 }
 double Cuddle(double t){
  if(!showCat)return 0;double s=t-petTime;
  return Ease(s/.38)*(1-Ease((s-2.15)/.65));
 }
 void Pet(double t,bool byHand){
  if(!showCat||t-petTime<.55||paused)return;
  petTime=t;nextNuzzle=t+21+random.Next(9);
  if(brain.Checked){
   if(byHand)pets=Math.Min(999999,pets+1);
   if(!Angry())Feel(1);else SaveBrain();
  }
  if(byHand&&dir==0&&t>until)Say(T("Mırıl mırıl…","Purr purr…"),1.7);
 }
 void CatTick(double t){
  if(showCat&&t>=nextNuzzle&&dir==0&&t>until&&t-hurt>5&&mood==0)Pet(t,false);
 }
 bool OnCat(Point p,double t){if(!showCat)return false;
  double k=Math.Min(bounds.Width/1920.0,bounds.Height/1080.0);
  double u=(p.X-bounds.Left-bounds.Width*.5)/k-539+26*Cuddle(t);
  double v=(p.Y-bounds.Top-bounds.Height*.5)/k-198;
  return (u>=-94&&u<=90&&v>=-130&&v<=92)||(u>85&&u<160&&v>-50&&v<90);
 }
 static void Heart(Graphics g,float x,float y,float k,int opacity){
  var state=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(k,k);
  using(var path=new GraphicsPath())
  using(var fill=new SolidBrush(Color.FromArgb(opacity,255,60,84))){
   path.AddBezier(0,14,-38,-7,-10,-27,0,-10);
   path.AddBezier(0,-10,10,-27,38,-7,0,14);
   g.FillPath(fill,path);
  }
  g.Restore(state);
 }
 void DrawCat(Graphics g,double t,float X,float Y,float k,bool tiny){
  var save=g.Save();
  g.SmoothingMode=SmoothingMode.AntiAlias;
  float lean=(float)Cuddle(t),wave=(float)Math.Sin(t*2.55),breath=(float)Math.Sin(t*3.1);
  g.TranslateTransform(X-26*lean*k,Y-(float)Pulse*12*k);g.ScaleTransform(k,k);
  using(var line=new Pen(Color.FromArgb(45,24,37),4.6f))
  using(var fine=new Pen(Color.FromArgb(69,42,54),3))
  using(var soft=new SolidBrush(Color.FromArgb(226,224,240)))
  using(var pink=new SolidBrush(Color.FromArgb(255,160,177)))
  using(var fur=new LinearGradientBrush(new Point(0,-110),new Point(25,70),Color.White,Color.FromArgb(246,239,247)))
  using(var dark=new SolidBrush(Color.FromArgb(48,26,39))){
   line.StartCap=line.EndCap=fine.StartCap=fine.EndCap=LineCap.Round;line.LineJoin=LineJoin.Round;
   if(!tiny)using(var shadow=new SolidBrush(Color.FromArgb(168,0,0,0)))g.FillEllipse(shadow,-90,71,230,31);
   using(var tail=new GraphicsPath()){
    tail.AddBezier(36,61,130,96,125,12,108+wave*24,-9);
    tail.AddBezier(108+wave*24,-9,93+wave*27,-36,120+wave*32,-50,129+wave*27,-35);
    foreach(int width in new int[]{38,30,21}){
     using(var pen=new Pen(width==38?dark:width==30?(Brush)soft:fur,width)){
      pen.EndCap=pen.StartCap=LineCap.Round;g.DrawPath(pen,tail);
     }
    }
   }
   g.FillEllipse(soft,-54,-21,119,107);g.DrawEllipse(line,-54,-21,119,107);
   g.FillEllipse(fur,-47,-24,98,110);g.DrawEllipse(line,-47,-24,98,110);
   for(int i=-1;i<=1;i+=2){
    var paw=g.Save();g.TranslateTransform(24*i,71);
    if(i==-1){g.TranslateTransform(-37*lean,-26*lean);g.RotateTransform(52*lean);}
    g.FillEllipse(fur,-21,-16,44,32);g.DrawEllipse(line,-21,-16,44,32);
    for(int j=-1;j<=1;j+=2)g.DrawLine(fine,6*j,8,6*j,14);
    g.Restore(paw);
   }
   using(var collar=new Pen(Color.FromArgb(191,15,40),13))g.DrawBezier(collar,-44,9,-24,27,26,27,43,8);
   g.FillEllipse(Brushes.Gold,-10,17,21,21);g.DrawEllipse(fine,-10,17,21,21);g.DrawLine(fine,-4,29,4,29);
   var head=g.Save();g.TranslateTransform(-4-13*lean,-40+breath*2-4*lean);
   g.RotateTransform(-7-14*lean+2*wave);
   using(var face=new GraphicsPath()){
    face.AddBezier(-68,-18,-72,-37,-76,-86,-66,-88);
    face.AddBezier(-66,-88,-58,-92,-36,-67,-23,-54);
    face.AddBezier(-23,-54,-8,-59,13,-58,26,-54);
    face.AddBezier(26,-54,46,-75,60,-88,68,-86);
    face.AddBezier(68,-86,76,-81,73,-41,69,-18);
    face.AddBezier(69,-18,101,64,33,61,0,61);
    face.AddBezier(0,61,-46,61,-97,50,-68,-18);
    face.CloseFigure();g.FillPath(fur,face);g.DrawPath(line,face);
   }
   for(int i=-1;i<=1;i+=2){
    g.FillPolygon(pink,new Point[]{new Point(i*60,-70),new Point(i*60,-34),new Point(i*36,-50)});
    g.FillEllipse(pink,43*i-12,13,24,11);
    float ex=30*i-5;
    if(lean>.37||t%5.2>5.04)g.DrawBezier(line,ex-11,4,ex-7,-6,ex+6,-6,ex+11,4);
    else{
     g.FillEllipse(dark,ex-10,-15,20,28);g.FillEllipse(Brushes.White,ex-6,-11,8,9);
     g.FillEllipse(Brushes.White,ex+2,4,4,4);
    }
    g.DrawBezier(fine,-4,16,-4+3*i,24,-4+10*i,24,-4+13*i,17);
    if(!tiny){
     g.DrawLine(fine,i*59,9,i*91,4);g.DrawLine(fine,i*60,17,i*90,23);
    }
   }
   g.FillPolygon(pink,new Point[]{new Point(-12,9),new Point(4,9),new Point(-4,17)});
   g.Restore(head);
   if(lean>.01){
    float age=(float)(t-petTime);
    Heart(g,-99,-107-age*19,1.1f*lean,(int)(255*lean));
    if(!tiny)Heart(g,-139,-79-age*25,.62f*lean,(int)(220*lean));
   }
  }
  g.Restore(save);
 }
 void Kitty(double t){if(!showCat)return;
  using(var g=Graphics.FromImage(frame)){
   float k=Math.Min(frame.Width/1920f,frame.Height/1080f);
   DrawCat(g,t,frame.Width*.5f+539*k,frame.Height*.5f+198*k,k,false);
  }
 }
}





