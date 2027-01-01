using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using P=System.IntPtr;

partial class Eye {
 readonly Random random=new Random();
 bool tease;
 int regular;
 CheckBox allow;
 Watcher watcher;
 class Watcher:Form {
  readonly Eye app;
  Bitmap tex=new Bitmap(640,340,PixelFormat.Format32bppRgb);
  public Watcher(Eye a){
   app=a;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
   ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;AutoScaleMode=AutoScaleMode.None;
   BackColor=TransparencyKey=Color.Magenta;Size=new Size(176,102);
  }
  protected override bool ShowWithoutActivation{get{return true;}}
  protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=0x08080080;return p;}}
    public bool moved,drag;
  Point grab,origin; double miniX=88,miniY=31; bool grabbedPupil;
  protected override void OnMouseDown(MouseEventArgs e){
   if(e.Button==MouseButtons.Right){moved=false;return;}
   if(e.Button!=MouseButtons.Left||e.Y>61)return;
   // Pupil clicks are dispatched immediately; WinForms may release mouse capture before MouseUp.
   if(!app.spaceRocket&&InPupil(e.X,e.Y,miniX,miniY,19)){
    app.Hit(Point.Empty,false,true);return;
   }
   drag=true;grab=e.Location;origin=Location;grabbedPupil=false;Capture=true;
  }
  protected override void OnMouseMove(MouseEventArgs e){
   if(!drag)return;
   var p=Cursor.Position;
   var a=Screen.FromPoint(p).WorkingArea;
   Point dest=new Point(Math.Max(a.Left,Math.Min(p.X-grab.X,a.Right-Width)),Math.Max(a.Top,Math.Min(p.Y-grab.Y,a.Bottom-Height)));
   if(Math.Abs(dest.X-origin.X)+Math.Abs(dest.Y-origin.Y)>3)moved=true;
   Location=dest;
  }
  protected override void OnMouseUp(MouseEventArgs e){
   if(!drag)return;
   drag=false;Capture=false;
   if(app.spaceRocket)return;
   Rectangle box=app.bounds;if(Math.Abs(Left-origin.X)+Math.Abs(Top-origin.Y)<=3){if(app.showCat&&e.X>=129&&e.Y>=20){app.Pet(app.clock.Elapsed.TotalSeconds,true);return;}bool pupil=grabbedPupil||InPupil(e.X,e.Y,miniX,miniY,17); app.Hit(new Point(box.Left+box.Width/2,box.Top+box.Height/2),false,pupil);}
  }
  protected override void OnMouseCaptureChanged(EventArgs e){if(!Capture)drag=false;base.OnMouseCaptureChanged(e);}
  protected override void Dispose(bool disposing){if(disposing)tex.Dispose();base.Dispose(disposing);}
  protected override void OnPaint(PaintEventArgs e){
   Graphics g=e.Graphics;
   double t=app.clock.Elapsed.TotalSeconds;
   if(app.spaceRocket){
    app.Render(t,tex);g.DrawImage(tex,new Rectangle(0,0,176,94));return;
   }
   Point p=app.Latest();double ax=p.X-Left-88,ay=p.Y-Top-30;var saved=g.Save();g.TranslateTransform(17,app.hat?12:0);g.ScaleTransform(.62f,.62f);
   double love=app.Cuddle(t);ax+=(600-ax)*love;ay+=(230-ay)*love;double len=Math.Sqrt(ax*ax+ay*ay+60000);
   app.Render(t,tex,ax/len,ay/len);if(app.Expression()==4)ax=-ax;
   float blink=app.Lid()*(float)(1-.985*Glow((t%7.7-6.5)*17));
   using(var path=new GraphicsPath()){
    float l=11,r=217,m=48,b=6+blink*(55+(float)app.Pulse*11);
    path.AddBezier(l,m,70,m-b,158,m-b,r,m);
    path.AddBezier(r,m,152,m+b*.82f,76,m+b*.82f,l,m);
    path.CloseFigure();
    var state=g.Save();g.SetClip(path);
    g.DrawImage(tex,new Rectangle(-20,-21,268,142));
    float cx=114+(float)(ax/len)*49,cy=50+(float)(ay/len)*22;miniX=17+cx*.62;miniY=(app.hat?12:0)+cy*.62;
    g.SmoothingMode=SmoothingMode.AntiAlias;
    using(var rim=new Pen(app.gojo?Color.Cyan:Color.FromArgb(app.colors[180]),1.4f))
    using(var halo=new Pen(Color.FromArgb(53,app.gojo?Color.DeepSkyBlue:Color.FromArgb(app.colors[193])),10)){
     g.DrawEllipse(halo,cx-26,cy-26,52,52);g.DrawEllipse(rim,cx-35,cy-35,70,70);
     if(!app.gojo)g.FillEllipse(Brushes.Black,cx-14,cy-14,28,28);g.DrawEllipse(rim,cx-15,cy-15,30,30);
     g.FillEllipse(app.gojo?Brushes.White:Brushes.LightCoral,cx-14,cy-16,7,7);
    }
    g.Restore(state);
    using(var edge=new Pen(app.Accent(),3))g.DrawPath(edge,path);
   }
   g.Restore(saved);app.Drop(g,t,104,app.hat?51:40,.09f);if(app.hat)g.DrawImageUnscaled(app.Cap(true),90,1);if(app.showCat)app.DrawCat(g,t,148,44,.16f,true);string line=app.Verse();int shift=line.Length>0?(int)((1-app.Reveal())*7):0;if(line.Length==0&&t<app.until){line=app.caption;shift=(int)(app.ReactionOffset(t)*.35);}if(line.Length>0){
    using(var f=new Font("Segoe UI",9,FontStyle.Bold))
    using(var bg=new SolidBrush(Color.FromArgb(18,6,10))){
     g.FillRectangle(bg,0,61,176,40);
     TextRenderer.DrawText(g,line,f,new Rectangle(2,61+shift,172,40),Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.WordBreak|TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix);
    }
   }
  }
 }
 void Watch(P fg){
  Rect r;
  if(watcher.drag&&allow.Checked&&!paused)return;if(!allow.Checked||paused||fg==Z||fg==Handle||fg==host||!IsWindowVisible(fg)||
     Class(fg)=="Progman"||Class(fg)=="WorkerW"||Class(fg)=="Shell_TrayWnd"||
     !GetWindowRect(fg,out r)||r.right-r.x<270||r.bottom-r.y<200){
   if(watcher.Visible)watcher.Hide();return;
  }
  Rectangle a=Screen.FromHandle(fg).WorkingArea;
  Point pos=new Point(Math.Max(a.Left,Math.Min(r.right,a.Right)-watcher.Width-14),
    Math.Min(a.Bottom-watcher.Height,Math.Max(a.Top,r.y)+36));
  if(!watcher.moved&&!watcher.drag&&watcher.Location!=pos)watcher.Location=pos;
  if(!watcher.Visible)watcher.Show();
  watcher.Invalidate();
 }
}
