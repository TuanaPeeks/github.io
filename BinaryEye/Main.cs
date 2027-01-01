using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using P=System.IntPtr;

partial class Eye : Form {

 [DllImport("user32.dll")] static extern P FindWindow(string name,string title);
 [DllImport("user32.dll")] static extern P FindWindowEx(P parent,P after,string name,string title);
 [DllImport("user32.dll")] static extern P SendMessageTimeout(P h,int msg,P w,P l,int flags,int timeout,out P result);

 [DllImport("user32.dll")] static extern P GetParent(P h);
 [DllImport("user32.dll")] static extern int GetWindowLong(P h,int n);

 [DllImport("user32.dll")] static extern bool SetWindowPos(P h,P after,int x,int y,int w,int height,int flags);
 [DllImport("user32.dll")] static extern bool ScreenToClient(P h,ref Point p);
 [DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(P h,int color,byte alpha,int flags);
 [DllImport("user32.dll")] static extern P GetForegroundWindow();
 [DllImport("user32.dll")] static extern bool GetWindowRect(P h,out Rect r);
 struct Rect { public int x,y,right,bottom; }
 static P Z=P.Zero;
 P host,icons;
 Rectangle bounds;
 NotifyIcon tray;
 Timer timer=new Timer();
 Stopwatch clock=Stopwatch.StartNew();
 double x,y,speed;
 volatile bool paused;
 
 Bitmap frame;
 int[] colors=new int[256];
 static double Sat(double a){return Math.Max(0,Math.Min(1,a));}
 static double Glow(double z){return 1/(1+z*z);}
 static double Sqr(double a){return a*a;}
 static readonly int[,] digits={{14,17,19,21,25,17,14},{4,12,4,4,4,4,14}};
 void Palette(){
  for(int i=0;i<256;i++){
   double a=i/255.0;
   colors[i]=Color.FromArgb((int)(255*Math.Pow(a,.79)),2+(int)(92*a*a*a),6+(int)(66*a*a*a)).ToArgb();
  }
 }
 static double Hash(int i,int j){
  uint n=unchecked((uint)(i*374761393+j*668265263)); n=unchecked((n^(n>>13))*1274126177u);return (n^(n>>16))/4294967296.0;
 }
 long nextFrame;
 static readonly long period=(Stopwatch.Frequency+30)/60;
 int lastScan;
 class Glyphs{
  public int stride;public double[] seeds;
  public int[][] pixels=new int[2][];
  public Glyphs(int w,int dx,int dy){
   stride=w;seeds=new double[w];for(int i=0;i+dx<=w;i+=dx)seeds[i]=Hash(i,7);
   for(int d=0;d<2;d++){
    var list=new System.Collections.Generic.List<int>();
    for(int yy=0;yy<dy-2;yy++){
     int row=digits[d,yy*7/(dy-2)];
     for(int xx=0;xx<dx-1;xx++)if((row&(16>>(xx*5/(dx-1))))!=0)list.Add(yy*w+xx);
    }
    pixels[d]=list.ToArray();
   }
  }
 }
 static readonly System.Threading.Tasks.ParallelOptions renderOptions=new System.Threading.Tasks.ParallelOptions{MaxDegreeOfParallelism=Math.Min(3,Environment.ProcessorCount)};
 Glyphs[] shapes=new Glyphs[2];
 readonly int[][] staging=new int[2][];
 bool rendering, ticking;
 void Render(double t,Bitmap small=null,double gazeX=0,double gazeY=0){
  if(quit||rendering)return;
  rendering=true;
  try{RenderCore(t,small,gazeX,gazeY);}finally{rendering=false;}
 }
 unsafe void RenderCore(double t,Bitmap small,double gazeX,double gazeY){ Bitmap frame=small??this.frame;double x=small==null?this.x:gazeX,y=small==null?this.y:gazeY;
  int w=frame.Width,h=frame.Height;
  int dx=small!=null?6:Math.Max(6,(int)Math.Round(w/247.0)),dy=(int)(dx*1.46);
  int mood=Expression();double pulse=Pulse;double scale=Math.Min(w*.373,h*.683)*(1+pulse*.035),blink=1-.985*Glow((t%7.7-6.5)*17);
  if(mood==4)x=-x;if(small==null){double love=Cuddle(t);x+=(.94-x)*love;y+=(.60-y)*love;blink*=1-.16*love;}blink*=Lid();if(small==null)blink*=1-.999*Sat((.72-(t-hurt))*5);double cx=w*.5+x*scale*.026,cy=h*.5+y*scale*.022-pulse*scale*.026;
  int stride=w,key=small==null?0:1;
  // Parallel.For may pump STA paint messages. Never lock a visible bitmap while waiting.
  int lengthNeeded=checked(w*h);
  var buffer=staging[key];
  if(buffer==null||buffer.Length!=lengthNeeded)buffer=staging[key]=new int[lengthNeeded];
  var cache=shapes[key];
  if(cache==null||cache.stride!=stride)cache=shapes[key]=new Glyphs(stride,dx,dy);
  bool rocket=spaceRocket;
  var scene=rocket?new RocketScene(w,h,t):null;
  int back=rocket?RocketScene.Background:colors[0];long pair=unchecked((long)((ulong)(uint)back<<32|(uint)back));
  double pupil=.144+.008*Math.Sin(t*1.7)-speed*.022+pulse*.038;
  bool blue=gojo;
  int bands=small==null&&w>=1000?6:1;
  Action<int> paint=delegate(int band){
  int start=(h/dy*band/bands)*dy,end=band==bands-1?h:(h/dy*(band+1)/bands)*dy;
  fixed(int* dst=buffer){
  long* ptr=(long*)(dst+start*stride);int length=(end-start)*stride;
  for(int q=0;q<length/2;q++)ptr[q]=pair;
  if((length&1)!=0)dst[end*stride-1]=back;
  for(int j=start;j+dy<=end;j+=dy){double v=(j+dy*.5-cy)/scale,row=j/(double)h;for(int i=0;i+dx<=w;i+=dx){
   double u=(i+dx*.5-cx)/scale;
   double noise=Hash(i,j),seed=cache.seeds[i];
   double stream=row-t*(.05+.14*seed)+seed*23;stream-=Math.Floor(stream);
   double light=(.014+.052*noise+.21*Glow(stream*19)*seed)*(.55+.45*seed);
   if(!rocket&&!blue&&Math.Abs(u)<1.21 && Math.Abs(v)<.77){
    double shape=1-u*u,top=-.455*shape*blink+.024*u,low=.36*shape*blink+.024*u;
    if(mood==2)top+=.14*shape*(1-Math.Abs(u))*blink;if(mood==1)low-=.09*shape*blink;if(mood==3)top+=.12*shape*Math.Abs(u)*blink;double d=Math.Min(v-top,low-v);
    double rim=Glow(d*57),fold=Glow((v-top+.096*shape+.04)*64);
    double inner=Sat(d*80);
    double a=u-x*.48,b=v-y*.207,r=Math.Sqrt(a*a+b*b);
    double iris=0;
    if(inner>0&&r<.424){
     double angle=Math.Atan2(b,a);
     double rays=.17*Math.Sin(71*angle+6*r)+.11*Math.Sin(127*angle-12*r)+.10*Math.Cos(37*angle+17*r);

     iris=(.48+rays+.11*Math.Cos(85*r)+.32*Glow((r-.29)*22))*Sat((r-pupil)*100)*Sat((.366-r)*85)
       +.85*Glow((r-pupil)*105)+.72*Glow((r-.383)*113);
     iris+=1.6*Glow((Sqr(a+.115)+Sqr(b+.143))*440)+1.1*Glow((Sqr(a+.046)+Sqr(b+.193))*1200);
    }
    double sclera=(.19+.14*Math.Abs(u)+.12*noise+.17*Glow(d*13))*Sat((r-.392)*65);
    double halo=.17*Glow(d*10);
    double exterior=light+halo+fold*.33*Sat(shape*4)*blink+.11*Glow((v-low-.07*shape-.04)*55)*Sat(shape*5);
    light=(exterior*(1-inner)+(iris+sclera+.012)*inner+rim*1.13*Sat((1.055-Math.Abs(u))*16))*(.58+.55*noise);
    light+=speed*.25*Glow((r-.51)*21);
   }
   int digit=Hash(i,j+(int)(t*(.33+seed)+noise*7))>.5?1:0;
   int ci=(int)(255*Sat(small==null?light:light*1.55));int col=rocket?scene.ColorAt(i+dx*.5,j+dy*.5,noise):blue?SixEye(u,v,x,y,blink,mood,pulse,noise,light,t):colors[ci];
   int* origin=dst+j*stride+i;int[] pixels=cache.pixels[digit];for(int n=0;n<pixels.Length;n++)origin[pixels[n]]=col;

  }
  }
  }
  };
  if(bands==1)paint(0);else System.Threading.Tasks.Parallel.For(0,bands,renderOptions,paint);
  if(quit||IsDisposed)return;
  var data=frame.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppRgb);
  try{
   if(data.Stride==w*4)Marshal.Copy(buffer,0,data.Scan0,lengthNeeded);
   else for(int row=0;row<h;row++)Marshal.Copy(buffer,row*w,IntPtr.Add(data.Scan0,row*data.Stride),w);
  }finally{frame.UnlockBits(data);}if(small==null){
   // Keep hit testing tied to the actual rendered frame, not a later gaze sample.
   pupilX=cx+x*.48*scale; pupilY=cy+(blue?y*.17-.04-.066*x*.48:y*.207)*scale; pupilRadius=scale*(blue?.19:.22);
   if(!rocket)HatOnEye(frame,cx,cy,Math.Min(w*.373,h*.683));else pupilRadius=0;Kitty(t);DrawMusic(t);Effects(t);}
 }


