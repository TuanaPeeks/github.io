using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Collections.Generic;
using System.Media;
partial class Eye {
 bool videoOpen;
 double movieDue=double.MaxValue;
 void QueueVideo(){
  if(videoOpen||quit)return;
  if(typeof(Eye).Assembly.GetManifestResourceInfo("EyeFrames")==null){movieDue=double.MaxValue;Say("Gözümü rahat bırak!",2);return;}
  videoOpen=true;caption="";until=0;dir=0;movieDue=double.MaxValue;
  BeginInvoke((Action)PlayOnce);
 }
 sealed class ClipWindow:Form{
  readonly Timer tick=new Timer{Interval=12};
  readonly Stopwatch time=new Stopwatch();
  readonly List<int> frames=new List<int>();
  readonly byte[] bytes;
  readonly PictureBox view=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.Black};
  public readonly Button exit=new Button{Text="Kapat   ×",Width=122,Height=44,Top=18,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(42,15,20),ForeColor=Color.White};
  SoundPlayer player;
  int last=-1;
  public ClipWindow(){
   Text="Binary Eye";KeyPreview=true;TopMost=true;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;Bounds=Screen.PrimaryScreen.Bounds;BackColor=Color.Black;
   Controls.Add(view);Controls.Add(exit);exit.Left=ClientSize.Width-142;exit.Anchor=AnchorStyles.Top|AnchorStyles.Right;exit.BringToFront();
   exit.Click+=delegate{Close();};KeyDown+=delegate(object s,KeyEventArgs e){if(e.KeyCode==Keys.Escape)Close();};
   using(var src=typeof(Eye).Assembly.GetManifestResourceStream("EyeFrames"))
   using(var reader=new BinaryReader(src))bytes=reader.ReadBytes((int)src.Length);
   for(int i=0;i+2<bytes.Length;i++)if(bytes[i]==255&&bytes[i+1]==216&&bytes[i+2]==255)frames.Add(i);
   frames.Add(bytes.Length);Advance(0);
   tick.Tick+=delegate{Advance(time.Elapsed.TotalSeconds);};
   Shown+=delegate{
    try{player=new SoundPlayer(typeof(Eye).Assembly.GetManifestResourceStream("EyeAudio"));player.Load();player.Play();}catch(Exception){ }
    time.Start();tick.Start();
   };
  }
  public void Advance(double seconds){
   if(seconds>=83.52){Close();return;}
   int n=Math.Min(frames.Count-2,(int)(seconds*24));if(last==n)return;
   using(var stream=new MemoryStream(bytes,frames[n],frames[n+1]-frames[n],false))
   using(var source=Image.FromStream(stream)){
    var old=view.Image;view.Image=new Bitmap(source);if(old!=null)old.Dispose();
   }
   last=n;
  }
  protected override void Dispose(bool disposing){
   if(disposing&&!IsDisposed){
    tick.Dispose();if(player!=null){try{player.Stop();}catch{}player.Dispose();}
    if(view.Image!=null){view.Image.Dispose();view.Image=null;}
    exit.Dispose();view.Dispose();
   }
   base.Dispose(disposing);
  }
 }
 void PlayOnce(){
  if(quit)return;
  paused=suspend=true;clock.Stop();timer.Stop();guard.Stop();watcher.Hide();
  try{using(var clip=new ClipWindow())clip.ShowDialog();}
  catch(Exception){Say("Video oynatılamadı.",3);}
  finally{
   videoOpen=false;
   if(!quit&&!IsDisposed){paused=suspend=false;clock.Start();timer.Start();guard.Start();next=clock.Elapsed.TotalSeconds+24;}
  }
 }
}


