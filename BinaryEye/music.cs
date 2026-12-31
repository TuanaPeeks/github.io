using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Windows.Media.Control;
using System.Threading.Tasks;

partial class Eye {
 [ComImport,Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Devices { void Skip(); void GetDefaultAudioEndpoint(int flow,int role,out Device result); }
 [ComImport,Guid("D666063F-1587-4E43-81F1-B948E807363F"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Device {void Activate(ref Guid id,int ctx,IntPtr param,[MarshalAs(UnmanagedType.IUnknown)]out object result);}
 [ComImport,Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface Meter {void GetPeakValue(out float val);}
 static Meter ConnectMeter(){
  Devices ds=(Devices)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")));
  Device d=null;
  try{ds.GetDefaultAudioEndpoint(0,1,out d);Guid id=typeof(Meter).GUID;object m;d.Activate(ref id,23,IntPtr.Zero,out m);return (Meter)m;}
  finally{if(d!=null)Marshal.ReleaseComObject(d);Marshal.ReleaseComObject(ds);}
 }
 Meter meter;
 Timer musicTimer;
 Label musicState;
 CheckBox music,sing;
 ComboBox source;
 GlobalSystemMediaTransportControlsSessionManager manager;
 bool busy,active,hard,noMeta,direct;
 int generation,style;
 double peak,avg,lastBeat=-1,prevPeak,beatRate,pulse,refreshAt,position,positionAt,deviceAt,styleAt,started;
 bool spotifySession,hasTimeline;double lineStart; string track="",genre="";

 double Pulse{get{return Playing?pulse:0;}}
 bool Playing{get{return active&&music!=null&&music.Checked&&!paused;}}
 int Expression(){return Playing&&!Angry()?(hard?2:1):mood;}
 string windowTitle="";
 double windowAt;
 string mediaError="";
 static string SongTitle(string name){
  name=(name??"").Trim();
  int part=name.IndexOf(" - ",StringComparison.Ordinal);
  return part>0&&part+3<name.Length?name:"";
 }
 static string SpotifyTitle(){
  try{
   string found="";
   foreach(var process in System.Diagnostics.Process.GetProcessesByName("Spotify")){
    using(process)try{if(found.Length==0)found=SongTitle(process.MainWindowTitle);}catch{}
   }
   return found;
  }catch{return "";}
 }
 void WindowStatus(double now){
  if(now<windowAt)return;
  windowAt=now+1.5;
  string title=SpotifyTitle();
  if(title!=windowTitle){windowTitle=title;lineStart=now;}
  musicState.Text=title.Length>0?T("Spotify penceresi  |  ","Spotify window  |  ")+title:
   (mediaError.Length>0?"Windows "+mediaError+T("  |  Spotify parça adı alınamadı","  |  Spotify track name unavailable"):T("Spotify masaüstünde bir parça başlat.","Play a track in Spotify desktop."));
 }
 string DisplayTrack(){
  if(paused||music==null||!music.Checked||!sing.Checked||source.SelectedIndex==2)return "";
  if(noMeta&&source.SelectedIndex==1)return windowTitle;
  return active&&spotifySession?track:"";
 }
 void SetupMusic(){
  music=new CheckBox{Text=T("Müzik","Music"),Bounds=new Rectangle(16,211,80,32),ForeColor=ink};
  sing=new CheckBox{Text=T("Spotify parçasını göster","Show Spotify track"),Checked=true,Bounds=new Rectangle(260,211,242,32),ForeColor=ink};
  source=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Bounds=new Rectangle(98,214,150,28)};
  source.Items.AddRange(new object[]{T("Otomatik","Auto"),"Spotify",T("Sistem sesi","System audio")});source.SelectedIndex=1;

  musicState=new Label{Text=T("Kapalı • Yalnızca çıkış düzeyi ve oynatıcı bilgisi kullanılır.","Off • Uses output level and media metadata only."),Bounds=new Rectangle(16,249,489,37),AutoEllipsis=true,ForeColor=Color.White,BackColor=Color.FromArgb(67,20,28),TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false};
  Controls.AddRange(new Control[]{music,sing,source,musicState});
  musicTimer=new Timer{Interval=32};musicTimer.Tick+=MeterTick;
  music.CheckedChanged+=delegate{MusicReset();};source.SelectedIndexChanged+=delegate{MusicReset();};
 }
 void DropMeter(){if(meter!=null){Marshal.ReleaseComObject(meter);meter=null;}}
 void EndMusic(){windowAt=0;windowTitle=mediaError="";spotifySession=hasTimeline=false;generation++;musicTimer.Stop();active=false;DropMeter();Disconnect();track=genre="";ResetRhythm();}
 void MusicReset(){
  EndMusic();stopped=false;noMeta=direct=false;lastSound=-100;refreshAt=deviceAt=0;
  if(music.Checked){musicState.Text=T("Windows medya bilgisi bekleniyor...","Waiting for Windows media information...");musicTimer.Start();}
  else musicState.Text=T("Müzik kapalı","Music off");
 }
 void ResetRhythm(){lastBeat=-1;beatRate=peak=avg=prevPeak=pulse=0;hard=false;style=0;position=0;started=positionAt=styleAt=clock.Elapsed.TotalSeconds;}
 static int GenreOf(string s){
  string g=s.ToLowerInvariant();
  if(Regex.IsMatch(g,@"metal|hard rock|punk|hardcore|industrial|aggressive|phonk|drill"))return 2;
  if(Regex.IsMatch(g,@"pop|disco|dance|funk|reggae|house|swing|jazz|acoustic|chill|ambient|classical"))return 1;
  return 0;
 }
 void Rhythm(double now,float raw){
  double dt=Math.Min(.3,Math.Max(.001,now-lastSample));lastSample=now;
  peak=Math.Max(raw,peak*Math.Exp(-6*dt));pulse*=Math.Exp(-8*dt);
  avg+=(raw-avg)*(1-Math.Exp(-dt*2));
  if(raw>.014&&raw>avg*1.14&&raw-prevPeak>Math.Max(.006,avg*.075)&&now-lastBeat>.24){
   double gap=now-lastBeat;
   if(lastBeat>=0&&gap<1.4)beatRate=beatRate==0?60/gap:beatRate*.73+16.2/gap;
   lastBeat=now;pulse=1;
  }
  if(now-lastBeat>2)beatRate=0;
  pulse=Math.Max(pulse,.46*Sat(raw/(avg+.04)));
  prevPeak=raw;
  if(style!=0)hard=style==2;
  else if(now>=styleAt){hard=beatRate>(hard?125:145)&&peak>.065;styleAt=now+3;}
 }
 double nextLabel,lastSample,lastSound=-100;
 bool stopped;
 void FreezePlayback(){
  if(!stopped){position+=clock.Elapsed.TotalSeconds-positionAt;stopped=true;}
  active=false;pulse=0;lastSound=-100;
 }
 void ResumePlayback(){
  if(stopped){positionAt=clock.Elapsed.TotalSeconds;stopped=false;}
 }
 void SetSong(string key){
  if(track==key)return;
  ResetRhythm();track=key;
  lineStart=clock.Elapsed.TotalSeconds;
 }
 int pending;
 GlobalSystemMediaTransportControlsSession watched;
 void Signal(object sender,object args){System.Threading.Interlocked.Exchange(ref pending,1);}
 void Watch(GlobalSystemMediaTransportControlsSession s){
  if(Object.ReferenceEquals(watched,s))return;
  if(watched!=null){
   try{watched.MediaPropertiesChanged-=Signal;}catch{}
   try{watched.PlaybackInfoChanged-=Signal;}catch{}
   try{watched.TimelinePropertiesChanged-=Signal;}catch{}
  }
  watched=s;
  if(s!=null){
   s.MediaPropertiesChanged+=Signal;
   s.PlaybackInfoChanged+=Signal;
   s.TimelinePropertiesChanged+=Signal;
  }
 }
 void Disconnect(){
  Watch(null);
  if(manager!=null)try{manager.SessionsChanged-=Signal;}catch{}
  manager=null;System.Threading.Interlocked.Exchange(ref pending,0);
 }
 bool Due(double now){
  if(busy||source.SelectedIndex==2)return false;
  if(System.Threading.Interlocked.Exchange(ref pending,0)==0&&now<refreshAt)return false;
  refreshAt=now+5;return true;
 }
 async void RefreshTrack(int id){
  busy=true;
  try{
   var mgr=manager??await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
   if(quit||id!=generation)return;if(manager==null){manager=mgr;mgr.SessionsChanged+=Signal;}
   GlobalSystemMediaTransportControlsSession chosen=null;bool pausedSpotify=false;GlobalSystemMediaTransportControlsSession fallback=null;
   foreach(var s in mgr.GetSessions()){
    
    bool spotify=s.SourceAppUserModelId.IndexOf("spotify",StringComparison.OrdinalIgnoreCase)>=0;
    if(spotify||(source.SelectedIndex==0&&fallback==null))fallback=s;var info=s.GetPlaybackInfo();if(info==null||info.PlaybackStatus!=GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing){if(spotify)pausedSpotify=true;continue;}if(spotify){chosen=s;break;}
    if(source.SelectedIndex==0&&chosen==null)chosen=s;
   }
   mediaError="";Watch(chosen??fallback);if(chosen==null){SetSong("");hasTimeline=spotifySession=false;refreshAt=clock.Elapsed.TotalSeconds+2;}if(chosen==null&&pausedSpotify){noMeta=false;FreezePlayback();musicState.Text=T("Spotify duraklatıldı","Spotify paused");return;}if(chosen==null){noMeta=true;active=false;if(source.SelectedIndex==1)return;musicState.Text=T("Oynatma bekleniyor. Gerekirse Sistem sesi seç.","Waiting for playback. Select System audio if needed.");return;}
   var meta=await chosen.TryGetMediaPropertiesAsync();
   if(quit||id!=generation)return;
   spotifySession=chosen.SourceAppUserModelId.IndexOf("spotify",StringComparison.OrdinalIgnoreCase)>=0;hasTimeline=false;noMeta=false;var key=(meta.Artist+"  •  "+meta.Title).Trim(' ','•');
   windowTitle="";ResumePlayback();SetSong(key);if(key.Length==0&&spotifySession){noMeta=true;windowAt=0;}
   genre=meta.Genres==null?"":string.Join(" ",meta.Genres);
   style=GenreOf(genre);active=true;
   var timeline=chosen.GetTimelineProperties();
   if(timeline!=null&&timeline.EndTime.TotalSeconds>0){
    hasTimeline=true;var lag=(DateTimeOffset.UtcNow-timeline.LastUpdatedTime).TotalSeconds;
    double pos=timeline.Position.TotalSeconds;position=pos+(lag>=0&&lag+pos<=timeline.EndTime.TotalSeconds?lag:0);
    positionAt=clock.Elapsed.TotalSeconds;
   }
  }catch(Exception ex){if(!quit&&id==generation){mediaError="0x"+ex.HResult.ToString("X8");Disconnect();SetSong("");hasTimeline=spotifySession=false;noMeta=true;refreshAt=clock.Elapsed.TotalSeconds+4;active=false;if(source.SelectedIndex==1){windowAt=0;WindowStatus(clock.Elapsed.TotalSeconds);return;}musicState.Text=T("Oynatıcı bilgisi yok. Sistem sesi seçebilirsin.","No player information. Try System audio.");}}
  finally{busy=false;}
 }
 void MeterTick(object sender,EventArgs e){
  if(quit)return;if(paused){musicState.Text=T("Binary Eye duraklatıldı","Binary Eye paused");refreshAt=windowAt=0;return;}
  double t=clock.Elapsed.TotalSeconds;
  if(t>=deviceAt){DropMeter();deviceAt=t+6;direct=false;try{if(source.SelectedIndex!=2)meter=SpotifyMeter();direct=meter!=null;}catch{}if(!direct){deviceAt=t+1.5;try{meter=ConnectMeter();}catch{}}}
  float raw=0;
  if(meter!=null)try{meter.GetPeakValue(out raw);}catch{DropMeter();deviceAt=t+.5;}
  if(source.SelectedIndex==1&&!direct&&noMeta)raw=0;if(raw>.002)lastSound=t;
  if(Due(t))RefreshTrack(generation);if(source.SelectedIndex==1&&noMeta)WindowStatus(t);if(source.SelectedIndex==2||noMeta){active=(source.SelectedIndex!=1||direct)&&t-lastSound<1.4;if(!active&&source.SelectedIndex==2)musicState.Text=source.SelectedIndex==1?T("Spotify masaüstü bekleniyor…","Waiting for Spotify desktop…"):T("Sistem ses çıkışı bekleniyor…","Waiting for system audio…");}
  
  if(!active){FreezePlayback();pulse=0;return;}ResumePlayback();
  Rhythm(t,raw);
  if(noMeta&&source.SelectedIndex==1)return;if(t<nextLabel)return;nextLabel=t+.33;string statusText=(hard?T("Sinirli","Angry"):T("Mutlu","Happy"))+(style==0?T(" (tahmin)"," (estimated)"):" ("+genre+")")+"   •   "+(track.Length==0?(direct?"Spotify":T("Sistem sesi","System audio")):track);
  if(source.SelectedIndex==1&&!direct)statusText+=T(" (sistem düzeyi)"," (system level)");if(meter==null)statusText=track.Length>0?track:T("Ses düzeyi alınamadı","Audio level unavailable");
  if(hasTimeline&&!noMeta)statusText=TimeSpan.FromSeconds(Math.Max(0,position+t-positionAt)).ToString(@"mm\:ss")+"   "+statusText;if(musicState.Text!=statusText)musicState.Text=statusText;
 }
 float Reveal(){return Ease((clock.Elapsed.TotalSeconds-lineStart)/.30);}
 string Verse(){
  if(clock.Elapsed.TotalSeconds<until&&caption.Length>0)return "";

  return DisplayTrack();
 }
 void DrawMusic(double t){
  if(!Playing&&Verse().Length==0)return;
  float k=Math.Min(frame.Width/1920f,frame.Height/1080f),cx=frame.Width*.5f;
  string words=Verse();
  using(var g=Graphics.FromImage(frame))
  using(var bars=new SolidBrush(Color.FromArgb(238,255,54,71)))
  using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter})
  using(var font=new Font("Segoe UI",Math.Max(12,36*k),FontStyle.Bold,GraphicsUnit.Pixel)){
   if(Playing)for(int i=-11;i<=11;i++){
    float ht=k*(4+(float)(pulse*29+peak*16)*(.55f+.45f*(float)Math.Sin(t*6+i*.8)));
    g.FillRectangle(bars,cx+i*12*k-3*k,frame.Height*.81f-ht,6*k,ht);
   }
      if(words.Length>0){
    float f=Reveal();
    var box=new RectangleF(cx-frame.Width*.46f,frame.Height*.815f+(1-f)*16*k,frame.Width*.92f,frame.Height*.16f);
    using(var brush=new SolidBrush(Color.FromArgb((int)(255*f),255,228,225))){
     float size=font.Size;
     while(size>10){
      using(var test=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel)){
       if(g.MeasureString(words,test,(int)box.Width).Height<=box.Height||size<=12){g.DrawString(words,test,brush,box,fmt);break;}
      }
      size-=2;
     }
    }
   }
  }
 }
}





