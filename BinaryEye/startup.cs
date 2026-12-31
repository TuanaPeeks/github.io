using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
partial class Eye {
 static void StartupAnimation(){
  using(var f=new TerminalStartup())f.ShowDialog();
 }
 sealed class TerminalStartup:Form {
  readonly Stopwatch clock=new Stopwatch();
  readonly Timer frameTimer=new Timer{Interval=25};
  readonly Font mono=new Font("Consolas",11),header=new Font("Consolas",24,FontStyle.Bold),small=new Font("Consolas",9);
  readonly string[] lines={
   T("Binary Eye çekirdeği başlatılıyor","Starting Binary Eye core"),
   T("Görsel modüller hazırlanıyor","Preparing visual modules"),
   T("Windows arabirimi açılıyor","Opening Windows interface"),
   T("Kullanıcı ayarları hazırlanıyor","Preparing user settings"),
   T("Masaüstü arayüzü yükleniyor","Loading desktop interface"),
   T("BAŞLAT","LAUNCH")
  };
  public TerminalStartup(){
   Text="Binary Eye";ClientSize=new Size(660,370);StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.None;BackColor=Color.FromArgb(10,4,8);ForeColor=Color.White;DoubleBuffered=true;KeyPreview=true;ShowInTaskbar=false;
   Shown+=delegate{clock.Start();frameTimer.Start();};
   frameTimer.Tick+=delegate{if(clock.ElapsedMilliseconds>=2450){frameTimer.Stop();Close();}else Invalidate();};
   KeyDown+=delegate(object s,KeyEventArgs e){if(e.KeyCode==Keys.Escape)Close();};
   MouseDown+=delegate{Close();};
  }
  protected override void OnPaint(PaintEventArgs e){
   base.OnPaint(e);var g=e.Graphics;double ms=clock.Elapsed.TotalMilliseconds;
   Color red=Color.FromArgb(255,83,95),dim=Color.FromArgb(121,46,56);
   using(var outline=new Pen(dim))using(var accent=new SolidBrush(red))using(var pale=new SolidBrush(Color.FromArgb(222,166,174)))using(var faded=new SolidBrush(dim)){
    g.DrawRectangle(outline,10,10,ClientSize.Width-21,ClientSize.Height-21);
    g.DrawString("BINARY EYE",header,accent,24,21);
    g.DrawString("V1.5   /   WINDOWS",small,pale,25,62);
    g.DrawLine(outline,26,87,634,87);
    for(int i=0;i<lines.Length;i++){
     double local=ms-130-i*320;
     if(local<0)break;
     int n=Math.Min(lines[i].Length,(int)(local/9));
     g.DrawString("> "+lines[i].Substring(0,n)+(n<lines[i].Length?"_":""),mono,i==5?accent:pale,26,104+i*28);
    }
    double progress=Math.Max(0,Math.Min(1,ms/2450));
    g.DrawRectangle(outline,26,292,608,12);
    g.FillRectangle(accent,27,293,(int)(606*progress),10);
    g.DrawString(T("BAŞLATILIYOR","BOOTING")+"  "+((int)(100*progress)).ToString("00")+"%",mono,accent,26,315);
    g.DrawString(T("ESC veya tıkla: atla","ESC or click: skip"),small,faded,445,320);
   }
  }
  protected override void Dispose(bool disposing){
   if(disposing){frameTimer.Dispose();mono.Dispose();header.Dispose();small.Dispose();}
   base.Dispose(disposing);
  }
 }
}
