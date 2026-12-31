using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.IO;
partial class Eye {
 bool hat=true;
 Bitmap cap,miniCap,scaledCap;
 double lastLook;
 string HatPath(){return Path.Combine(Path.GetDirectoryName(statePath),"hat-v1.txt");}
 void LoadHat(){
  try{hat=!File.Exists(HatPath())||File.ReadAllText(HatPath()).Trim()!="0";}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void Accessories(){
  var btn=Btn(T("Aksesuarlar","Accessories"),400,104,delegate{
   using(var f=new Form{Text=T("Aksesuarlar","Accessories"),StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(328,154),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,BackColor=bg,ForeColor=ink,Font=Font}){
    var toggle=new CheckBox{Text=T("Noel şapkası","Santa hat"),Checked=hat,Bounds=new Rectangle(151,43,165,34)};
    var note=new Label{Text=T("Ana göz ve küçük göz","Main eye and mini eye"),Bounds=new Rectangle(154,81,166,58),ForeColor=Color.LightGray};
    f.Paint+=delegate(object s,PaintEventArgs e){e.Graphics.DrawImage(Cap(false),9,36,136,81);};
    toggle.CheckedChanged+=delegate{
     hat=toggle.Checked;
     try{Directory.CreateDirectory(Path.GetDirectoryName(HatPath()));File.WriteAllText(HatPath(),hat?"1":"0");}
     catch(Exception){note.Text=T("Tercih kaydedilemedi.","Could not save preference.");}
     if(!rendering&&!quit){Render(clock.Elapsed.TotalSeconds);image.Invalidate();watcher.Invalidate();if(wall!=null)wall.Draw();}
    };
    f.Controls.AddRange(new Control[]{toggle,note});f.ShowDialog(this);
   }
  });btn.Top=402;
  Disposed+=delegate{if(scaledCap!=null)scaledCap.Dispose();if(cap!=null)cap.Dispose();if(miniCap!=null)miniCap.Dispose();};
 }
 Bitmap Cap(bool mini){
  if(miniCap!=null&&mini)return miniCap;
  if(cap==null){
   cap=new Bitmap(840,500,PixelFormat.Format32bppPArgb);
   using(var g=Graphics.FromImage(cap)){
    g.ScaleTransform(2,2);g.SmoothingMode=SmoothingMode.AntiAlias;
    using(var fabric=new GraphicsPath()){
     fabric.AddBezier(40,133,85,78,111,2,181,10);
     fabric.AddBezier(181,10,228,11,243,32,273,40);
     fabric.AddBezier(273,40,327,44,340,116,382,193);
     fabric.AddLine(382,193,351,208);
     fabric.AddBezier(351,208,315,159,298,158,265,120);
     fabric.AddLine(265,120,283,188);fabric.CloseFigure();
     using(var red=new LinearGradientBrush(new Point(64,4),new Point(318,223),Color.FromArgb(255,32,44),Color.FromArgb(139,0,19)))g.FillPath(red,fabric);
     var save=g.Save();g.SetClip(fabric);
     using(var shade=new Pen(Color.FromArgb(110,78,0,8),14)){g.DrawBezier(shade,99,29,150,1,244,52,269,130);g.DrawBezier(shade,199,66,250,66,260,119,278,159);}
     using(var light=new Pen(Color.FromArgb(116,255,70,75),8)){g.DrawBezier(light,282,48,323,69,328,116,347,145);g.DrawBezier(light,42,132,123,43,92,23,179,14);}
     g.Restore(save);
    }
    using(var fur=new GraphicsPath()){
     fur.AddBezier(12,162,26,53,273,90,298,206);
     fur.AddBezier(298,206,302,231,282,239,257,222);
     fur.AddBezier(257,222,187,174,84,149,33,182);
     fur.AddBezier(33,182,17,192,8,182,12,162);fur.CloseFigure();
     fur.AddEllipse(330,166,80,79);
     using(var white=new LinearGradientBrush(new Point(130,70),new Point(105,242),Color.White,Color.FromArgb(194,214,237)))g.FillPath(white,fur);
     var rng=new Random(44);
     fur.Flatten(null,.18f);
     var pts=fur.PathPoints;
     using(var fuzz=new Pen(Color.FromArgb(139,240,248,255),1.3f)){
      for(int i=1;i<pts.Length;i++){
       if((fur.PathTypes[i]&7)==0)continue;
       var a=pts[i-1];var b=pts[i];
       int n=(int)(Math.Abs(a.X-b.X)+Math.Abs(a.Y-b.Y))*3;
       for(int j=0;j<n;j++){float u=j/(float)n,xx=a.X+(b.X-a.X)*u,yy=a.Y+(b.Y-a.Y)*u;g.DrawLine(fuzz,xx,yy,xx+rng.Next(-6,7),yy+rng.Next(-6,7));}
      }
     }
     using(var puff=new LinearGradientBrush(new Point(351,176),new Point(385,242),Color.White,Color.FromArgb(213,226,245)))g.FillEllipse(puff,331,167,78,77);
    }
   }
  }
  if(!mini)return cap;
  miniCap=new Bitmap(cap,51,30);return miniCap;
 }
 void HatOnEye(Bitmap target,double cx,double cy,double scale){
  if(!hat)return;
  double w=Math.Min(scale*.72,target.Height*.49);
  double left=cx+scale*.36-w*.34;
  double top=Math.Max(2,cy-scale*.335-w*.39);
  int width=Math.Max(4,(int)(Math.Round(w/8)*8));
  if(scaledCap==null||scaledCap.Width!=width){
   var next=new Bitmap(width,width*250/420,PixelFormat.Format32bppPArgb);
   using(var canvas=Graphics.FromImage(next)){canvas.InterpolationMode=InterpolationMode.HighQualityBicubic;canvas.DrawImage(Cap(false),0,0,width,next.Height);}
   if(scaledCap!=null)scaledCap.Dispose();scaledCap=next;
  }
  using(var g=Graphics.FromImage(target))g.DrawImageUnscaled(scaledCap,(int)left,(int)top);
 }
}


