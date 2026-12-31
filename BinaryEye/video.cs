using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
partial class Eye {
 bool videoOpen;
 double movieDue=double.MaxValue;
 void QueueVideo(){QueueClip("EyeClip","video","İ was machine.");}
 const string RobotUrl="https://www.youtube.com/watch?v=9IY5oJ7Y7Q8";
 double lastRobotOpen=-100;
 static Action<string> openRobotLink=delegate(string url){
  using(var browser=Process.Start(new ProcessStartInfo(url){UseShellExecute=true})){}
 };
 void QueueRobot(){
  if(videoOpen||quit)return;
  double now=clock.Elapsed.TotalSeconds;
  if(now-lastRobotOpen<2)return;
  lastRobotOpen=now;
  try{
   // Explicit click opens the normal YouTube page; no media extraction or autoplay override.
   openRobotLink(RobotUrl);
   UnlockAchievement("robot");
   Say(T("Robot videosu tarayıcıda açıldı.","Robot video opened in your browser."),3);
  }catch(Exception){
   lastRobotOpen=-100;
   Say(T("YouTube bağlantısı açılamadı.","Could not open the YouTube link."),4);
  }
 }
 void QueueClip(string resource,string achievement,string title){
  if(videoOpen||quit)return;
  if(typeof(Eye).Assembly.GetManifestResourceInfo(resource)==null){movieDue=double.MaxValue;Say(T("Gözümü rahat bırak!","Leave my eye alone!"),2);return;}
  videoOpen=true;caption="";until=0;dir=0;movieDue=double.MaxValue;
  // Do not enter a modal video message loop while the frame renderer is still busy.
  var pending=new Timer{Interval=25};
  pending.Tick+=delegate{
   if(quit){pending.Stop();pending.Dispose();videoOpen=false;return;}
   if(rendering||ticking)return;
   pending.Stop();pending.Dispose();PlayOnce(resource,achievement,title);
  };
  Disposed+=delegate{pending.Dispose();};
  pending.Start();
 }
 [ComVisible(true),Guid("766C8FFB-5FDB-4fea-A28D-B912996F51BD"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 public interface IClipEvents { [PreserveSig] void OnMediaPlayerEvent(IntPtr data); }
 [ComImport,Guid("A714590A-58AF-430a-85BF-44F5EC838D85"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface IClipPlayer {
  void Play(); void Pause(); void Stop(); void FrameStep();
  // Unused COM slots retain the IMFPMediaPlayer vtable order from mfplay.h.
  void SetPosition(); void GetPosition(); void GetDuration(); void SetRate();
  void GetRate(); void GetSupportedRates(); void GetState(); void CreateMediaItemFromURL();
  void CreateMediaItemFromObject(); void SetMediaItem(); void ClearMediaItem(); void GetMediaItem();
  void GetVolume(); void SetVolume(float volume); void GetBalance(); void SetBalance();
  void GetMute(); void SetMute(int muted); void GetNativeVideoSize(); void GetIdealVideoSize();
  void SetVideoSourceRect(); void GetVideoSourceRect(); void SetAspectRatioMode(); void GetAspectRatioMode();
  void GetVideoWindow(); void UpdateVideo(); void SetBorderColor(); void GetBorderColor();
  void InsertEffect(); void RemoveEffect(); void RemoveAllEffects(); void Shutdown();
 }
 [DllImport("mfplay.dll",ExactSpelling=true,CharSet=CharSet.Unicode,PreserveSig=false)]
 static extern void MFPCreateMediaPlayer(string url,int start,int flags,IClipEvents events,IntPtr hwnd,out IClipPlayer player);
 [ComVisible(true),ClassInterface(ClassInterfaceType.None)]
 sealed class ClipEvents:IClipEvents {
  public Action<int,int> notify;
  public void OnMediaPlayerEvent(IntPtr data){
   var handler=notify;
   if(handler!=null)handler(Marshal.ReadInt32(data),Marshal.ReadInt32(data,4));
  }
 }
 sealed class ClipWindow:Form{
  readonly ClipEvents events=new ClipEvents();
  readonly Panel view=new Panel{Dock=DockStyle.Fill,BackColor=Color.Black};
  readonly Timer startup=new Timer{Interval=10000};
  IClipPlayer player;
  string path;
  public bool failed; public Func<bool> UnlockVideo; bool started;
  bool closing;
  public readonly Button exit=new Button{Text=T("Kapat   ×","Close   ×"),Width=122,Height=44,Top=18,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(42,15,20),ForeColor=Color.White};
  public ClipWindow(string resource,string title){
   this.title=title;
   Text="Binary Eye";KeyPreview=true;TopMost=true;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;Bounds=Screen.PrimaryScreen.Bounds;BackColor=Color.Black;
   Controls.Add(view);Controls.Add(exit);exit.Left=ClientSize.Width-142;exit.Anchor=AnchorStyles.Top|AnchorStyles.Right;exit.BringToFront();
   exit.Click+=delegate{Close();};KeyDown+=delegate(object s,KeyEventArgs e){if(e.KeyCode==Keys.Escape)Close();};
   startup.Tick+=delegate{failed=true;Close();};
   events.notify=OnEvent;
   Shown+=delegate{
    try{
     path=Path.Combine(Path.GetTempPath(),"BinaryEye-"+Guid.NewGuid().ToString("N")+".mp4");
     using(var src=typeof(Eye).Assembly.GetManifestResourceStream(resource))
     using(var dst=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))src.CopyTo(dst);
     startup.Start();
     MFPCreateMediaPlayer(path,1,0,events,view.Handle,out player);
    }catch(Exception){failed=true;Close();}
   };
  }
  readonly string title;
  void OnEvent(int kind,int hr){
   if(closing||!IsHandleCreated)return;
   if(InvokeRequired){
    try{BeginInvoke((Action)delegate{OnEvent(kind,hr);});}catch(InvalidOperationException){}
    return;
   }
   if(kind==0 && hr>=0){
    startup.Stop();
    if(!started){
     started=true;
     if(UnlockVideo!=null&&UnlockVideo()){
      var banner=new Label{Text=T("BAŞARIM AÇILDI  •  ","ACHIEVEMENT UNLOCKED • ")+title,Font=new Font("Segoe UI",13,FontStyle.Bold),ForeColor=Color.White,BackColor=Color.FromArgb(69,23,28),TextAlign=ContentAlignment.MiddleCenter,Bounds=new Rectangle(20,20,380,54)};
      Controls.Add(banner);banner.BringToFront();
      var hide=new Timer{Interval=4500};
      hide.Tick+=delegate{hide.Stop();hide.Dispose();banner.Dispose();};
      Disposed+=delegate{hide.Dispose();};hide.Start();
     }
    }
   }
   if(kind==11 || kind==10 || hr<0){
    failed=kind!=11||hr<0;
    closing=true;
    BeginInvoke((Action)Close);
   }
  }
  protected override void Dispose(bool disposing){
   if(disposing&&!IsDisposed){
    closing=true;events.notify=null;startup.Dispose();
    if(player!=null){
     try{player.Shutdown();}catch(COMException){}
     Marshal.ReleaseComObject(player);player=null;
    }
    if(path!=null)try{File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}
   }
   base.Dispose(disposing);
  }
 }
 void PlayOnce(string resource,string achievement,string title){
  if(quit)return;
  bool wasPaused=paused;
  try{
   paused=suspend=true;clock.Stop();timer.Stop();guard.Stop();watcher.Hide();using(var clip=new ClipWindow(resource,title)){clip.UnlockVideo=delegate{return UnlockAchievement(achievement);};clip.ShowDialog();if(clip.failed)Say(T("Video oynatılamadı.","Could not play video."),3);}}
  catch(Exception){Say(T("Video oynatılamadı.","Could not play video."),3);}
  finally{
   videoOpen=false;
   if(!quit&&!IsDisposed){paused=suspend=wasPaused;if(!wasPaused){clock.Start();timer.Start();guard.Start();}next=clock.Elapsed.TotalSeconds+24;}
  }
 }
}