 [DllImport("user32.dll")] static extern bool ValidateRect(P h,P rect);
 [DllImport("user32.dll")] static extern bool IsWindow(P h);
 [DllImport("user32.dll")] static extern bool IsWindowVisible(P h);
 [DllImport("user32.dll")] static extern P GetWindow(P h,int cmd);
 [StructLayout(LayoutKind.Sequential)]
 struct DibHeader {
  public int size,width,height;
  public ushort planes,bits;
  public int compression,bytes,xppm,yppm,used,important;
 }
 [DllImport("user32.dll")] static extern P GetDC(P window);
 [DllImport("user32.dll")] static extern int ReleaseDC(P window,P dc);
 [DllImport("gdi32.dll")] static extern int StretchDIBits(P dc,int x,int y,int width,int height,int sx,int sy,int sw,int sh,P data,ref DibHeader header,uint usage,uint rop);
 static bool Blit(P dc,Bitmap img,Rectangle rect){
  int w=img.Width,h=img.Height;
  var header=new DibHeader{size=40,width=w,height=-h,planes=1,bits=32};
  var data=img.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);
  try{
   int lines=StretchDIBits(dc,rect.X,rect.Y,rect.Width,rect.Height,0,0,w,h,data.Scan0,ref header,0,0x00CC0020);return lines!=0&&lines!=-1;
  }finally{img.UnlockBits(data);}
 }
 class FastPreview:PictureBox{
  public Eye app;
  Bitmap thumb;
  protected override void Dispose(bool disposing){if(disposing&&thumb!=null)thumb.Dispose();base.Dispose(disposing);}
  unsafe Bitmap Reduce(Bitmap src,int w,int h){
   if(w*3>src.Width)return src;
   if(thumb==null||thumb.Width!=w||thumb.Height!=h){
    if(thumb!=null)thumb.Dispose();
    thumb=new Bitmap(w,h,PixelFormat.Format32bppRgb);
   }
   var a=src.LockBits(new Rectangle(0,0,src.Width,src.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);
   try{
    var b=thumb.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppRgb);
    try{
     int sw=a.Width,sh=a.Height;
     for(int y=0;y<h;y++){
      uint* dst=(uint*)((byte*)b.Scan0+y*b.Stride);
      uint* row=(uint*)((byte*)a.Scan0+((2*y+1)*sh/(2*h)-1)*a.Stride);
      int step=a.Stride/4;
      for(int x=0;x<w;x++){
       uint* p=row+((2*x+1)*sw/(2*w)-1);
       uint sum=0;
       for(int dy=0;dy<3;dy++,p+=step)sum+=(dy==1?2u:1u)*(((p[0]>>4)&0x0f0f0f)+2*((p[1]>>4)&0x0f0f0f)+((p[2]>>4)&0x0f0f0f));
       dst[x]=0xff000000|sum;
      }
     }
    }finally{thumb.UnlockBits(b);}
   }finally{src.UnlockBits(a);}
   return thumb;
  }
  protected override void OnPaint(PaintEventArgs e){
   base.OnPaint(e);
   var img=app.frame;
   if(img==null||app.quit)return;
   double ratio=Math.Min(Width/(double)img.Width,Height/(double)img.Height);
   int w=(int)(img.Width*ratio),h=(int)(img.Height*ratio);
   if(w<=0||h<=0)return;
   img=Reduce(img,w,h);
   P dc=e.Graphics.GetHdc();
   try{Blit(dc,img,new Rectangle((Width-w)/2,(Height-h)/2,w,h));}finally{e.Graphics.ReleaseHdc(dc);}
  }
 }
 class Surface:NativeWindow,IDisposable {
  Eye owner;
  public Surface(Eye app){owner=app;}
  public void Draw(){
   if(Handle==Z||!IsWindow(Handle))return;
   if(owner.quit)return;P dc=GetDC(Handle);if(dc==Z)return;
   bool ok;
   try{ok=Blit(dc,owner.frame,new Rectangle(0,0,owner.frame.Width,owner.frame.Height));}finally{ReleaseDC(Handle,dc);}
   if(!ok&&IsWindow(Handle))using(Graphics g=Graphics.FromHwnd(Handle))g.DrawImageUnscaled(owner.frame,0,0);
  }
  protected override void WndProc(ref Message m){
   if(m.Msg==0xF){ValidateRect(Handle,Z);Draw();return;}
   if(m.Msg==20){m.Result=(P)1;return;}
   if(m.Msg==0x84){m.Result=(P)(-1);return;}
   base.WndProc(ref m);
  }
  public void Dispose(){if(Handle!=Z)DestroyHandle();}
 }
 Surface wall;
 Label status;
 PictureBox image;
 bool overlay;
 int count;
 string reason="";
 void Place(){
  Point pt=bounds.Location;
  if(host!=Z)ScreenToClient(host,ref pt);
  if(!SetWindowPos(wall.Handle,overlay?(P)1:icons,pt.X,pt.Y,bounds.Width,bounds.Height,0x50))
    throw new Exception(T("Pencere konumlandırılamadı.","Could not position the window."));
 }
 void Connect(bool compat){
  if(wall!=null){wall.Dispose();wall=null;}
  overlay=compat;host=icons=Z;
  try{
   if(!compat){
    P prog=FindWindow("Progman",null),result;
    if(prog==Z)throw new Exception(T("Windows Gezgini bulunamadı.","Windows Explorer was not found."));
    SendMessageTimeout(prog,0x52c,(P)13,Z,2,700,out result);
    SendMessageTimeout(prog,0x52c,(P)13,(P)1,2,700,out result);
    P def=FindWindowEx(prog,Z,"SHELLDLL_DefView",null);
    if(def!=Z && (FindWindowEx(prog,Z,"WorkerW",null)!=Z || (GetWindowLong(prog,-20)&0x200000)!=0)){
     host=prog;icons=def;
    }else{
     for(P p=FindWindowEx(Z,Z,null,null);p!=Z;p=GetWindow(p,2)){
      if(FindWindowEx(p,Z,"SHELLDLL_DefView",null)==Z)continue;
      host=FindWindowEx(Z,p,"WorkerW",null);break;
     }
    }
    if(host==Z)throw new Exception(T("Masaüstü katmanı bulunamadı.","Desktop layer was not found."));
   }
   wall=new Surface(this);
   var cp=new CreateParams{Caption="Binary Eye Surface",Parent=host,Width=bounds.Width,Height=bounds.Height,
    Style=compat?unchecked((int)0x80000000):0x44000000,ExStyle=0x8000080|(compat?0x80020:icons!=Z?0x80000:0)};
   wall.CreateHandle(cp);
   if(!compat && GetParent(wall.Handle)!=host)throw new Exception(T("Masaüstü bağlantısı kurulamadı.","Could not connect to the desktop."));
   if((compat||icons!=Z)&&!SetLayeredWindowAttributes(wall.Handle,0x060200,compat?(byte)214:(byte)255,compat?3:2))
     throw new Exception(T("Saydam katman oluşturulamadı.","Could not create a transparent layer."));
   Place();wall.Draw();
   status.Text=compat?T("Uyumluluk modu • Rakamlar simgelerin üstünde görünebilir.\n","Compatibility mode • Digits may appear over icons.\n")+reason:T("Canlı duvar kâğıdı açık  •  Ana ekran","Live wallpaper active  •  Primary display");
  }catch(Exception ex){
   if(wall!=null){wall.Dispose();wall=null;}
   reason=ex.Message+(ex is System.ComponentModel.Win32Exception?" ("+((System.ComponentModel.Win32Exception)ex).NativeErrorCode+")":"");
   if(!compat)Connect(true);else status.Text=T("Yalnızca önizleme • ","Preview only • ")+reason;
  }
 }
 void Tick(object sender,EventArgs args){
  if(ticking||rendering||quit||paused)return;
  ticking=true;
  try{TickCore();}finally{ticking=false;}
 }
 void TickCore(){
  long stamp=clock.ElapsedTicks;
  long target=System.Threading.Interlocked.Read(ref nextFrame);
  if(stamp<target)return;
  // Keep a stable 60 Hz phase. Never queue catch-up bursts after a stall.
  long due=target+period;
  if(due-stamp<period/2)due=stamp+period;
  System.Threading.Interlocked.Exchange(ref nextFrame,due);
  double now=clock.Elapsed.TotalSeconds;count++;if(now>=lastScan){lastScan=(int)now+1;
   if(bounds!=Screen.PrimaryScreen.Bounds){
    bounds=Screen.PrimaryScreen.Bounds;image.Image=null;frame.Dispose();
    frame=new Bitmap(bounds.Width,bounds.Height,PixelFormat.Format32bppRgb);Render(clock.Elapsed.TotalSeconds);Connect(overlay);
   }
   if(wall!=null){
    if(!IsWindow(wall.Handle)||(!overlay&&!IsWindow(host)))Connect(false);
    else if(overlay||!IsWindowVisible(wall.Handle)||(icons!=Z && GetWindow(icons,2)!=wall.Handle)){
     try{Place();}catch{Connect(false);}
    }
   }
  }
  P fg=GetForegroundWindow();Rect r;Watch(fg);
  if(fg!=Z && fg!=host && fg!=FindWindow("Progman",null) && FindWindowEx(fg,Z,"SHELLDLL_DefView",null)==Z && GetWindowRect(fg,out r) && r.x<=bounds.Left && r.y<=bounds.Top && r.right>=bounds.Right && r.bottom>=bounds.Bottom){if(watcher.Visible){suspend=false;ActionAt(Latest(),clock.Elapsed.TotalSeconds);}else{suspend=true;}return;}
  suspend=false;Point p=Latest();
  double tx=2*Sat((p.X-bounds.Left)/(double)bounds.Width)-1,ty=2*Sat((p.Y-bounds.Top)/(double)bounds.Height)-1;
  double delta=Math.Abs(tx-x)+Math.Abs(ty-y);
  speed=speed*.77+.23*Sat(delta*3);
  double blend=1-Math.Exp(-Math.Min(.035,Math.Max(.001,now-lastLook))/.022);lastLook=now;
  x+=(tx-x)*blend;y+=(ty-y)*blend;
  double t=clock.Elapsed.TotalSeconds;
  ActionAt(p,t);
  Render(t);if(quit||IsDisposed)return;if(wall!=null)wall.Draw();if(Visible)image.Refresh();
 }
 Button Btn(string name,int left,int width,EventHandler click){
  var b=new Button{Text=name,Left=left,Top=354,Width=width,Height=36,BackColor=Color.FromArgb(62,24,30),FlatStyle=FlatStyle.Flat};
  b.FlatAppearance.BorderSize=0;b.Click+=click;Controls.Add(b);return b;
 }
 void Restore(){Show();WindowState=FormWindowState.Normal;Activate();}
 Eye(){
  Text="Binary Eye   /   Windows  •  V1.8";
  Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(18,8,11);ForeColor=Color.White;
  StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
  ClientSize=new Size(520,711);AutoScaleMode=AutoScaleMode.None;
  bounds=Screen.PrimaryScreen.Bounds;Palette();LoadTheme();LoadCat();LoadHat();
  frame=new Bitmap(bounds.Width,bounds.Height,PixelFormat.Format32bppRgb);Render(0);
  image=new FastPreview{app=this,SizeMode=PictureBoxSizeMode.Zoom,Bounds=new Rectangle(0,0,520,205)};
  status=new Label{Bounds=new Rectangle(16,296,492,54),ForeColor=ink,Text=T("Masaüstüne bağlanılıyor…","Connecting to desktop…")};
    Controls.Add(image);Controls.Add(status);image.MouseDown+=PreviewHit;

  var ask=Btn(T("Görev iste","Request task"),14,116,delegate{if(!paused)Ask(Latest().Y>bounds.Top+bounds.Height/2?-1:1);});ask.Top=402;
  CatOptions();Accessories();EyeStyles();
    watcher=new Watcher(this);
  allow=new CheckBox{Text=T("Üstte göster   •   Sürükle, sağ tıkla köşeye döndür","Show on top • Drag; right-click to reset"),Bounds=new Rectangle(16,450,492,32),Checked=false,ForeColor=ink};
  allow.CheckedChanged+=delegate{Watch(GetForegroundWindow());};
  Controls.Add(allow);Setup();SetupUpdates();SetupMusic();
  Controls.Add(new Label{Text=T("Projeye ara verildi","Project on hold"),Bounds=new Rectangle(16,680,488,24),ForeColor=Color.LightGray,TextAlign=ContentAlignment.MiddleCenter});
  Button pause=null;
  EventHandler toggle=delegate{paused=!paused;timer.Enabled=!paused;suspend=paused;if(paused){clock.Stop();if(brain.Checked)SaveBrain();watcher.Hide();}else clock.Start();pause.Text=paused?T("Devam","Resume"):T("Duraklat","Pause");};pause=Btn(T("Duraklat","Pause"),14,115,toggle);
  Btn(T("Yeniden bağla","Reconnect"),136,135,delegate{Connect(false);});
  Btn(T("Uyumluluk","Compatibility"),278,115,delegate{reason="";Connect(true);});
  Btn(T("Gizle","Hide"),400,104,delegate{Hide();});
  SetupAchievements(); SetupLanguage(); var menu=new ContextMenuStrip();
  menu.Items.Add(T("Kabulü unut","Forget consent"),null,delegate{ForgetConsent();});
  menu.Items.Add(T("Ayarları aç","Open settings"),null,delegate{Restore();});
  menu.Items.Add(T("Başarılar","Achievements"),null,delegate{ShowAchievements();});
  menu.Items.Add(T("Duraklat / Devam","Pause / Resume"),null,toggle);
  menu.Items.Add(T("Çıkış","Exit"),null,delegate{Close();});
  tray=new NotifyIcon{Icon=Icon,Text="Binary Eye • Windows",Visible=true,ContextMenuStrip=menu};
  tray.DoubleClick+=delegate{Restore();};
  Resize+=delegate{if(WindowState==FormWindowState.Minimized)Hide();};
  timer.Tick+=Tick;
  Shown+=delegate{
      Connect(false);timer.Interval=125;timer.Start();
   var thread=new System.Threading.Thread(Poll){IsBackground=true};thread.Start();CheckAtLaunch();
   };
FormClosed+=delegate{
   SaveBrain();quit=true;EndMusic();guard.Dispose();Dismiss();watcher.Dispose();timer.Stop();timer.Dispose();if(wall!=null)wall.Dispose();tray.Visible=false;tray.Dispose();menu.Dispose();image.Image=null;frame.Dispose();
  };
 }
 [STAThread] static void Main(string[] args){
  
  Application.EnableVisualStyles();
  Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
  try{
   bool first;
   using(var mutex=new System.Threading.Mutex(true,"BinaryEyeWinMusic-"+typeof(Eye).Assembly.GetName().Version.ToString()+"",out first)){
    if(first){if(Consent()){StartupAnimation();Application.Run(new Eye());}}
    else MessageBox.Show(T("Binary Eye açık. Saat yanındaki göz simgesine çift tıkla.","Binary Eye is running. Double-click its tray icon."));
   }
  }catch(Exception e){
   
   MessageBox.Show(e.Message,"Binary Eye • Windows");
  }
 }
}
































